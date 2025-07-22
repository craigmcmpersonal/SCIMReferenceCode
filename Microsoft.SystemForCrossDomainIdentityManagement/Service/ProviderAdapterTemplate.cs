// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Net.Http;
    using System.Threading.Tasks;

    public abstract class ProviderAdapterTemplate<T> : IProviderAdapter<T> where T : Resource
    {
        // Static monitor instance so the adapter can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected ProviderAdapterTemplate(IProvider provider)
        {
            this.Provider = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        public IProvider Provider
        {
            get;
            set;
        }

        public abstract string SchemaIdentifier { get; }

        public virtual async Task<Resource> Create(HttpRequestMessage request, Resource resource, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Create)} started", $"correlationId: {correlationIdentifier}, resourceType: {resource?.GetType().Name}"));
            try
            {
                if (null == request)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                if (null == resource)
                {
                    throw new ArgumentNullException(nameof(resource));
                }

                if (string.IsNullOrWhiteSpace(correlationIdentifier))
                {
                    throw new ArgumentNullException(nameof(correlationIdentifier));
                }

                IReadOnlyCollection<IExtension> extensions = this.ReadExtensions();
                IRequest<Resource> creationRequest = new CreationRequest(request, resource, correlationIdentifier, extensions);
                Resource result = await this.Provider.CreateAsync(creationRequest).ConfigureAwait(false);
                return result;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Create)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual IResourceIdentifier CreateResourceIdentifier(string identifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(CreateResourceIdentifier)} started", $"identifier: {identifier}"));
            IResourceIdentifier result = null;
            try
            {
                if (string.IsNullOrWhiteSpace(identifier))
                {
                    throw new ArgumentNullException(nameof(identifier));
                }

                result =
                    new ResourceIdentifier()
                    {
                        Identifier = identifier,
                        SchemaIdentifier = this.SchemaIdentifier
                    };
                return result;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(CreateResourceIdentifier)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual async Task Delete(HttpRequestMessage request, string identifier, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Delete)} started", $"identifier: {identifier}, correlationId: {correlationIdentifier}"));
            try
            {
                if (null == request)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                if (string.IsNullOrWhiteSpace(identifier))
                {
                    throw new ArgumentNullException(nameof(identifier));
                }

                if (string.IsNullOrWhiteSpace(correlationIdentifier))
                {
                    throw new ArgumentNullException(nameof(correlationIdentifier));
                }

                IReadOnlyCollection<IExtension> extensions = this.ReadExtensions();
                IResourceIdentifier resourceIdentifier = this.CreateResourceIdentifier(identifier);
                IRequest<IResourceIdentifier> deletionRequest =
                    new DeletionRequest(request, resourceIdentifier, correlationIdentifier, extensions);
                await this.Provider.DeleteAsync(deletionRequest).ConfigureAwait(false);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Delete)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual string GetPath(HttpRequestMessage request)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(GetPath)} started", string.Empty));
            try
            {
                IReadOnlyCollection<IExtension> extensions = this.ReadExtensions();
                if (extensions != null && extensions.TryGetPath(this.SchemaIdentifier, out string result))
                {
                    return result;
                }

                string fallback = new SchemaIdentifier(this.SchemaIdentifier).FindPath();
                return fallback;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(GetPath)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual async Task<QueryResponseBase> Query(
            HttpRequestMessage request,
            IReadOnlyCollection<IFilter> filters,
            IReadOnlyCollection<string> requestedAttributePaths,
            IReadOnlyCollection<string> excludedAttributePaths,
            IPaginationParameters paginationParameters,
            string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Query)} started", $"correlationId: {correlationIdentifier}"));
            try
            {
                if (null == request)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                if (null == requestedAttributePaths)
                {
                    throw new ArgumentNullException(nameof(requestedAttributePaths));
                }

                if (null == excludedAttributePaths)
                {
                    throw new ArgumentNullException(nameof(excludedAttributePaths));
                }

                if (string.IsNullOrWhiteSpace(correlationIdentifier))
                {
                    throw new ArgumentNullException(nameof(correlationIdentifier));
                }

                string path = this.GetPath(request);
                IQueryParameters queryParameters =
                    new QueryParameters(this.SchemaIdentifier, path, filters, requestedAttributePaths, excludedAttributePaths);
                queryParameters.PaginationParameters = paginationParameters;
                IReadOnlyCollection<IExtension> extensions = this.ReadExtensions();
                IRequest<IQueryParameters> queryRequest =
                    new QueryRequest(request, queryParameters, correlationIdentifier, extensions);
                QueryResponseBase result = await this.Provider.PaginateQueryAsync(queryRequest).ConfigureAwait(false);

                return result;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Query)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private IReadOnlyCollection<IExtension> ReadExtensions()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(ReadExtensions)} started", string.Empty));
            try
            {
                IReadOnlyCollection<IExtension> result;
                try
                {
                    result = this.Provider.Extensions;
                }
                catch (NotImplementedException)
                {
                    result = null;
                }
                return result;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(ReadExtensions)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual async Task<Resource> Replace(
            HttpRequestMessage request,
            Resource resource,
            string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Replace)} started", $"correlationId: {correlationIdentifier}, resourceType: {resource?.GetType().Name}"));
            try
            {
                if (null == request)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                if (null == resource)
                {
                    throw new ArgumentNullException(nameof(resource));
                }

                if (string.IsNullOrWhiteSpace(correlationIdentifier))
                {
                    throw new ArgumentNullException(nameof(correlationIdentifier));
                }

                IReadOnlyCollection<IExtension> extensions = this.ReadExtensions();
                IRequest<Resource> replaceRequest = new ReplaceRequest(request, resource, correlationIdentifier, extensions);
                Resource result = await this.Provider.ReplaceAsync(replaceRequest).ConfigureAwait(false);
                return result;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Replace)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual async Task<Resource> Retrieve(
            HttpRequestMessage request,
            string identifier,
            IReadOnlyCollection<string> requestedAttributePaths,
            IReadOnlyCollection<string> excludedAttributePaths,
            string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Retrieve)} started", $"identifier: {identifier}, correlationId: {correlationIdentifier}"));
            try
            {
                if (null == request)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                if (string.IsNullOrWhiteSpace(identifier))
                {
                    throw new ArgumentNullException(nameof(identifier));
                }

                if (null == requestedAttributePaths)
                {
                    throw new ArgumentNullException(nameof(requestedAttributePaths));
                }

                if (string.IsNullOrWhiteSpace(correlationIdentifier))
                {
                    throw new ArgumentNullException(nameof(correlationIdentifier));
                }

                string path = this.GetPath(request);
                IResourceRetrievalParameters retrievalParameters =
                    new ResourceRetrievalParameters(
                            this.SchemaIdentifier,
                            path,
                            identifier,
                            requestedAttributePaths,
                            excludedAttributePaths);
                IReadOnlyCollection<IExtension> extensions = this.ReadExtensions();
                IRequest<IResourceRetrievalParameters> retrievalRequest =
                    new RetrievalRequest(request, retrievalParameters, correlationIdentifier, extensions);
                Resource result = await this.Provider.RetrieveAsync(retrievalRequest).ConfigureAwait(false);
                return result;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Retrieve)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual async Task Update(
            HttpRequestMessage request,
            string identifier,
            PatchRequestBase patchRequest,
            string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Update)} started", $"identifier: {identifier}, correlationId: {correlationIdentifier}"));
            try
            {
                if (null == request)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                if (string.IsNullOrWhiteSpace(correlationIdentifier))
                {
                    throw new ArgumentNullException(nameof(correlationIdentifier));
                }

                IResourceIdentifier resourceIdentifier = this.CreateResourceIdentifier(identifier);
                IPatch patch =
                    new Patch
                    {
                        ResourceIdentifier = resourceIdentifier,
                        PatchRequest = patchRequest
                    };
                IReadOnlyCollection<IExtension> extensions = this.ReadExtensions();
                IRequest<IPatch> updateRequest = new UpdateRequest(request, patch, correlationIdentifier, extensions);
                await this.Provider.UpdateAsync(updateRequest).ConfigureAwait(false);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ProviderAdapterTemplate<T>)}.{nameof(Update)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}
