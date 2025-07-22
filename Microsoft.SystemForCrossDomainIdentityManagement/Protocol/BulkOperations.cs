//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Runtime.Serialization;

    [DataContract]
    public abstract class BulkOperations<TOperation> : Schematized where TOperation : BulkOperation
    {
        // Static monitor instance so this class can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        [DataMember(Name = ProtocolAttributeNames.Operations, Order = 2)]
        private List<TOperation> operations;
        private IReadOnlyCollection<TOperation> operationsWrapper;

        private object thisLock;

        protected BulkOperations(string schemaIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{this.GetType().Name} constructor started; schemaIdentifier: {schemaIdentifier ?? "null"}",
                    string.Empty));
            try
            {
                if (string.IsNullOrWhiteSpace(schemaIdentifier))
                {
                    throw new ArgumentNullException(nameof(schemaIdentifier));
                }

                this.AddSchema(schemaIdentifier);
                this.OnInitialization();
                this.OnInitialized();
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
                        $"{this.GetType().Name} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public IReadOnlyCollection<TOperation> Operations => this.operationsWrapper;

        public void AddOperation(TOperation operation)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(AddOperation)} started",
                    $"operation identifier: {operation?.Identifier ?? "null"}"));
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
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(AddOperation)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext _) => this.OnInitialized();

        [OnDeserializing]
        private void OnDeserializing(StreamingContext _) => this.OnInitialization();
       
        private void OnInitialization()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(OnInitialization)} started", string.Empty));
            try
            {
                this.thisLock = new object();
                this.operations = new List<TOperation>();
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
                        $"{nameof(OnInitialization)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private void OnInitialized() => this.operationsWrapper = this.operations.AsReadOnly();
    }
}
