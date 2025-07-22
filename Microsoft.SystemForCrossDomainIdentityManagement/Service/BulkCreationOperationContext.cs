//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    internal sealed class BulkCreationOperationContext : BulkOperationContextBase<Resource>, IBulkCreationOperationContext
    {
        private readonly IBulkCreationOperationState receivedState;

        // Fallback monitor instance in case this class is used outside of DI
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public BulkCreationOperationContext(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation)
        {
            Exception caughtException = null;
            Stopwatch stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(BulkCreationOperationContext)} constructor started",
                    $"request is null: {request == null}, operation is null: {operation == null}"));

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

                this.receivedState = new BulkCreationOperationState(request, operation, this);
                this.Initialize(this.receivedState);
                this.PendingState = new BulkOperationState<Resource>(request, operation, this);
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
                        $"{nameof(BulkCreationOperationContext)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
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
            Exception caughtException = null;
            Stopwatch stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(BulkCreationOperationContext)}.{nameof(AddDependent)} started",
                    $"dependent is null: {dependent == null}"));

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
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(BulkCreationOperationContext)}.{nameof(AddDependent)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public void AddSubordinate(IBulkUpdateOperationContext subordinate)
        {
            Exception caughtException = null;
            Stopwatch stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(BulkCreationOperationContext)}.{nameof(AddSubordinate)} started",
                    $"subordinate is null: {subordinate == null}"));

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
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(BulkCreationOperationContext)}.{nameof(AddSubordinate)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}