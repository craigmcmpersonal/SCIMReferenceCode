//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public sealed class QueryResponseJsonDeserializingFactory<T> :
        ProtocolJsonDeserializingFactory<QueryResponse<T>>
        where T : Resource
    {
        public QueryResponseJsonDeserializingFactory(JsonDeserializingFactory<Schematized> jsonDeserializingFactory)
        {
            this.JsonDeserializingFactory =
                jsonDeserializingFactory ?? throw new ArgumentNullException(nameof(jsonDeserializingFactory));
        }

        private JsonDeserializingFactory<Schematized> JsonDeserializingFactory
        {
            get;
            set;
        }

        public override QueryResponse<T> Create(IReadOnlyDictionary<string, object> json)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of Create
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is ignored so
            // that logging infrastructure issues don't affect business logic.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            // Emit entry log if monitor is available
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "QueryResponseJsonDeserializingFactory.Create started – json null = {0}",
                        correlationIdentifier,
                        null,
                        json == null ? "true" : "false"));
            }

            try
            {
                if (null == json)
                {
                    throw new ArgumentNullException(nameof(json));
                }

                if (!typeof(T).IsAbstract)
                {
                    QueryResponse<T> resultInner = base.Create(json);
                    return resultInner;
                }
                else
                {
                    IReadOnlyDictionary<string, object> normalizedJson = this.Normalize(json);
                    IReadOnlyDictionary<string, object> metadataJson =
                        normalizedJson
                        .Where(
                            (KeyValuePair<string, object> item) =>
                                !string.Equals(ProtocolAttributeNames.Resources, item.Key, StringComparison.OrdinalIgnoreCase))
                        .ToDictionary(
                            (KeyValuePair<string, object> item) =>
                                item.Key,
                            (KeyValuePair<string, object> item) =>
                                item.Value);
                    QueryResponse<T> resultInner = base.Create(metadataJson);
                    IReadOnlyCollection<KeyValuePair<string, object>> resourcesJson =
                        normalizedJson
                        .Where(
                            (KeyValuePair<string, object> item) =>
                                string.Equals(ProtocolAttributeNames.Resources, item.Key, StringComparison.OrdinalIgnoreCase))
                        .ToArray();
                    if (resourcesJson.Any())
                    {
                        IEnumerable resourcesArray = (IEnumerable)resourcesJson.Single().Value;
                        List<T> resources = new List<T>(resultInner.TotalResults);
                        foreach (object element in resourcesArray)
                        {
                            IReadOnlyDictionary<string, object> resourceJson = (IReadOnlyDictionary<string, object>)element;
                            T resource = (T)this.JsonDeserializingFactory.Create(resourceJson);
                            resources.Add(resource);
                        }
                        resultInner.Resources = resources;
                    }
                    return resultInner;
                }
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
                            "QueryResponseJsonDeserializingFactory.Create finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}