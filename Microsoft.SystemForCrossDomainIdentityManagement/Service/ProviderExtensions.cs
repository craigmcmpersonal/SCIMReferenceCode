//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    public static class ProviderExtension
    {
        // Static monitor instance so this extension method can log even when called from
        // code paths that are outside the DI pipeline.
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public static IReadOnlyCollection<IExtension> ReadExtensions(this IProvider provider)
        {
            // Start timing as early as possible
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Emit entry log with basic parameter information
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ProviderExtension)}.{nameof(ReadExtensions)} started",
                    $"providerType: {provider?.GetType().Name ?? "null"}"));

            try
            {
                if (null == provider)
                {
                    throw new ArgumentNullException(nameof(provider));
                }

                IReadOnlyCollection<IExtension> result;
                try
                {
                    result = provider.Extensions;
                }
                catch (NotImplementedException)
                {
                    result = null;
                }

                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                // Log the exception details
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                // Emit exit log irrespective of success or failure
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(ProviderExtension)}.{nameof(ReadExtensions)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }

}
