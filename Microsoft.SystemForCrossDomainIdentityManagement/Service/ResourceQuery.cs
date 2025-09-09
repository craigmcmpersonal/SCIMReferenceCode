// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Diagnostics; // Added for precise timing
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Web;
    using System.Web.Http;
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor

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

        public ResourceQuery()
        {
            this.Filters = Array.Empty<Filter>();
            this.Attributes = Array.Empty<string>();
            this.ExcludedAttributes = Array.Empty<string>();
        }

        public ResourceQuery(
            IReadOnlyCollection<IFilter> filters,
            IReadOnlyCollection<string> attributes,
            IReadOnlyCollection<string> excludedAttributes)
        {
            this.Filters = filters ?? throw new ArgumentNullException(nameof(filters));
            this.Attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
            this.ExcludedAttributes = excludedAttributes ?? throw new ArgumentNullException(nameof(excludedAttributes));
        }

        public ResourceQuery(Uri resource)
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
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of ApplyPaginationParameter
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Resolve monitor lazily to avoid hard dependencies
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null; // Swallow resolution issues – we don't want logging failures to affect logic
            }

            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "ResourceQuery.ApplyPaginationParameter started – value = {0}",
                        correlationIdentifier,
                        null,
                        string.IsNullOrWhiteSpace(value) ? "<empty>" : value));
            }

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
                if (monitor != null)
                {
                    monitor.Report(
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            ex,
                            correlationIdentifier,
                            null));
                }
                throw;
            }
            finally
            {
                stopwatch.Stop();
                if (monitor != null)
                {
                    monitor.Inform(
                        InformationNotificationFactory.Instance.FormatNotification(
                            "ResourceQuery.ApplyPaginationParameter finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        private static IReadOnlyCollection<string> ParseAttributes(string attributeExpression)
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

        private static IReadOnlyCollection<IFilter> ParseFilters(string filterExpression)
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
    }
}
