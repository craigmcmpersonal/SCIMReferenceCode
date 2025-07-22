//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    internal sealed class BulkUpdateOperationContext : BulkOperationContextBase<IPatch>, IBulkUpdateOperationContext
    {
        private readonly IBulkUpdateOperationState receivedState;

        // Fallback monitor instance in case this class is used outside of DI
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public BulkUpdateOperationContext(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation)
        {
            Exception caughtException = null;
            var stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(BulkUpdateOperationContext)} constructor started",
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

                this.receivedState = new BulkUpdateOperationState(request, operation, this);
                this.Initialize(this.receivedState);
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
                        $"{nameof(BulkUpdateOperationContext)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public BulkUpdateOperationContext(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation,
            IBulkCreationOperationContext parent)
        {
            Exception caughtException = null;
            var stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(BulkUpdateOperationContext)} constructor (with parent) started",
                    $"request is null: {request == null}, operation is null: {operation == null}, parent is null: {parent == null}"));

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

                this.receivedState = new BulkUpdateOperationState(request, operation, this, parent);
                this.Initialize(this.receivedState);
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
                        $"{nameof(BulkUpdateOperationContext)} constructor (with parent) finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public IReadOnlyCollection<IBulkCreationOperationContext> Dependencies => this.receivedState.Dependencies;
        
        public IBulkCreationOperationContext Parent => this.receivedState.Parent;

        public void AddDependency(IBulkCreationOperationContext dependency)
        {
            Exception caughtException = null;
            var stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(BulkUpdateOperationContext)}.{nameof(AddDependency)} started",
                    $"dependency is null: {dependency == null}"));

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
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(BulkUpdateOperationContext)}.{nameof(AddDependency)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}
