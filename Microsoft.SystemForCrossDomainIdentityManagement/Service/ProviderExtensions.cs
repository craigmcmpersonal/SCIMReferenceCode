//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public static class ProviderExtension
    {
        public static IReadOnlyCollection<IExtension> ReadExtensions(this IProvider provider)
        {
            // -------------------------------------------------------------
            // Detailed logging injected at entry/exit of ReadExtensions
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Resolve monitor lazily so that absence of an HttpContext or
            // registration problems never break business logic.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            // Emit entry log if possible
            if (monitor != null)
            {
                string providerTypeName = provider == null ? "null" : provider.GetType().Name;
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "ProviderExtension.ReadExtensions started – provider type = {0}",
                        correlationIdentifier,
                        null,
                        providerTypeName));
            }

            IReadOnlyCollection<IExtension> result = null;
            try
            {
                if (null == provider)
                {
                    throw new ArgumentNullException(nameof(provider));
                }

                try
                {
                    result = provider.Extensions;
                }
                catch (NotImplementedException)
                {
                    result = null;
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
                            "ProviderExtension.ReadExtensions finished – duration {0} ms, exception: {1}",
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
