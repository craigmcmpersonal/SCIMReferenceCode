//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Net;
    using System.Diagnostics; // Added for Stopwatch

    internal class BulkDeletionOperationState : BulkOperationStateBase<IResourceIdentifier>
    {
        // Static monitor so this type can log regardless of DI context
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public BulkDeletionOperationState(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation,
            IBulkOperationContext<IResourceIdentifier> context)
            : base(request, operation, context)
        {
            // Emit entry and exit logs with duration tracking and exception capture
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(BulkDeletionOperationState)} constructor.", string.Empty));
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
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(BulkDeletionOperationState)} constructor. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}", string.Empty));
            }
        }

        public override bool TryPrepareRequest(out IRequest<IResourceIdentifier> request)
        {
            // Entry logging and duration tracking
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(TryPrepareRequest)}.", string.Empty));
            try
            {
                request = null;

                Uri absoluteResourceIdentifier = new Uri(this.BulkRequest.BaseResourceIdentifier, this.Operation.Path);
                if (!UniformResourceIdentifier.TryParse(
                    absoluteResourceIdentifier,
                    this.BulkRequest.Extensions,
                    out IUniformResourceIdentifier resourceIdentifier))
                {
                    this.Context.State = this;

                    ErrorResponse error =
                        new ErrorResponse()
                        {
                            Status = HttpStatusCode.BadRequest,
                            ErrorType = ErrorType.invalidPath
                        };
                    BulkResponseOperation response =
                        new BulkResponseOperation(this.Operation.Identifier)
                        {
                            Response = error,
                            Method = this.Operation.Method,
                            Status = HttpStatusCode.BadRequest
                        };
                    response.Method = this.Operation.Method;

                    this.Complete(response);
                    return false;
                }

                request =
                    new DeletionRequest(
                        this.BulkRequest.Request,
                        resourceIdentifier.Identifier,
                        this.BulkRequest.CorrelationIdentifier,
                        this.BulkRequest.Extensions);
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
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(TryPrepareRequest)}. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}", string.Empty));
            }
        }
    }
}