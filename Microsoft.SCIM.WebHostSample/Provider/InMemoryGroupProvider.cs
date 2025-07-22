// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM.WebHostSample.Provider
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Net;
    using System.Threading.Tasks;
    using System.Web.Http;
    using Microsoft.SCIM;

    public class InMemoryGroupProvider : ProviderBase
    {
        private readonly InMemoryStorage storage;

        public InMemoryGroupProvider()
        {
            this.storage = InMemoryStorage.Instance;
        }

        public override Task<Resource> CreateAsync(Resource resource, string correlationIdentifier)
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(CreateAsync)} with parameters resource.Identifier={resource?.Identifier}, correlationIdentifier={correlationIdentifier}."));
            Exception __exception = null;
            try
            {
                if (resource.Identifier != null)
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                Core2Group group = resource as Core2Group;

                if (string.IsNullOrWhiteSpace(group.DisplayName))
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                IEnumerable<Core2Group> exisitingGroups = this.storage.Groups.Values;
                if
                (
                    exisitingGroups.Any(
                        (Core2Group exisitingGroup) =>
                            string.Equals(exisitingGroup.DisplayName, group.DisplayName, StringComparison.Ordinal))
                )
                {
                    throw new HttpResponseException(HttpStatusCode.Conflict);
                }
                //Update Metadata
                DateTime created = DateTime.UtcNow;
                group.Metadata.Created = created;
                group.Metadata.LastModified = created;

                string resourceIdentifier = Guid.NewGuid().ToString();
                resource.Identifier = resourceIdentifier;
                this.storage.Groups.Add(resourceIdentifier, group);

                return Task.FromResult(resource);
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(CreateAsync)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        public override Task DeleteAsync(IResourceIdentifier resourceIdentifier, string correlationIdentifier)
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(DeleteAsync)} with parameters resourceIdentifier={resourceIdentifier?.Identifier}, correlationIdentifier={correlationIdentifier}."));
            Exception __exception = null;
            try
            {
                if (string.IsNullOrWhiteSpace(resourceIdentifier?.Identifier))
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                string identifier = resourceIdentifier.Identifier;

                if (this.storage.Groups.ContainsKey(identifier))
                {
                    this.storage.Groups.Remove(identifier);
                }

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(DeleteAsync)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        public override Task<Resource[]> QueryAsync(IQueryParameters parameters, string correlationIdentifier)
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(QueryAsync)} with parameters correlationIdentifier={correlationIdentifier}."));
            Exception __exception = null;
            try
            {
                if (parameters == null)
                {
                    throw new ArgumentNullException(nameof(parameters));
                }

                if (string.IsNullOrWhiteSpace(correlationIdentifier))
                {
                    throw new ArgumentNullException(nameof(correlationIdentifier));
                }

                if (null == parameters.AlternateFilters)
                {
                    throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidParameters);
                }

                if (string.IsNullOrWhiteSpace(parameters.SchemaIdentifier))
                {
                    throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidParameters);
                }

                IEnumerable<Resource> results;
                IFilter queryFilter = parameters.AlternateFilters.SingleOrDefault();

                var predicate = PredicateBuilder.False<Core2Group>();
                Expression<Func<Core2Group, bool>> predicateAnd;
                predicateAnd = PredicateBuilder.True<Core2Group>();

                if (queryFilter == null)
                {
                    results = this.storage.Groups.Values.Select(
                        (Core2Group user) => user as Resource);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(queryFilter.AttributePath))
                    {
                        throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidParameters);
                    }

                    if (string.IsNullOrWhiteSpace(queryFilter.ComparisonValue))
                    {
                        throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidParameters);
                    }

                    if (queryFilter.FilterOperator != ComparisonOperator.Equals)
                    {
                        throw new NotSupportedException(string.Format(SystemForCrossDomainIdentityManagementServiceResources.ExceptionFilterOperatorNotSupportedTemplate, queryFilter.FilterOperator));
                    }


                    if (queryFilter.AttributePath.Equals(AttributeNames.DisplayName))
                    {
                        
                        string displayName = queryFilter.ComparisonValue;
                        predicateAnd = predicateAnd.And(p => string.Equals(p.DisplayName, displayName, StringComparison.OrdinalIgnoreCase));
                      
                    }
                    else
                    {
                        throw new NotSupportedException(string.Format(SystemForCrossDomainIdentityManagementServiceResources.ExceptionFilterAttributePathNotSupportedTemplate, queryFilter.AttributePath));
                    }
                }
                
                predicate = predicate.Or(predicateAnd);
                results = this.storage.Groups.Values.Where(predicate.Compile());

                return Task.FromResult(results.ToArray());
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(QueryAsync)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        public override Task<Resource> ReplaceAsync(Resource resource, string correlationIdentifier)
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(ReplaceAsync)} with parameters resource.Identifier={resource?.Identifier}, correlationIdentifier={correlationIdentifier}."));
            Exception __exception = null;
            try
            {
                if (resource.Identifier == null)
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                Core2Group group = resource as Core2Group;

                if (string.IsNullOrWhiteSpace(group.DisplayName))
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                Core2Group exisitingGroups = resource as Core2Group;
                if
                (
                    this.storage.Groups.Values.Any(
                        (Core2Group exisitingUser) =>
                            string.Equals(exisitingUser.DisplayName, group.DisplayName, StringComparison.Ordinal) &&
                            !string.Equals(exisitingUser.Identifier, group.Identifier, StringComparison.OrdinalIgnoreCase))
                )
                {
                    throw new HttpResponseException(HttpStatusCode.Conflict);
                }

                if (!this.storage.Groups.TryGetValue(group.Identifier, out Core2Group _))
                {
                    throw new HttpResponseException(HttpStatusCode.NotFound);
                }

                // Update metadata
                group.Metadata.Created = exisitingGroups.Metadata.Created;
                group.Metadata.LastModified = DateTime.UtcNow;

                this.storage.Groups[group.Identifier] = group;
                Resource result = group as Resource;
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(ReplaceAsync)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        public override Task<Resource> RetrieveAsync(IResourceRetrievalParameters parameters, string correlationIdentifier)
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(RetrieveAsync)} with parameters correlationIdentifier={correlationIdentifier}."));
            Exception __exception = null;
            try
            {
                if (parameters == null)
                {
                    throw new ArgumentNullException(nameof(parameters));
                }

                if (string.IsNullOrWhiteSpace(correlationIdentifier))
                {
                    throw new ArgumentNullException(nameof(correlationIdentifier));
                }

                if (string.IsNullOrEmpty(parameters?.ResourceIdentifier?.Identifier))
                {
                    throw new ArgumentNullException(nameof(parameters));
                }

                string identifier = parameters.ResourceIdentifier.Identifier;

                if (this.storage.Groups.ContainsKey(identifier))
                {
                    if (this.storage.Groups.TryGetValue(identifier, out Core2Group group))
                    {
                        Resource result = group as Resource;
                        return Task.FromResult(result);
                    }
                }

                throw new HttpResponseException(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(RetrieveAsync)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        public override Task UpdateAsync(IPatch patch, string correlationIdentifier)
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(UpdateAsync)} with parameters patch.ResourceIdentifier={patch?.ResourceIdentifier?.Identifier}, correlationIdentifier={correlationIdentifier}."));
            Exception __exception = null;
            try
            {
                if (null == patch)
                {
                    throw new ArgumentNullException(nameof(patch));
                }

                if (null == patch.ResourceIdentifier)
                {
                    throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidOperation);
                }

                if (string.IsNullOrWhiteSpace(patch.ResourceIdentifier.Identifier))
                {
                    throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidOperation);
                }

                if (null == patch.PatchRequest)
                {
                    throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidOperation);
                }

                PatchRequest2 patchRequest =
                    patch.PatchRequest as PatchRequest2;

                if (null == patchRequest)
                {
                    string unsupportedPatchTypeName = patch.GetType().FullName;
                    throw new NotSupportedException(unsupportedPatchTypeName);
                }

                if (this.storage.Groups.TryGetValue(patch.ResourceIdentifier.Identifier, out Core2Group group))
                {
                    group.Apply(patchRequest);
                    // Update metadata
                    group.Metadata.LastModified = DateTime.UtcNow;
                }
                else
                {
                    throw new HttpResponseException(HttpStatusCode.NotFound);
                }

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(UpdateAsync)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }
    }
}
