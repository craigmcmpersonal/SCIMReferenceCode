//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    [DataContract]
    public abstract class PatchRequest2Base<TOperation> : PatchRequestBase
        where TOperation : PatchOperation2Base
    {
        [DataMember(Name = ProtocolAttributeNames.Operations, Order = 2)]
        private List<TOperation> operationsValue;
        private IReadOnlyCollection<TOperation> operationsWrapper;

        protected PatchRequest2Base()
        {
            this.OnInitialization();
            this.OnInitialized();
            this.AddSchema(ProtocolSchemaIdentifiers.Version2PatchOperation);
        }

        protected PatchRequest2Base(IReadOnlyCollection<TOperation> operations)
            : this()
        {
            this.operationsValue.AddRange(operations);
        }

        public IReadOnlyCollection<TOperation> Operations
        {
            get
            {
                return this.operationsWrapper;
            }
        }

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
                        "PatchRequest2Base.AddOperation started – operation is null = {0}",
                        correlationIdentifier,
                        null,
                        (operation == null).ToString()));
            }

            try
            {
                if (null == operation)
                {
                    throw new ArgumentNullException(nameof(operation));
                }

                this.operationsValue.Add(operation);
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
                            "PatchRequest2Base.AddOperation finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            this.OnInitialized();
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            this.OnInitialization();
        }

        private void OnInitialization()
        {
            this.operationsValue = new List<TOperation>();
        }

        private void OnInitialized()
        {
            this.operationsWrapper = this.operationsValue.AsReadOnly();
        }
    }
}