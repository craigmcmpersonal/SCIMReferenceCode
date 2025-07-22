// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM.WebHostSample.Provider
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Threading.Tasks;
    using Microsoft.SCIM;
    using Microsoft.SCIM.WebHostSample.Resources;

    public class InMemoryProvider : ProviderBase
    {
        private readonly ProviderBase groupProvider;
        private readonly ProviderBase userProvider;

        // Static monitor instance so the provider can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private static readonly Lazy<IReadOnlyCollection<TypeScheme>> TypeSchema =
            new Lazy<IReadOnlyCollection<TypeScheme>>(
                () =>
                    new TypeScheme[]
                    { 
                        SampleTypeScheme.UserTypeScheme,
                        SampleTypeScheme.GroupTypeScheme, 
                        SampleTypeScheme.EnterpriseUserTypeScheme,
                        SampleTypeScheme.ResourceTypesTypeScheme,
                        SampleTypeScheme.SchemaTypeScheme,
                        SampleTypeScheme.ServiceProviderConfigTypeScheme
                    });

        private static readonly Lazy<IReadOnlyCollection<Core2ResourceType>> Types =
            new Lazy<IReadOnlyCollection<Core2ResourceType>>(
                () =>
                    new Core2ResourceType[] { SampleResourceTypes.UserResourceType, SampleResourceTypes.GroupResourceType } );


        public InMemoryProvider()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)} constructor started", string.Empty));
            try
            {
                this.groupProvider = new InMemoryGroupProvider();
                this.userProvider = new InMemoryUserProvider();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)} constructor finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override IReadOnlyCollection<Core2ResourceType> ResourceTypes => InMemoryProvider.Types.Value;
       
        public override IReadOnlyCollection<TypeScheme> Schema => InMemoryProvider.TypeSchema.Value;
        
        public override Task<Resource> CreateAsync(Resource resource, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(CreateAsync)} started", $"resourceType: {resource?.GetType().Name}, correlationId: {correlationIdentifier}"));
            try
            {
                if (resource is Core2EnterpriseUser)
                {
                    return this.userProvider.CreateAsync(resource, correlationIdentifier);
                }

                if (resource is Core2Group)
                {
                    return this.groupProvider.CreateAsync(resource, correlationIdentifier);
                }

                throw new NotImplementedException();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(CreateAsync)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override Task DeleteAsync(IResourceIdentifier resourceIdentifier, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(DeleteAsync)} started", $"schemaId: {resourceIdentifier?.SchemaIdentifier}, correlationId: {correlationIdentifier}"));
            try
            {
                if (resourceIdentifier.SchemaIdentifier.Equals(SchemaIdentifiers.Core2EnterpriseUser))
                {
                    return this.userProvider.DeleteAsync(resourceIdentifier, correlationIdentifier);
                }

                if (resourceIdentifier.SchemaIdentifier.Equals(SchemaIdentifiers.Core2Group))
                {
                    return this.groupProvider.DeleteAsync(resourceIdentifier, correlationIdentifier);
                }

                throw new  NotImplementedException();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(DeleteAsync)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override Task<Resource[]> QueryAsync(IQueryParameters parameters, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(QueryAsync)} started", $"schemaId: {parameters?.SchemaIdentifier}, correlationId: {correlationIdentifier}"));
            try
            {
                if (parameters.SchemaIdentifier.Equals(SchemaIdentifiers.Core2EnterpriseUser))
                {
                    return this.userProvider.QueryAsync(parameters, correlationIdentifier);
                }

                if (parameters.SchemaIdentifier.Equals(SchemaIdentifiers.Core2Group))
                {
                    return this.groupProvider.QueryAsync(parameters, correlationIdentifier);
                }

                throw new NotImplementedException();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(QueryAsync)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override Task<Resource> ReplaceAsync(Resource resource, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(ReplaceAsync)} started", $"resourceType: {resource?.GetType().Name}, correlationId: {correlationIdentifier}"));
            try
            {
                if (resource is Core2EnterpriseUser)
                {
                    return this.userProvider.ReplaceAsync(resource, correlationIdentifier);
                }

                if (resource is Core2Group)
                {
                    return this.groupProvider.ReplaceAsync(resource, correlationIdentifier);
                }

                throw new NotImplementedException();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(ReplaceAsync)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override Task<Resource> RetrieveAsync(IResourceRetrievalParameters parameters, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(RetrieveAsync)} started", $"schemaId: {parameters?.SchemaIdentifier}, correlationId: {correlationIdentifier}"));
            try
            {
                if (parameters.SchemaIdentifier.Equals(SchemaIdentifiers.Core2EnterpriseUser))
                {
                    return this.userProvider.RetrieveAsync(parameters, correlationIdentifier);
                }

                if (parameters.SchemaIdentifier.Equals(SchemaIdentifiers.Core2Group))
                {
                    return this.groupProvider.RetrieveAsync(parameters, correlationIdentifier);
                }

                throw new NotImplementedException();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(RetrieveAsync)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override Task UpdateAsync(IPatch patch, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(UpdateAsync)} started", $"resourceId: {patch?.ResourceIdentifier?.Identifier}, correlationId: {correlationIdentifier}"));
            try
            {
                if (patch == null)
                {
                    throw new ArgumentNullException(nameof(patch));
                }

                if (string.IsNullOrWhiteSpace(patch.ResourceIdentifier.Identifier))
                {
                    throw new ArgumentException(nameof(patch));
                }

                if (string.IsNullOrWhiteSpace(patch.ResourceIdentifier.SchemaIdentifier))
                {
                    throw new ArgumentException(nameof(patch));
                }

                if (patch.ResourceIdentifier.SchemaIdentifier.Equals(SchemaIdentifiers.Core2EnterpriseUser))
                {
                    return this.userProvider.UpdateAsync(patch, correlationIdentifier);
                }

                if (patch.ResourceIdentifier.SchemaIdentifier.Equals(SchemaIdentifiers.Core2Group))
                {
                    return this.groupProvider.UpdateAsync(patch, correlationIdentifier);
                }

                throw new NotImplementedException();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(InMemoryProvider)}.{nameof(UpdateAsync)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}