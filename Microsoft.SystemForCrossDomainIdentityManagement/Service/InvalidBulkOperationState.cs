//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;

    internal class InvalidBulkOperationState : IBulkOperationState
    {
        // Fallback monitor instance in case this class is used outside of DI
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public InvalidBulkOperationState(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation)
        {
            Exception caughtException = null;
            Stopwatch stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(InvalidBulkOperationState)} constructor started",
                    $"request is null: {request == null}, operation is null: {operation == null}"));

            try
            {
                this.BulkRequest = request ?? throw new ArgumentNullException(nameof(request));
                this.Operation = operation ?? throw new ArgumentNullException(nameof(operation));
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
                        $"{nameof(InvalidBulkOperationState)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public IRequest<BulkRequest2> BulkRequest
        {
            get;
            private set;
        }

        public BulkRequestOperation Operation
        {
            get;
            private set;
        }

        public BulkResponseOperation Response
        {
            get;
            private set;
        }

        public void Complete(BulkResponseOperation response)
        {
            Exception caughtException = null;
            Stopwatch stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(InvalidBulkOperationState)}.{nameof(Complete)} started",
                    $"response is null: {response == null}"));

            try
            {
                if (null == response)
                {
                    throw new ArgumentNullException(nameof(response));
                }

                if (response.Response is ErrorResponse)
                {
                    this.Response = response;
                }
                else
                {
                    throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidResponse);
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
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(InvalidBulkOperationState)}.{nameof(Complete)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        // Do not instrument this single-expression method per guidelines
        public bool TryPrepare() => false;
    }
}
