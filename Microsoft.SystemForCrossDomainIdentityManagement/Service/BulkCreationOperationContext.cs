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

    internal sealed class BulkCreationOperationContext : BulkOperationContextBase<Resource>, IBulkCreationOperationContext
    {
        private readonly IBulkCreationOperationState receivedState;

        public BulkCreationOperationContext(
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

            this.receivedState = new BulkCreationOperationState(request, operation, this);
            this.Initialize(this.receivedState);
            this.PendingState = new BulkOperationState<Resource>(request, operation, this);
        }

        public IReadOnlyCollection<IBulkUpdateOperationContext> Dependents => this.receivedState.Dependents;
        
        public IBulkOperationState<Resource> PendingState
        {
            get;
            private set;
        }

        public IReadOnlyCollection<IBulkUpdateOperationContext> Subordinates => this.receivedState.Subordinates;
        
        public void AddDependent(IBulkUpdateOperationContext dependent)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of AddDependent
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
                        "BulkCreationOperationContext.AddDependent started – dependent is null = {0}",
                        correlationIdentifier,
                        null,
                        dependent == null ? "true" : "false"));
            }

            try
            {
                if (null == dependent)
                {
                    throw new ArgumentNullException(nameof(dependent));
                }

                this.receivedState.AddDependent(dependent);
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
                            "BulkCreationOperationContext.AddDependent finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        public void AddSubordinate(IBulkUpdateOperationContext subordinate)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of AddSubordinate
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. If resolving the service fails,
            // we silently continue without logging so that application logic is unaffected.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            // Emit entry log
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "BulkCreationOperationContext.AddSubordinate started – subordinate is null = {0}",
                        correlationIdentifier,
                        null,
                        subordinate == null ? "true" : "false"));
            }

            try
            {
                if (null == subordinate)
                {
                    throw new ArgumentNullException(nameof(subordinate));
                }

                this.receivedState.AddSubordinate(subordinate);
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
                            "BulkCreationOperationContext.AddSubordinate finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}
