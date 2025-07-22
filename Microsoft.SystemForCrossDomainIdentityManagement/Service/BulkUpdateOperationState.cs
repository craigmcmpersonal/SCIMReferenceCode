//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Diagnostics;

    internal class BulkUpdateOperationState : BulkOperationStateBase<IPatch>, IBulkUpdateOperationState
    {
        // Static monitor instance so this non-DI class can still emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private readonly List<IBulkCreationOperationContext> dependencies;
        private readonly IReadOnlyCollection<IBulkCreationOperationContext> dependenciesWrapper;

        public BulkUpdateOperationState(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation,
            IBulkOperationContext<IPatch> context)
            : base(request, operation, context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(BulkUpdateOperationState)} constructor. request: {request?.ToString() ?? "null"}, operation: {operation?.Identifier ?? "null"}, context: {context?.ToString() ?? "null"}"));
            try
            {
                this.dependencies = new List<IBulkCreationOperationContext>();
                this.dependenciesWrapper = this.dependencies.AsReadOnly();
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exitMessage = caughtException == null
                    ? $"Exiting {nameof(BulkUpdateOperationState)} constructor successfully in {stopwatch.Elapsed.TotalMilliseconds} ms."
                    : $"Exiting {nameof(BulkUpdateOperationState)} constructor with exception {caughtException.GetType().Name} in {stopwatch.Elapsed.TotalMilliseconds} ms.";
                StaticMonitor.Inform(InformationNotificationFactory.Instance.CreateNotification(exitMessage));
            }
        }

        public BulkUpdateOperationState(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation,
            IBulkOperationContext<IPatch> context,
            IBulkCreationOperationContext parent)
            : this(request, operation, context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(BulkUpdateOperationState)} constructor (with parent). request: {request?.ToString() ?? "null"}, operation: {operation?.Identifier ?? "null"}, context: {context?.ToString() ?? "null"}, parent: {parent?.ToString() ?? "null"}"));
            try
            {
                this.Parent = parent ?? throw new ArgumentNullException(nameof(parent));
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exitMessage = caughtException == null
                    ? $"Exiting {nameof(BulkUpdateOperationState)} constructor (with parent) successfully in {stopwatch.Elapsed.TotalMilliseconds} ms."
                    : $"Exiting {nameof(BulkUpdateOperationState)} constructor (with parent) with exception {caughtException.GetType().Name} in {stopwatch.Elapsed.TotalMilliseconds} ms.";
                StaticMonitor.Inform(InformationNotificationFactory.Instance.CreateNotification(exitMessage));
            }
        }

        public IReadOnlyCollection<IBulkCreationOperationContext> Dependencies => this.dependenciesWrapper;
        
        public IBulkCreationOperationContext Parent
        {
            get;
            private set;
        }

        public void AddDependency(IBulkCreationOperationContext dependency)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(BulkUpdateOperationState)}.{nameof(AddDependency)}. dependency: {dependency?.ToString() ?? "null"}"));
            try
            {
                if (null == dependency)
                {
                    throw new ArgumentNullException(nameof(dependency));
                }

                if (this.Context.State != this.Context.ReceivedState)
                {
                    throw new InvalidOperationException(
                        SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidState);
                }

                this.dependencies.Add(dependency);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exitMessage = caughtException == null
                    ? $"Exiting {nameof(BulkUpdateOperationState)}.{nameof(AddDependency)} successfully in {stopwatch.Elapsed.TotalMilliseconds} ms."
                    : $"Exiting {nameof(BulkUpdateOperationState)}.{nameof(AddDependency)} with exception {caughtException.GetType().Name} in {stopwatch.Elapsed.TotalMilliseconds} ms.";
                StaticMonitor.Inform(InformationNotificationFactory.Instance.CreateNotification(exitMessage));
            }
        }

        public override void Complete(BulkResponseOperation response)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(BulkUpdateOperationState)}.{nameof(Complete)}. response: {response?.ToString() ?? "null"}"));
            try
            {
                if (null == response)
                {
                    throw new ArgumentNullException(nameof(response));
                }

                if (this.Context.State != this.Context.ReceivedState && this.Context.State != this.Context.PreparedState)
                {
                    throw new InvalidOperationException(
                        SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidStateTransition);
                }

                IBulkOperationState<IPatch> completionState;
                if (response.Response is ErrorResponse)
                {
                    completionState = this.Context.FaultedState;
                }
                else
                {
                    completionState = this.Context.ProcessedState;
                }

                if (this == completionState)
                {
                    this.Response = response;
                    this.Context.State = this;

                    if (this.Parent != null)
                    {
                        this.Parent.Complete(response);
                    }
                }
                else
                {
                    completionState.Complete(response);
                }
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exitMessage = caughtException == null
                    ? $"Exiting {nameof(BulkUpdateOperationState)}.{nameof(Complete)} successfully in {stopwatch.Elapsed.TotalMilliseconds} ms."
                    : $"Exiting {nameof(BulkUpdateOperationState)}.{nameof(Complete)} with exception {caughtException.GetType().Name} in {stopwatch.Elapsed.TotalMilliseconds} ms.";
                StaticMonitor.Inform(InformationNotificationFactory.Instance.CreateNotification(exitMessage));
            }
        }

        private void Fault(HttpStatusCode statusCode, ErrorType? errorType = null)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(BulkUpdateOperationState)}.{nameof(Fault)}. statusCode: {statusCode}, errorType: {errorType?.ToString() ?? "null"}"));
            try
            {
                ErrorResponse error =
                            new ErrorResponse()
                            {
                                Status = statusCode
                            };
                if (errorType.HasValue)
                {
                    error.ErrorType = errorType.Value;
                }
                BulkResponseOperation response =
                    new BulkResponseOperation(this.Operation.Identifier)
                    {
                        Response = error
                    };
                this.Complete(response);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exitMessage = caughtException == null
                    ? $"Exiting {nameof(BulkUpdateOperationState)}.{nameof(Fault)} successfully in {stopwatch.Elapsed.TotalMilliseconds} ms."
                    : $"Exiting {nameof(BulkUpdateOperationState)}.{nameof(Fault)} with exception {caughtException.GetType().Name} in {stopwatch.Elapsed.TotalMilliseconds} ms.";
                StaticMonitor.Inform(InformationNotificationFactory.Instance.CreateNotification(exitMessage));
            }
        }

        public override bool TryPrepareRequest(out IRequest<IPatch> request)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(BulkUpdateOperationState)}.{nameof(TryPrepareRequest)}."));
            try
            {
                request = null;

                PatchRequest2 patchRequest;
                switch (this.Operation.Data)
                {
                    case PatchRequest2 patchrequest2:
                        patchRequest = patchrequest2;
                        break;
                    default:
                        dynamic operationDataJson = JsonConvert.DeserializeObject(Operation.Data.ToString());
                        IReadOnlyCollection<PatchOperation2Combined> patchOperations =
                            operationDataJson.Operations.ToObject<List<PatchOperation2Combined>>();
                        patchRequest = new PatchRequest2(patchOperations);
                        break;
                }
                IPatch patch =
                    new Patch()
                    {
                        PatchRequest = patchRequest
                    };
                IRequest<IPatch> requestBuffer =
                    new UpdateRequest(
                        this.BulkRequest.Request,
                        patch,
                        this.BulkRequest.CorrelationIdentifier,
                        this.BulkRequest.Extensions);

                Uri resourceIdentifier;
                if (this.Parent != null)
                {
                    if (null == this.Parent.Response || null == this.Parent.Response.Location)
                    {
                        this.Fault(HttpStatusCode.NotFound, ErrorType.noTarget);
                        return false;
                    }

                    resourceIdentifier = this.Parent.Response.Location;
                }
                else
                {
                    if (null == this.BulkRequest || null == this.BulkRequest.BaseResourceIdentifier)
                    {
                        throw new InvalidOperationException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidState);
                    }

                    if (null == this.Operation.Path)
                    {
                        this.Fault(HttpStatusCode.BadRequest);
                        return false;
                    }

                    resourceIdentifier = new Uri(this.BulkRequest.BaseResourceIdentifier, this.Operation.Path);
                }

                if
                (
                    !UniformResourceIdentifier.TryParse(resourceIdentifier, this.BulkRequest.Extensions,
                    out IUniformResourceIdentifier parsedIdentifier) || null == parsedIdentifier
                    || null == parsedIdentifier.Identifier
                )
                {
                    this.Fault(HttpStatusCode.BadRequest);
                    return false;
                }

                requestBuffer.Payload.ResourceIdentifier = parsedIdentifier.Identifier;

                if (this.Dependencies.Any())
                {
                    foreach (IBulkCreationOperationContext dependency in this.Dependencies)
                    {
                        if
                        (
                                null == dependency.Response
                            || null == dependency.Response.Location
                            || !UniformResourceIdentifier.TryParse(
                                    dependency.Response.Location,
                                    this.BulkRequest.Extensions,
                                    out IUniformResourceIdentifier dependentResourceIdentifier)
                            || null == dependentResourceIdentifier.Identifier
                            || string.IsNullOrWhiteSpace(dependentResourceIdentifier.Identifier.Identifier)
                        )
                        {
                            this.Fault(HttpStatusCode.NotFound, ErrorType.noTarget);
                            return false;
                        }

                        if
                        (
                            !patchRequest.TryFindReference(
                                dependency.Operation.Identifier,
                                out IReadOnlyCollection<OperationValue> references)
                        )
                        {
                            this.Fault(HttpStatusCode.InternalServerError);
                            return false;
                        }

                        foreach (OperationValue value in references)
                        {
                            value.Value = dependentResourceIdentifier.Identifier.Identifier;
                        }
                    }
                }

                request = requestBuffer;
                return true;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exitMessage = caughtException == null
                    ? $"Exiting {nameof(BulkUpdateOperationState)}.{nameof(TryPrepareRequest)} successfully in {stopwatch.Elapsed.TotalMilliseconds} ms."
                    : $"Exiting {nameof(BulkUpdateOperationState)}.{nameof(TryPrepareRequest)} with exception {caughtException.GetType().Name} in {stopwatch.Elapsed.TotalMilliseconds} ms.";
                StaticMonitor.Inform(InformationNotificationFactory.Instance.CreateNotification(exitMessage));
            }
        }
    }
}
