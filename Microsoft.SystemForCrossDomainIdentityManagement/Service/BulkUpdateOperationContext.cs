//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    internal sealed class BulkUpdateOperationContext : BulkOperationContextBase<IPatch>, IBulkUpdateOperationContext
    {
        private readonly IBulkUpdateOperationState receivedState;

        public BulkUpdateOperationContext(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation)
        {
            if (null == request)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (null == operation)
            {
                throw new ArgumentNullException(nameof(operation));
            }

            this.receivedState = new BulkUpdateOperationState(request, operation, this);
            this.Initialize(this.receivedState);
        }

        public BulkUpdateOperationContext(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation,
            IBulkCreationOperationContext parent)
        {
            if (null == request)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (null == operation)
            {
                throw new ArgumentNullException(nameof(operation));
            }

            this.receivedState = new BulkUpdateOperationState(request, operation, this, parent);
            this.Initialize(this.receivedState);
        }

        public IReadOnlyCollection<IBulkCreationOperationContext> Dependencies => this.receivedState.Dependencies;
        
        public IBulkCreationOperationContext Parent => this.receivedState.Parent;

        public void AddDependency(IBulkCreationOperationContext dependency)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of AddDependency
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            try
            {
                // Lazily resolve an IMonitor instance. Any failure is ignored so that
                // issues in the logging infrastructure do not affect business logic.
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
                        "BulkUpdateOperationContext.AddDependency started – dependency id = {0}",
                        correlationIdentifier,
                        null,
                        dependency == null ? "null" : dependency.Operation.Identifier));
            }

            try
            {
                if (null == dependency)
                {
                    throw new ArgumentNullException(nameof(dependency));
                }

                this.receivedState.AddDependency(dependency);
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
                            "BulkUpdateOperationContext.AddDependency finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}
