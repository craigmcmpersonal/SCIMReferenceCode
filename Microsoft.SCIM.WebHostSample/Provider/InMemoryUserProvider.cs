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

    public class InMemoryUserProvider : ProviderBase
    {
        private readonly InMemoryStorage storage;
        private readonly IMonitor monitor;

        public InMemoryUserProvider()
        {
            // Instantiate the monitor first so we can use it for logging below
            this.monitor = new ConsoleMonitor();
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(InMemoryUserProvider)} constructor."));

            Exception capturedException = null;
            try
            {
                this.storage = InMemoryStorage.Instance;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(InMemoryUserProvider)} constructor. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        public override Task<Resource> CreateAsync(Resource resource, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(CreateAsync)}. Parameters: resourceId={resource?.Identifier}, correlationIdentifier={correlationIdentifier}."));

            Exception capturedException = null;
            try
            {
                if (resource.Identifier != null)
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                Core2EnterpriseUser user = resource as Core2EnterpriseUser;
                if (string.IsNullOrWhiteSpace(user.UserName))
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                IEnumerable<Core2EnterpriseUser> exisitingUsers = this.storage.Users.Values;
                if
                (
                    exisitingUsers.Any(
                        (Core2EnterpriseUser exisitingUser) =>
                            string.Equals(exisitingUser.UserName, user.UserName, StringComparison.Ordinal))
                )
                {
                    throw new HttpResponseException(HttpStatusCode.Conflict);
                }

                // Update metadata
                DateTime created = DateTime.UtcNow;
                user.Metadata.Created = created;
                user.Metadata.LastModified = created; 
                
                string resourceIdentifier = Guid.NewGuid().ToString();
                resource.Identifier = resourceIdentifier;
                this.storage.Users.Add(resourceIdentifier, user);

                return Task.FromResult(resource);
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(CreateAsync)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        public override Task DeleteAsync(IResourceIdentifier resourceIdentifier, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(DeleteAsync)}. Parameters: resourceIdentifier={resourceIdentifier?.Identifier}, correlationIdentifier={correlationIdentifier}."));

            Exception capturedException = null;
            try
            {
                if (string.IsNullOrWhiteSpace(resourceIdentifier?.Identifier))
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                string identifier = resourceIdentifier.Identifier;

                if (this.storage.Users.ContainsKey(identifier))
                {
                    this.storage.Users.Remove(identifier);
                }

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(DeleteAsync)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        public override Task<Resource[]> QueryAsync(IQueryParameters parameters, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(QueryAsync)}. Parameters: correlationIdentifier={correlationIdentifier}."));

            Exception capturedException = null;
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
                var predicate = PredicateBuilder.False<Core2EnterpriseUser>();
                Expression<Func<Core2EnterpriseUser, bool>> predicateAnd;


                if (parameters.AlternateFilters.Count <= 0)
                {
                    results = this.storage.Users.Values.Select(
                        (Core2EnterpriseUser user) => user as Resource);
                }
                else
                {

                    foreach (IFilter queryFilter in parameters.AlternateFilters)
                    {
                        predicateAnd = PredicateBuilder.True<Core2EnterpriseUser>();

                        IFilter andFilter = queryFilter;
                        IFilter currentFilter = andFilter;
                        do
                        {
                            if (string.IsNullOrWhiteSpace(andFilter.AttributePath))
                            {
                                throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidParameters);
                            }

                            else if (string.IsNullOrWhiteSpace(andFilter.ComparisonValue))
                            {
                                throw new ArgumentException(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidParameters);
                            }

                            // UserName filter
                            else if (andFilter.AttributePath.Equals(AttributeNames.UserName, StringComparison.OrdinalIgnoreCase))
                            {
                                if (andFilter.FilterOperator != ComparisonOperator.Equals)
                                {
                                    throw new NotSupportedException(
                                        string.Format(SystemForCrossDomainIdentityManagementServiceResources.ExceptionFilterOperatorNotSupportedTemplate, andFilter.FilterOperator));
                                }

                                string userName = andFilter.ComparisonValue;
                                predicateAnd = predicateAnd.And(p => string.Equals(p.UserName, userName, StringComparison.OrdinalIgnoreCase));

                               
                            }

                            // ExternalId filter
                            else if (andFilter.AttributePath.Equals(AttributeNames.ExternalIdentifier, StringComparison.OrdinalIgnoreCase))
                            {
                                if (andFilter.FilterOperator != ComparisonOperator.Equals)
                                {
                                    throw new NotSupportedException(
                                        string.Format(SystemForCrossDomainIdentityManagementServiceResources.ExceptionFilterOperatorNotSupportedTemplate, andFilter.FilterOperator));
                                }

                                string externalIdentifier = andFilter.ComparisonValue;
                                predicateAnd = predicateAnd.And(p => string.Equals(p.ExternalIdentifier, externalIdentifier, StringComparison.OrdinalIgnoreCase));

                               
                            }

                            //Active Filter
                            else if (andFilter.AttributePath.Equals(AttributeNames.Active, StringComparison.OrdinalIgnoreCase))
                            {
                                if (andFilter.FilterOperator != ComparisonOperator.Equals)
                                {
                                    throw new NotSupportedException(
                                        string.Format(SystemForCrossDomainIdentityManagementServiceResources.ExceptionFilterOperatorNotSupportedTemplate, andFilter.FilterOperator));
                                }

                                bool active = bool.Parse(andFilter.ComparisonValue);
                                predicateAnd = predicateAnd.And(p => p.Active == active);

                            }

                            //LastModified filter
                            else if (andFilter.AttributePath.Equals($"{AttributeNames.Metadata}.{AttributeNames.LastModified}", StringComparison.OrdinalIgnoreCase))
                            {
                                if (andFilter.FilterOperator == ComparisonOperator.EqualOrGreaterThan)
                                {
                                    DateTime comparisonValue = DateTime.Parse(andFilter.ComparisonValue).ToUniversalTime();
                                    predicateAnd = predicateAnd.And(p => p.Metadata.LastModified >= comparisonValue);

                                   
                                }
                                else if (andFilter.FilterOperator == ComparisonOperator.EqualOrLessThan)
                                {
                                    DateTime comparisonValue = DateTime.Parse(andFilter.ComparisonValue).ToUniversalTime();
                                    predicateAnd = predicateAnd.And(p => p.Metadata.LastModified <= comparisonValue);

                                    
                                }
                                else
                                    throw new NotSupportedException(
                                        string.Format(SystemForCrossDomainIdentityManagementServiceResources.ExceptionFilterOperatorNotSupportedTemplate, andFilter.FilterOperator));



                            }
                            else
                                throw new NotSupportedException(
                                    string.Format(SystemForCrossDomainIdentityManagementServiceResources.ExceptionFilterAttributePathNotSupportedTemplate, andFilter.AttributePath));

                            currentFilter = andFilter;
                            andFilter = andFilter.AdditionalFilter;

                        } while (currentFilter.AdditionalFilter != null);

                        predicate = predicate.Or(predicateAnd);

                    }

                    results = this.storage.Users.Values.Where(predicate.Compile());
                }

                if (parameters.PaginationParameters != null)
                {
                    int count = parameters.PaginationParameters.Count.HasValue ? parameters.PaginationParameters.Count.Value : 0;
                    return Task.FromResult(results.Take(count).ToArray());
                }
                else
                    return Task.FromResult(results.ToArray());
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(QueryAsync)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        public override Task<Resource> ReplaceAsync(Resource resource, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ReplaceAsync)}. Parameters: resourceId={resource?.Identifier}, correlationIdentifier={correlationIdentifier}."));

            Exception capturedException = null;
            try
            {
                if (resource.Identifier == null)
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                Core2EnterpriseUser user = resource as Core2EnterpriseUser;

                if (string.IsNullOrWhiteSpace(user.UserName))
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                if
                (
                    this.storage.Users.Values.Any(
                        (Core2EnterpriseUser exisitingUser) =>
                            string.Equals(exisitingUser.UserName, user.UserName, StringComparison.Ordinal) &&
                            !string.Equals(exisitingUser.Identifier, user.Identifier, StringComparison.OrdinalIgnoreCase))
                )
                {
                    throw new HttpResponseException(HttpStatusCode.Conflict);
                }

                Core2EnterpriseUser exisitingUser = this.storage.Users.Values
                    .FirstOrDefault(
                        (Core2EnterpriseUser exisitingUser) =>
                            string.Equals(exisitingUser.Identifier, user.Identifier, StringComparison.OrdinalIgnoreCase)
                    );
                if (exisitingUser == null)
                {
                    throw new HttpResponseException(HttpStatusCode.NotFound);
                }

                // Update metadata
                user.Metadata.Created = exisitingUser.Metadata.Created;
                user.Metadata.LastModified = DateTime.UtcNow;

                this.storage.Users[user.Identifier] = user;
                Resource result = user as Resource;
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ReplaceAsync)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        public override Task<Resource> RetrieveAsync(IResourceRetrievalParameters parameters, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(RetrieveAsync)}. Parameters: resourceIdentifier={parameters?.ResourceIdentifier?.Identifier}, correlationIdentifier={correlationIdentifier}."));

            Exception capturedException = null;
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

                Resource result = null;
                string identifier = parameters.ResourceIdentifier.Identifier;

                if (this.storage.Users.ContainsKey(identifier))
                {
                    if (this.storage.Users.TryGetValue(identifier, out Core2EnterpriseUser user))
                    {
                        result = user as Resource;
                        return Task.FromResult(result);
                    }
                }

                throw new HttpResponseException(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(RetrieveAsync)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        public override Task UpdateAsync(IPatch patch, string correlationIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(UpdateAsync)}. Parameters: patchResourceId={patch?.ResourceIdentifier?.Identifier}, correlationIdentifier={correlationIdentifier}."));

            Exception capturedException = null;
            try
            {
                if (null == patch)
                {
                    throw new ArgumentNullException(nameof(patch));
                }

                if (null == patch.ResourceIdentifier)
                {
                    throw new ArgumentException(string.Format(SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidOperation));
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

                if (this.storage.Users.TryGetValue(patch.ResourceIdentifier.Identifier, out Core2EnterpriseUser user))
                {
                    user.Apply(patchRequest);

                    // Update metadata
                    user.Metadata.LastModified = DateTime.UtcNow;
                }
                else
                {
                    throw new HttpResponseException(HttpStatusCode.NotFound);
                }

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(UpdateAsync)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }
    }
}