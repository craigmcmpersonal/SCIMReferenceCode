// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Diagnostics;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Web;
    using System.Web.Http;

    public sealed class ResourceQuery : IResourceQuery
    {
        private const char SeperatorAttributes = ',';

        private static readonly Lazy<char[]> SeperatorsAttributes =
            new Lazy<char[]>(
                () =>
                    new char[]
                        {
                            ResourceQuery.SeperatorAttributes
                        });

        // Static monitor instance so this class can emit logs even when DI is not available
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public ResourceQuery()
        {
            // Start timing as early as possible
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ResourceQuery)}.ctor started",
                    $"constructor: default"));
            try
            {
                this.Filters = Array.Empty<Filter>();
                this.Attributes = Array.Empty<string>();
                this.ExcludedAttributes = Array.Empty<string>();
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
                        $"{nameof(ResourceQuery)}.ctor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public ResourceQuery(
            IReadOnlyCollection<IFilter> filters,
            IReadOnlyCollection<string> attributes,
            IReadOnlyCollection<string> excludedAttributes)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ResourceQuery)}.ctor started",
                    $"filtersCount: {filters?.Count ?? 0}, attributesCount: {attributes?.Count ?? 0}, excludedAttributesCount: {excludedAttributes?.Count ?? 0}"));
            try
            {
                this.Filters = filters ?? throw new ArgumentNullException(nameof(filters));
                this.Attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
                this.ExcludedAttributes = excludedAttributes ?? throw new ArgumentNullException(nameof(excludedAttributes));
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
                        $"{nameof(ResourceQuery)}.ctor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public ResourceQuery(Uri resource)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ResourceQuery)}.ctor started",
                    $"resource: {resource}"));
            try
            {
                if (null == resource)
                {
                    throw new ArgumentNullException(nameof(resource));
                }

                string query = resource.Query;
                if (!string.IsNullOrWhiteSpace(query))
                {
                    NameValueCollection keyedValues = HttpUtility.ParseQueryString(query);
                    IEnumerable<string> keys = keyedValues.AllKeys;
                    foreach (string key in keys)
                    {
                        if (string.Equals(key, QueryKeys.Attributes, StringComparison.OrdinalIgnoreCase))
                        {
                            string attributeExpression = keyedValues[key];
                            if (!string.IsNullOrWhiteSpace(attributeExpression))
                            {
                                this.Attributes = ResourceQuery.ParseAttributes(attributeExpression);
                            }
                        }

                        if (string.Equals(key, QueryKeys.Count, StringComparison.OrdinalIgnoreCase))
                        {
                            Action<IPaginationParameters, int> action =
                                new Action<IPaginationParameters, int>(
                                    (IPaginationParameters pagination, int paginationValue) =>
                                        pagination.Count = paginationValue);
                            this.ApplyPaginationParameter(keyedValues[key], action);
                        }

                        if (string.Equals(key, QueryKeys.ExcludedAttributes, StringComparison.OrdinalIgnoreCase))
                        {
                            string attributeExpression = keyedValues[key];
                            if (!string.IsNullOrWhiteSpace(attributeExpression))
                            {
                                this.ExcludedAttributes = ResourceQuery.ParseAttributes(attributeExpression);
                            }
                        }

                        if (string.Equals(key, QueryKeys.Filter, StringComparison.OrdinalIgnoreCase))
                        {
                            string filterExpression = keyedValues[key];
                            if (!string.IsNullOrWhiteSpace(filterExpression))
                            {
                                this.Filters = ResourceQuery.ParseFilters(filterExpression);
                            }
                        }

                        if (string.Equals(key, QueryKeys.StartIndex, StringComparison.OrdinalIgnoreCase))
                        {
                            Action<IPaginationParameters, int> action =
                                new Action<IPaginationParameters, int>(
                                    (IPaginationParameters pagination, int paginationValue) =>
                                        pagination.StartIndex = paginationValue);
                            this.ApplyPaginationParameter(keyedValues[key], action);
                        }
                    }
                }

                if (null == this.Filters)
                {
                    this.Filters = Array.Empty<Filter>();
                }

                if (null == this.Attributes)
                {
                    this.Attributes = Array.Empty<string>();
                }

                if (null == this.ExcludedAttributes)
                {
                    this.ExcludedAttributes = Array.Empty<string>();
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
                        $"{nameof(ResourceQuery)}.ctor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public IReadOnlyCollection<string> Attributes
        {
            get;
            private set;
        }

        public IReadOnlyCollection<string> ExcludedAttributes
        {
            get;
            private set;
        }

        public IReadOnlyCollection<IFilter> Filters
        {
            get;
            private set;
        }

        public IPaginationParameters PaginationParameters
        {
            get;
            set;
        }

        private void ApplyPaginationParameter(
            string value,
            Action<IPaginationParameters, int> action)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ResourceQuery)}.{nameof(ApplyPaginationParameter)} started",
                    $"value: {value}, action: {action?.Method?.Name}"));
            try
            {
                if (null == action)
                {
                    throw new ArgumentNullException(nameof(action));
                }

                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }

                int parsedValue = int.Parse(value, CultureInfo.InvariantCulture);
                if (null == this.PaginationParameters)
                {
                    this.PaginationParameters = new PaginationParameters();
                }
                action(this.PaginationParameters, parsedValue);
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
                        $"{nameof(ResourceQuery)}.{nameof(ApplyPaginationParameter)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private static IReadOnlyCollection<string> ParseAttributes(string attributeExpression)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ResourceQuery)}.{nameof(ParseAttributes)} started",
                    $"attributeExpression length: {attributeExpression?.Length ?? 0}"));
            try
            {
                if (string.IsNullOrWhiteSpace(attributeExpression))
                {
                    throw new ArgumentNullException(nameof(attributeExpression));
                }

                IReadOnlyCollection<string> results =
                    attributeExpression
                    .Split(ResourceQuery.SeperatorsAttributes.Value)
                    .Select(
                        (string item) =>
                            item.Trim())
                    .ToArray();
                return results;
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
                        $"{nameof(ResourceQuery)}.{nameof(ParseAttributes)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private static IReadOnlyCollection<IFilter> ParseFilters(string filterExpression)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ResourceQuery)}.{nameof(ParseFilters)} started",
                    $"filterExpression length: {filterExpression?.Length ?? 0}"));
            try
            {
                if (string.IsNullOrWhiteSpace(filterExpression))
                {
                    throw new ArgumentNullException(nameof(filterExpression));
                }

                if (!Filter.TryParse(filterExpression, out IReadOnlyCollection<IFilter> results))
                {
                    throw new HttpResponseException(HttpStatusCode.NotAcceptable);
                }

                return results;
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
                        $"{nameof(ResourceQuery)}.{nameof(ParseFilters)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}
