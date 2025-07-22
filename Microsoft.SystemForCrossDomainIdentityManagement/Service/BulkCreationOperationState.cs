namespace Microsoft.SCIM
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Globalization;
    using System.Linq;

    /// <summary>
    /// Represents the state of a bulk *creation* operation.  Every public method now emits detailed entry/exit
    /// diagnostics via the globally-available <see cref="IMonitor"/> interface. The logging is performed through a
    /// lazily-constructed <see cref="ConsoleMonitor"/> because this type is instantiated outside of the ASP.NET Core
    /// DI container.
    /// </summary>
    internal class BulkCreationOperationState : BulkOperationStateBase<Resource>, IBulkCreationOperationState
    {
        private const string RelativeResourceIdentifierTemplate = "/{0}/{1}";

        // Static monitor instance so we can log from this non-DI class without risking cycles
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private readonly List<IBulkUpdateOperationContext> dependents;
        private readonly IReadOnlyCollection<IBulkUpdateOperationContext> dependentsWrapper;

        private readonly IRequest<Resource> creationRequest;

        private readonly List<IBulkUpdateOperationContext> subordinates;
        private readonly IReadOnlyCollection<IBulkUpdateOperationContext> subordinatesWrapper;

        private readonly IBulkCreationOperationContext typedContext;

        public BulkCreationOperationState(
            IRequest<BulkRequest2> request,
            BulkRequestOperation operation,
            IBulkCreationOperationContext context)
            : base(request, operation, context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(BulkCreationOperationState)} ctor started", operation?.Identifier ?? string.Empty));
            try
            {
                this.typedContext = context;

                this.dependents = new List<IBulkUpdateOperationContext>();
                this.dependentsWrapper = this.dependents.AsReadOnly();

                this.subordinates = new List<IBulkUpdateOperationContext>();
                this.subordinatesWrapper = this.subordinates.AsReadOnly();

                if (null == this.BulkRequest.BaseResourceIdentifier)
                {
                    throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidRequest);
                }

                if (null == this.Operation.Data)
                {
                    string invalidOperationExceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidOperationTemplate,
                            operation.Identifier);
                    throw new ArgumentException(invalidOperationExceptionMessage);
                }

                dynamic operationDataJson = JsonConvert.DeserializeObject(operation.Data.ToString());

                if (null != operationDataJson.schemas)
                {
                    object operationData = operation.Data;
                    Resource resource = null;

                    // USER -------------------------------------------------------------------------------------------
                    if (operationData.IsResourceType(SchemaIdentifiers.Core2User))
                    {
                        Core2EnterpriseUserBase user = operationDataJson.ToObject<Core2EnterpriseUser>();
                        resource = user;
                        if (user?.EnterpriseExtension?.Manager != null)
                        {
                            string resourceIdentifier =
                                string.Format(
                                    CultureInfo.InvariantCulture,
                                    BulkCreationOperationState.RelativeResourceIdentifierTemplate,
                                    ProtocolConstants.PathUsers,
                                    this.Operation.Identifier);
                            Uri patchResourceIdentifier = new Uri(resourceIdentifier, UriKind.Relative);

                            PatchOperation2Combined patchOperation =
                                PatchOperation2Combined.Create(
                                    OperationName.Add,
                                    AttributeNames.Manager,
                                    user.EnterpriseExtension.Manager.Value);

                            PatchRequest2 patchRequest = new PatchRequest2();
                            patchRequest.AddOperation(patchOperation);

                            this.AddSubordinate(patchResourceIdentifier, patchRequest, context);

                            // Remove the manager from the original user payload to avoid schema violations.
                            user.EnterpriseExtension.Manager = null;
                        }
                    }

                    // GROUP ------------------------------------------------------------------------------------------
                    if (operationData.IsResourceType(SchemaIdentifiers.Core2Group))
                    {
                        GroupBase group = operationDataJson.ToObject<Core2Group>();
                        resource = group;
                        if (group?.Members != null && group.Members.Any())
                        {
                            string resourceIdentifier =
                                string.Format(
                                    CultureInfo.InvariantCulture,
                                    BulkCreationOperationState.RelativeResourceIdentifierTemplate,
                                    ProtocolConstants.PathGroups,
                                    this.Operation.Identifier);
                            Uri patchResourceIdentifier = new Uri(resourceIdentifier, UriKind.Relative);

                            PatchRequest2 patchRequest = new PatchRequest2();
                            foreach (Member member in group.Members)
                            {
                                if (member == null || string.IsNullOrWhiteSpace(member.Value))
                                {
                                    continue;
                                }

                                string memberValue = System.Text.Json.JsonSerializer.Serialize(member);
                                if (!string.IsNullOrWhiteSpace(memberValue))
                                {
                                    PatchOperation2Combined patchOperation =
                                        PatchOperation2Combined.Create(
                                            OperationName.Add,
                                            AttributeNames.Members,
                                            memberValue);
                                    patchRequest.AddOperation(patchOperation);
                                }
                            }

                            this.AddSubordinate(patchResourceIdentifier, patchRequest, context);

                            // Remove the members from the original group payload to avoid schema violations.
                            group.Members = null;
                        }
                    }

                    if (null == resource)
                    {
                        string invalidOperationExceptionMessage =
                            string.Format(
                                CultureInfo.InvariantCulture,
                                SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidOperationTemplate,
                                operation.Identifier);
                        throw new ArgumentException(invalidOperationExceptionMessage);
                    }

                    this.creationRequest = new CreationRequest(
                        request.Request,
                        resource,
                        request.CorrelationIdentifier,
                        request.Extensions);
                }
                else
                {
                    string invalidOperationExceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidOperationTemplate,
                            operation.Identifier);
                    throw new ArgumentException(invalidOperationExceptionMessage);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(BulkCreationOperationState)} ctor finished. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException?.Message ?? "none")}", operation?.Identifier ?? string.Empty));
            }
        }

        public IReadOnlyCollection<IBulkUpdateOperationContext> Dependents => this.dependentsWrapper;

        public IReadOnlyCollection<IBulkUpdateOperationContext> Subordinates => this.subordinatesWrapper;

        public void AddDependent(IBulkUpdateOperationContext dependent)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(AddDependent)} started", string.Empty));
            try
            {
                if (null == dependent)
                {
                    throw new ArgumentNullException(nameof(dependent));
                }

                if (this.Context.State != this.Context.ReceivedState)
                {
                    throw new InvalidOperationException(
                        SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidState);
                }

                this.dependents.Add(dependent);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(AddDependent)} finished. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException?.Message ?? "none")}", string.Empty));
            }
        }

        public void AddSubordinate(IBulkUpdateOperationContext subordinate)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(AddSubordinate)}(context) started", string.Empty));
            try
            {
                if (null == subordinate)
                {
                    throw new ArgumentNullException(nameof(subordinate));
                }

                if (this.Context.State != this.Context.ReceivedState)
                {
                    throw new InvalidOperationException(
                        SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidState);
                }

                this.subordinates.Add(subordinate);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(AddSubordinate)}(context) finished. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException?.Message ?? "none")}", string.Empty));
            }
        }

        private void AddSubordinate(Uri resourceIdentifier, PatchRequest2 patchRequest, IBulkCreationOperationContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(AddSubordinate)}(patch) started", string.Empty));
            try
            {
                if (null == resourceIdentifier)
                {
                    throw new ArgumentNullException(nameof(resourceIdentifier));
                }

                if (null == patchRequest)
                {
                    throw new ArgumentNullException(nameof(patchRequest));
                }

                if (null == context)
                {
                    throw new ArgumentNullException(nameof(context));
                }

                BulkRequestOperation bulkPatchOperation =
                    BulkRequestOperation.CreatePatchOperation(resourceIdentifier, patchRequest);
                IBulkUpdateOperationContext patchOperationContext =
                    new BulkUpdateOperationContext(this.BulkRequest, bulkPatchOperation, context);
                this.AddSubordinate(patchOperationContext);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(AddSubordinate)}(patch) finished. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException?.Message ?? "none")}", string.Empty));
            }
        }

        public override void Complete(BulkResponseOperation response)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(Complete)} started", string.Empty));
            try
            {
                if (null == response)
                {
                    throw new ArgumentNullException(nameof(response));
                }

                if (!this.typedContext.Subordinates.Any())
                {
                    base.Complete(response);
                    return;
                }

                if (this.Context.State != this.Context.PreparedState && this.typedContext.State != this.typedContext.PendingState)
                {
                    throw new InvalidOperationException(
                        SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidStateTransition);
                }

                IBulkOperationState<Resource> nextState;
                if (response.Response is ErrorResponse)
                {
                    nextState = this.Context.FaultedState;
                }
                else if (this.typedContext.Subordinates.Any(item => !item.Completed))
                {
                    nextState = this.typedContext.PendingState;
                }
                else
                {
                    nextState = this.Context.ProcessedState;
                }

                if (this == nextState)
                {
                    if (this != this.typedContext.PendingState || null == this.Response)
                    {
                        this.Response = response;
                    }

                    this.Context.State = this;
                }
                else
                {
                    nextState.Complete(response);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(Complete)} finished. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException?.Message ?? "none")}", string.Empty));
            }
        }

        public override bool TryPrepareRequest(out IRequest<Resource> request)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(TryPrepareRequest)} started", string.Empty));
            try
            {
                request = this.creationRequest;
                return true;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(TryPrepareRequest)} finished. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException?.Message ?? "none")}", string.Empty));
            }
        }
    }
}
