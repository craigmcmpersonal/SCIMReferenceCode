//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    internal class InvalidBulkOperationState : IBulkOperationState
    {
        public InvalidBulkOperationState(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation)
        {
            this.BulkRequest = request ?? throw new ArgumentNullException(nameof(request));
            this.Operation = operation ?? throw new ArgumentNullException(nameof(operation));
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
                        "InvalidBulkOperationState.Complete started – response null = {0}",
                        correlationIdentifier,
                        null,
                        response == null ? "true" : "false"));
            }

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
                            "InvalidBulkOperationState.Complete finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        public bool TryPrepare() => false;
    }
}
