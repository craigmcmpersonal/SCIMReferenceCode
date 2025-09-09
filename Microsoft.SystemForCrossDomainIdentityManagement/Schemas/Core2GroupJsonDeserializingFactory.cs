//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor

    public sealed class Core2GroupJsonDeserializingFactory : JsonDeserializingFactory<Core2Group>
    {
        public override Core2Group Create(IReadOnlyDictionary<string, object> json)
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
                        "Core2GroupJsonDeserializingFactory.Create started – json items count = {0}",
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

                Core2Group result = base.Create(json);

                foreach (KeyValuePair<string, object> entry in json)
                {
                    if
                    (
                            entry.Key.StartsWith(SchemaIdentifiers.PrefixExtension, StringComparison.OrdinalIgnoreCase)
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
                            "Core2GroupJsonDeserializingFactory.Create finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}