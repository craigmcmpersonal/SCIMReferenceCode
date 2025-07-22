//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics; // Added for Stopwatch

    internal sealed class BulkDeletionOperationContext : BulkOperationContextBase<IResourceIdentifier>
    {
        // Static monitor so this type can log regardless of DI context
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public BulkDeletionOperationContext(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation)
        {
            // Emit entry log
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(BulkDeletionOperationContext)} constructor. Parameter request: {(request == null ? "null" : request.ToString())}, parameter operation: {(operation == null ? "null" : operation.ToString())}", string.Empty));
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

                IBulkOperationState<IResourceIdentifier> receivedState = new BulkDeletionOperationState(request, operation, this);
                this.Initialize(receivedState);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                // Emit exception log
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                // Emit exit log
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(BulkDeletionOperationContext)} constructor. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}", string.Empty));
            }
        }
    }
}
