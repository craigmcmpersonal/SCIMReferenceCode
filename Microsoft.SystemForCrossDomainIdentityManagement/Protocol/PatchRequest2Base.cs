//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Diagnostics;

    [DataContract]
    public abstract class PatchRequest2Base<TOperation> : PatchRequestBase
        where TOperation : PatchOperation2Base
    {
        private static readonly IMonitor Monitor = new ConsoleMonitor();

        [DataMember(Name = ProtocolAttributeNames.Operations, Order = 2)]
        private List<TOperation> operationsValue;
        private IReadOnlyCollection<TOperation> operationsWrapper;

        protected PatchRequest2Base()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            Monitor.Inform(new InformationNotification($"{nameof(PatchRequest2Base<TOperation>)} constructor started", string.Empty));
            try
            {
                this.OnInitialization();
                this.OnInitialized();
                this.AddSchema(ProtocolSchemaIdentifiers.Version2PatchOperation);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                Monitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                Monitor.Inform(new InformationNotification($"{nameof(PatchRequest2Base<TOperation>)} constructor finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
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
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            Monitor.Inform(new InformationNotification($"{nameof(PatchRequest2Base<TOperation>)}.{nameof(AddOperation)} started", $"Parameter operation = {operation?.ToString() ?? "null"}"));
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
                Monitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                Monitor.Inform(new InformationNotification($"{nameof(PatchRequest2Base<TOperation>)}.{nameof(AddOperation)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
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