//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Net.Http;

    internal class InvalidBulkOperationContext : IBulkOperationContext
    {
        private readonly IBulkOperationState state;

        // Fallback monitor instance in case this class is used outside of DI
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public InvalidBulkOperationContext(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation)
        {
            Exception caughtException = null;
            Stopwatch stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(InvalidBulkOperationContext)} constructor started",
                    $"request is null: {request == null}, operation is null: {operation == null}"));

            try
            {
                if (null == request)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                if (null == operation)
                {
                    throw new ArgumentNullException(nameof(operation));
                }

                this.state = new InvalidBulkOperationState(request, operation);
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
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(InvalidBulkOperationContext)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public bool Completed => true;

        public bool Faulted => true;
        
        public IRequest<BulkRequest2> BulkRequest => this.state.BulkRequest;

        public HttpMethod Method => this.state.Operation.Method;
        
        public BulkRequestOperation Operation => this.state.Operation;
        
        public BulkResponseOperation Response => this.state.Response;

        public void Complete(BulkResponseOperation response) => this.state.Complete(response);

        public bool TryPrepare() => this.state.TryPrepare();
    }
}
