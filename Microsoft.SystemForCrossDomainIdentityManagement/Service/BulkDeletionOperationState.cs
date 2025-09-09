//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Net;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    internal class BulkDeletionOperationState : BulkOperationStateBase<IResourceIdentifier>
    {
        public BulkDeletionOperationState(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation,
            IBulkOperationContext<IResourceIdentifier> context)
            : base(request, operation, context)
        {
        }

        public override bool TryPrepareRequest(out IRequest<IResourceIdentifier> request)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of TryPrepareRequest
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

            // Emit entry log if a monitor instance is available
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "BulkDeletionOperationState.TryPrepareRequest started – operation identifier = {0}",
                        correlationIdentifier,
                        null,
                        this.Operation == null ? "null" : this.Operation.Identifier));
            }

            bool result = false;
            request = null;

            try
            {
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
                    result = false;
                    return result;
                }

                request =
                    new DeletionRequest(
                        this.BulkRequest.Request,
                        resourceIdentifier.Identifier,
                        this.BulkRequest.CorrelationIdentifier,
                        this.BulkRequest.Extensions);
                result = true;
                return result;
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
                            "BulkDeletionOperationState.TryPrepareRequest finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}
