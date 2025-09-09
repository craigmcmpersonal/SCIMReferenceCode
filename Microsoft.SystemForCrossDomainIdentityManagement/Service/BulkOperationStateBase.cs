//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics; // Added for Stopwatch timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    internal abstract class BulkOperationStateBase<TPayload> : IBulkOperationState<TPayload> where TPayload : class
    {
        protected BulkOperationStateBase(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation,
            IBulkOperationContext<TPayload> context)
        {
            this.BulkRequest = request ?? throw new ArgumentNullException(nameof(request));
            this.Operation = operation ?? throw new ArgumentNullException(nameof(operation));
            this.Context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IRequest<BulkRequest2> BulkRequest
        {
            get;
            private set;
        }

        public IBulkOperationContext<TPayload> Context
        {
            get;
            private set;
        }

        public BulkRequestOperation Operation
        {
            get;
            set;
        }

        public IRequest<TPayload> Request
        {
            get;
            private set;
        }

        public BulkResponseOperation Response
        {
            get;
            set;
        }

        public virtual void Complete(BulkResponseOperation response)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of Complete
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is ignored so
            // that logging infrastructure issues don't affect business logic.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            // Emit entry log if monitor is available
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "BulkOperationStateBase.Complete started – response is null? {0}",
                        correlationIdentifier,
                        null,
                        (response == null).ToString()));
            }

            try
            {
                if (null == response)
                {
                    throw new ArgumentNullException(nameof(response));
                }

                ErrorResponse errorResponse = response.Response as ErrorResponse;
                if (this.Context.State != this.Context.PreparedState && null == errorResponse)
                {
                    throw new InvalidOperationException(
                        SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidStateTransition);
                }

                IBulkOperationState<TPayload> completionState;
                if (errorResponse != null)
                {
                    completionState = this.Context.FaultedState;
                }
                else
                {
                    completionState = this.Context.ProcessedState;
                }

                if (this == completionState)
                {
                    this.Response = response;
                    this.Context.State = this;
                }
                else
                {
                    completionState.Complete(response);
                }
            }
            catch (Exception ex)
            {
                caughtException = ex;
                if (monitor != null)
                {
                    monitor.Report(
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            ex,
                            correlationIdentifier,
                            null));
                }
                throw;
            }
            finally
            {
                stopwatch.Stop();
                if (monitor != null)
                {
                    monitor.Inform(
                        InformationNotificationFactory.Instance.FormatNotification(
                            "BulkOperationStateBase.Complete finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        public virtual void Prepare(IRequest<TPayload> request)
        {
            if (this.Context.State != this.Context.ReceivedState)
            {
                throw new InvalidOperationException(
                    SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidStateTransition);
            }

            if (this != this.Context.PreparedState)
            {
                throw new InvalidOperationException(
                    SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidStateTransition);
            }

            this.Request = request ?? throw new ArgumentNullException(nameof(request));
            this.Context.State = this;
        }

        public virtual bool TryPrepare()
        {
            if (this.Context.State != this.Context.ReceivedState)
            {
                throw new InvalidOperationException(
                    SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidStateTransition);
            }

            if (!this.TryPrepareRequest(out IRequest<TPayload> request))
            {
                if (this.Context.State != this.Context.FaultedState)
                {
                    this.Context.State = this.Context.FaultedState;
                }

                return false;
            }

            this.Context.PreparedState.Prepare(request);
            return true;
        }

        public abstract bool TryPrepareRequest(out IRequest<TPayload> request);
    }
}
