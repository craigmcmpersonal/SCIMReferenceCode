//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public sealed class JsonNormalizer : JsonNormalizerTemplate
    {
        private IReadOnlyCollection<string> attributeNames;

        public override IReadOnlyCollection<string> AttributeNames
        {
            get
            {
                IReadOnlyCollection<string> result =
                    LazyInitializer.EnsureInitialized<IReadOnlyCollection<string>>(
                        ref this.attributeNames,
                        JsonNormalizer.CollectAttributeNames);
                return result;
            }
        }

        private static IReadOnlyCollection<string> CollectAttributeNames()
        {
            // -------------------------------------------------------------
            // Detailed logging injected at entry/exit of CollectAttributeNames
            // -------------------------------------------------------------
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
                        "JsonNormalizer.CollectAttributeNames started",
                        correlationIdentifier,
                        null));
            }

            try
            {
                Type attributeNamesType = typeof(AttributeNames);
                IReadOnlyCollection<FieldInfo> members = attributeNamesType.GetFields(BindingFlags.Public | BindingFlags.Static);
                IReadOnlyCollection<string> result =
                    members
                    .Select(
                        (FieldInfo item) =>
                            item.GetValue(null))
                    .Cast<string>()
                    .ToArray();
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
                            "JsonNormalizer.CollectAttributeNames finished – duration {0} ms – exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}