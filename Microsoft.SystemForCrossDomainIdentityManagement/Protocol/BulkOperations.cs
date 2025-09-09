//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    [DataContract]
    public abstract class BulkOperations<TOperation> : Schematized where TOperation : BulkOperation
    {
        [DataMember(Name = ProtocolAttributeNames.Operations, Order = 2)]
        private List<TOperation> operations;
        private IReadOnlyCollection<TOperation> operationsWrapper;

        private object thisLock;

        protected BulkOperations(string schemaIdentifier)
        {
            if (string.IsNullOrWhiteSpace(schemaIdentifier))
            {
                throw new ArgumentNullException(nameof(schemaIdentifier));
            }

            this.AddSchema(schemaIdentifier);
            this.OnInitialization();
            this.OnInitialized();
        }

        public IReadOnlyCollection<TOperation> Operations => this.operationsWrapper;

        public void AddOperation(TOperation operation)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of AddOperation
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
                        "BulkOperations.AddOperation started – operation identifier = {0}",
                        correlationIdentifier,
                        null,
                        operation == null ? "null" : operation.Identifier));
            }

            try
            {
                if (null == operation)
                {
                    throw new ArgumentNullException(nameof(operation));
                }

                if (string.IsNullOrWhiteSpace(operation.Identifier))
                {
                    throw new ArgumentException(
                        SystemForCrossDomainIdentityManagementProtocolResources.ExceptionUnidentifiableOperation);
                }

                bool Contains() => this.operations.Any((BulkOperation item) => string.Equals(item.Identifier, operation.Identifier,
                    StringComparison.OrdinalIgnoreCase));

                if (!Contains())
                {
                    lock (this.thisLock)
                    {
                        if (!Contains())
                        {
                            this.operations.Add(operation);
                        }
                    }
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
                            "BulkOperations.AddOperation finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext _) => this.OnInitialized();

        [OnDeserializing]
        private void OnDeserializing(StreamingContext _) => this.OnInitialization();
       
        private void OnInitialization()
        {
            this.thisLock = new object();
            this.operations = new List<TOperation>();
        }

        private void OnInitialized() => this.operationsWrapper = this.operations.AsReadOnly();
    }
}
