//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

    internal static class EnumerableExtension
    {
        // Static monitor instance so this non-DI class can still emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public static int CheckedCount<T>(this IEnumerable<T> enumeration)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Emit entry log with parameter information
            try
            {
                string parameterDetails;
                if (enumeration == null)
                {
                    parameterDetails = "enumeration is null";
                }
                else if (enumeration is ICollection<T> collection)
                {
                    parameterDetails = $"enumeration count (ICollection): {collection.Count}";
                }
                else
                {
                    parameterDetails = "enumeration count unknown (not ICollection)";
                }

                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(EnumerableExtension)}.{nameof(CheckedCount)} started",
                        parameterDetails));
            }
            catch (Exception ex)
            {
                // Should not happen, but make absolutely sure logging itself never throws
                Debug.WriteLine($"Logging failure (entry): {ex}");
            }

            try
            {
                long longCount = enumeration.LongCount();
                int result = Convert.ToInt32(longCount);
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                try
                {
                    StaticMonitor.Report(new ExceptionNotification(ex));
                }
                catch (Exception monitorEx)
                {
                    Debug.WriteLine($"Logging failure (exception): {monitorEx}");
                }
                throw;
            }
            finally
            {
                stopwatch.Stop();
                try
                {
                    StaticMonitor.Inform(
                        new InformationNotification(
                            $"{nameof(EnumerableExtension)}.{nameof(CheckedCount)} finished",
                            $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Logging failure (exit): {ex}");
                }
            }
        }
    }
}
