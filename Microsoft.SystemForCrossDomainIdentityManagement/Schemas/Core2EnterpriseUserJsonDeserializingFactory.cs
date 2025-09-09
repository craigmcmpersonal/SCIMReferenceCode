//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics; // Added for precise timing
    using System.Linq;
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor

    public sealed class Core2EnterpriseUserJsonDeserializingFactory :
        JsonDeserializingFactory<Core2EnterpriseUser>
    {
        private static readonly Lazy<JsonDeserializingFactory<Manager>> ManagerFactory =
            new Lazy<JsonDeserializingFactory<Manager>>(
                () =>
                    new ManagerDeserializingFactory());

        public override Core2EnterpriseUser Create(IReadOnlyDictionary<string, object> json)
        {
            // -------------------------------------------------------------
            // Detailed logging injected at entry/exit of Create method
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            Core2EnterpriseUser result = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Resolve IMonitor lazily so that absence of an HttpContext does
            // not impact normal execution.
            IMonitor monitor = null;
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "Core2EnterpriseUserJsonDeserializingFactory.Create started – jsonCount = {0}",
                        correlationIdentifier,
                        null,
                        json == null ? "null" : json.Count.ToString()));
            }

            try
            {
                if (null == json)
                {
                    throw new ArgumentNullException(nameof(json));
                }

                Manager manager;
                IReadOnlyDictionary<string, object> normalizedJson = this.Normalize(json);
                IReadOnlyDictionary<string, object> safeJson;
                if (normalizedJson.TryGetValue(AttributeNames.Manager, out object managerData)
                    && managerData != null)
                {
                    safeJson =
                        normalizedJson
                        .Where(
                            (KeyValuePair<string, object> item) =>
                                !string.Equals(AttributeNames.Manager, item.Key, StringComparison.OrdinalIgnoreCase))
                        .ToDictionary(
                            (KeyValuePair<string, object> item) =>
                                item.Key,
                            (KeyValuePair<string, object> item) =>
                                item.Value);
                    switch (managerData)
                    {
                        case string value:
                            manager =
                                new Manager()
                                {
                                    Value = value
                                };
                            break;
                        case Dictionary<string, object> managerJson:
                            manager = Core2EnterpriseUserJsonDeserializingFactory.ManagerFactory.Value.Create(managerJson);
                            break;
                        default:
                            throw new NotSupportedException(managerData.GetType().FullName);
                    }
                }
                else
                {
                    safeJson =
                        normalizedJson
                        .ToDictionary(
                            (KeyValuePair<string, object> item) =>
                                item.Key,
                            (KeyValuePair<string, object> item) =>
                                item.Value);
                    manager = null;
                }

                result = base.Create(safeJson);

                foreach (KeyValuePair<string, object> entry in json)
                {
                    if
                    (
                            entry.Key.StartsWith(SchemaIdentifiers.PrefixExtension, StringComparison.OrdinalIgnoreCase)
                        && !entry.Key.StartsWith(SchemaIdentifiers.Core2EnterpriseUser, StringComparison.OrdinalIgnoreCase)
                        && entry.Value is Dictionary<string, object> nestedObject
                    )
                    {
                        result.AddCustomAttribute(entry.Key, nestedObject);
                    }
                }

                return result;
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
                            "Core2EnterpriseUserJsonDeserializingFactory.Create finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        private class ManagerDeserializingFactory : JsonDeserializingFactory<Manager>
        {
        }
    }
}