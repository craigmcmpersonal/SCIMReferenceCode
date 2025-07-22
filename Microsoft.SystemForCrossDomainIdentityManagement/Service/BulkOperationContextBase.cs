//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Net.Http;
    using System.Diagnostics; // Added for Stopwatch

    internal abstract class BulkOperationContextBase<TPayload> : IBulkOperationContext<TPayload> where TPayload : class
    {
        // Static monitor so this type can log regardless of DI context
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected BulkOperationContextBase()
        {
            // Emit entry and exit logs with duration tracking and exception capture
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(BulkOperationContextBase<TPayload>)} constructor.", string.Empty));
            try
            {
                // (Original constructor body is empty)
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
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(BulkOperationContextBase<TPayload>)} constructor. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}", string.Empty));
            }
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
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(Complete)}. Parameter response: {(response == null ? "null" : response.ToString())}", string.Empty));
            try
            {
                if (null == response)
                {
                    throw new ArgumentNullException(nameof(response));
                }

                this.State.Complete(response);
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

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "False analysis of the handling of receivedState.  It is assigned as the value of properties of the derived IBulkOperationState<TPayload> type, rather than of the base IBulkOperationState type.")]
        public void Initialize(IBulkOperationState<TPayload> receivedState)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(Initialize)}. Parameter receivedState: {(receivedState == null ? "null" : receivedState.ToString())}", string.Empty));
            try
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
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(Initialize)}. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}", string.Empty));
            }
        }

        public void Prepare(IRequest<TPayload> request)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(Prepare)}. Parameter request: {(request == null ? "null" : request.ToString())}", string.Empty));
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
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(Prepare)}. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}", string.Empty));
            }
        }

        public bool TryPrepare() => this.State.TryPrepare();
    }
}