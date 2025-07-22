//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

    /// <summary>
    /// Adds detailed entry/exit logging to the factory so that construction
    /// and invocation of <see cref="Create"/> can be traced, together with
    /// duration and exception information.
    /// </summary>
    public sealed class QueryResponseJsonDeserializingFactory<T> :
        ProtocolJsonDeserializingFactory<QueryResponse<T>>
        where T : Resource
    {
        // Using a static ConsoleMonitor in the same style as ProtocolJsonNormalizer does.
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public QueryResponseJsonDeserializingFactory(JsonDeserializingFactory<Schematized> jsonDeserializingFactory)
        {
            // Entry log
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(QueryResponseJsonDeserializingFactory<T>)} constructor. Parameter {nameof(jsonDeserializingFactory)} null? {jsonDeserializingFactory == null}",
                    null,
                    null));
            try
            {
                this.JsonDeserializingFactory =
                    jsonDeserializingFactory ?? throw new ArgumentNullException(nameof(jsonDeserializingFactory));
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
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(QueryResponseJsonDeserializingFactory<T>)} constructor. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException?.Message ?? "none")}",
                        null,
                        null));
            }
        }

        private JsonDeserializingFactory<Schematized> JsonDeserializingFactory
        {
            get;
            set;
        }

        public override QueryResponse<T> Create(IReadOnlyDictionary<string, object> json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(QueryResponseJsonDeserializingFactory<T>)}.{nameof(Create)}. Json null? {json == null}; Element count: {(json?.Count ?? 0)}",
                    null,
                    null));
            try
            {
                if (null == json)
                {
                    throw new ArgumentNullException(nameof(json));
                }

                if (!typeof(T).IsAbstract)
                {
                    QueryResponse<T> result = base.Create(json);
                    return result;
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
                    QueryResponse<T> result = base.Create(metadataJson);
                    IReadOnlyCollection<KeyValuePair<string, object>> resourcesJson =
                        normalizedJson
                        .Where(
                            (KeyValuePair<string, object> item) =>
                                string.Equals(ProtocolAttributeNames.Resources, item.Key, StringComparison.OrdinalIgnoreCase))
                        .ToArray();
                    if (resourcesJson.Any())
                    {
                        IEnumerable resourcesArray = (IEnumerable)resourcesJson.Single().Value;
                        List<T> resources = new List<T>(result.TotalResults);
                        foreach (object element in resourcesArray)
                        {
                            IReadOnlyDictionary<string, object> resourceJson = (IReadOnlyDictionary<string, object>)element;
                            T resource = (T)this.JsonDeserializingFactory.Create(resourceJson);
                            resources.Add(resource);
                        }
                        result.Resources = resources;
                    }
                    return result;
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
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(QueryResponseJsonDeserializingFactory<T>)}.{nameof(Create)}. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException?.Message ?? "none")}",
                        null,
                        null));
            }
        }
    }
}