//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Net.Http;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    internal abstract class BulkOperationContextBase<TPayload> : IBulkOperationContext<TPayload> where TPayload : class
    {
        protected BulkOperationContextBase()
        {
        }

        public IRequest<BulkRequest2> BulkRequest => this.State.BulkRequest;

        public bool Completed
        {
            get
            {
                if (this.State == this.ProcessedState)
                {
                    return true;
                }

                if (this.State == this.FaultedState)
                {
                    return true;
                }

                return false;
            }
        }

        public bool Faulted
        {
            get
            {
                if (this.State == this.FaultedState)
                {
                    return true;
                }

                return false;
            }
        }

        public IBulkOperationState<TPayload> FaultedState
        {
            get;
            private set;
        }

        public HttpMethod Method => this.State.Operation.Method;

        public BulkRequestOperation Operation => this.State.Operation;

        public IBulkOperationState<TPayload> PreparedState
        {
            get;
            private set;
        }

        public IBulkOperationState<TPayload> ProcessedState
        {
            get;
            private set;
        }

        public IBulkOperationState<TPayload> ReceivedState
        {
            get;
            set;
        }

        public IRequest<TPayload> Request => this.State.Request;

        public BulkResponseOperation Response => this.State.Response;

        public IBulkOperationState<TPayload> State
        {
            get;
            set;
        }

        public void Complete(BulkResponseOperation response)
        {
            if (null == response)
            {
                throw new ArgumentNullException(nameof(response));
            }

            this.State.Complete(response);
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "False analysis of the handling of receivedState.  It is assigned as the value of properties of the derived IBulkOperationState<TPayload> type, rather than of the base IBulkOperationState type.")]
        public void Initialize(IBulkOperationState<TPayload> receivedState)
        {
            if (null == receivedState)
            {
                throw new ArgumentNullException(nameof(receivedState));
            }

            if (null == receivedState.Operation)
            {
                throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidState);
            }

            if (null == receivedState.BulkRequest)
            {
                throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidState);
            }

            this.State = this.ReceivedState = receivedState;
            this.PreparedState = new BulkOperationState<TPayload>(receivedState.BulkRequest, receivedState.Operation, this);
            this.FaultedState = new BulkOperationState<TPayload>(receivedState.BulkRequest, receivedState.Operation, this);
            this.ProcessedState = new BulkOperationState<TPayload>(receivedState.BulkRequest, receivedState.Operation, this);
        }

        public void Prepare(IRequest<TPayload> request)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of Prepare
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
                        "BulkOperationContextBase.Prepare started – request null = {0}",
                        correlationIdentifier,
                        null,
                        request == null ? "true" : "false"));
            }

            try
            {
                if (null == request)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                this.State.Prepare(request);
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
                            "BulkOperationContextBase.Prepare finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        public bool TryPrepare() => this.State.TryPrepare();
    }
}
