//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Linq;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public static class ObjectExtentions
    {
        public static bool IsResourceType(this object json, string scheme)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of IsResourceType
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
                        "ObjectExtentions.IsResourceType started – scheme = {0}",
                        correlationIdentifier,
                        null,
                        string.IsNullOrWhiteSpace(scheme) ? "<empty>" : scheme));
            }

            bool result = false;
            try
            {
                if (null == json)
                {
                    throw new ArgumentNullException(nameof(json));
                }
                if (string.IsNullOrWhiteSpace(scheme))
                {
                    throw new ArgumentNullException(nameof(scheme));
                }

                dynamic operationDataJson = JsonConvert.DeserializeObject(json.ToString());

                switch (operationDataJson.schemas)
                {
                    case JArray schemas:
                        string[] schemasList = schemas.ToObject<string[]>();
                        result =
                            schemasList
                            .Any(
                                (string item) =>
                                    string.Equals(item, scheme, StringComparison.OrdinalIgnoreCase));
                        break;
                    default:
                        break;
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
                            "ObjectExtentions.IsResourceType finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}
