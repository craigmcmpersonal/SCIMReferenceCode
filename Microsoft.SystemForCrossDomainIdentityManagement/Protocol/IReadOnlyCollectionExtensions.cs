//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public static class IReadOnlyCollectionExtensions
    {
        public static IReadOnlyCollection<string> Encode(this IReadOnlyCollection<string> collection)
        {
            IReadOnlyCollection<string> result =
                collection
                .Select(
                    (string item) =>
                        HttpUtility.UrlEncode(item))
                .ToArray();
            return result;
        }

        public static bool TryGetPath(
            this IReadOnlyCollection<IExtension> extensions,
            string schemaIdentifier,
            out string path)
        {
            // -------------------------------------------------------------
            // Detailed logging injected at entry/exit of TryGetPath
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Lazily resolve an IMonitor instance – failures are swallowed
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
                        "IReadOnlyCollectionExtensions.TryGetPath started – schemaIdentifier = {0}",
                        correlationIdentifier,
                        null,
                        schemaIdentifier));
            }

            bool result = false;
            path = null;

            try
            {
                if (string.IsNullOrWhiteSpace(schemaIdentifier))
                {
                    throw new ArgumentNullException(nameof(schemaIdentifier));
                }

                IExtension
                    extension =
                    extensions
                    .SingleOrDefault(
                        (IExtension item) =>
                            string.Equals(schemaIdentifier, item.SchemaIdentifier, StringComparison.OrdinalIgnoreCase));
                if (null == extension)
                {
                    result = false;
                }
                else
                {
                    path = extension.Path;
                    result = true;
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
                            "IReadOnlyCollectionExtensions.TryGetPath finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }

            return result;
        }
    }
}