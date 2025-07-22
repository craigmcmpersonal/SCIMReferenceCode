//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics; // Added for Stopwatch

    internal abstract class BulkOperationStateBase<TPayload> : IBulkOperationState<TPayload> where TPayload : class
    {
        // Static monitor so this type can emit logs even when dependency injection is unavailable
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected BulkOperationStateBase(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation,
            IBulkOperationContext<TPayload> context)
        {
            // Start timing and emit entry log
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(BulkOperationStateBase<TPayload>)} constructor. Parameters: request={{(request == null ? "null" : request.ToString())}}, operation={{(operation == null ? "null" : operation.ToString())}}, context={{(context == null ? "null" : context.ToString())}}.", string.Empty));
            try
            {
                this.BulkRequest = request ?? throw new ArgumentNullException(nameof(request));
                this.Operation = operation ?? throw new ArgumentNullException(nameof(operation));
                this.Context = context ?? throw new ArgumentNullException(nameof(context));
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(BulkOperationStateBase<TPayload>)} constructor. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}", string.Empty));
            }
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
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(Complete)}. Parameter response: {(response == null ? "null" : response.ToString())}.", string.Empty));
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
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(Complete)}. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}", string.Empty));
            }
        }

        public virtual void Prepare(IRequest<TPayload> request)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(Prepare)}. Parameter request: {(request == null ? "null" : request.ToString())}.", string.Empty));
            try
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
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(Prepare)}. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}", string.Empty));
            }
        }

        public virtual bool TryPrepare()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(TryPrepare)}.", string.Empty));
            try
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
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(TryPrepare)}. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}", string.Empty));
            }
        }

        public abstract bool TryPrepareRequest(out IRequest<TPayload> request);
    }
}
