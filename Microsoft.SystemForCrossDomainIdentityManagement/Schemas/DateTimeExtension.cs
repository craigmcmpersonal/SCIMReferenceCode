//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Globalization;
    using System.Diagnostics;

    internal static class DateTimeExtension
    {
        private const string FormatStringRoundtrip = "O";

        // Static monitor instance so this extension method can log even when called
        // from code paths that are outside the DI pipeline.
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        /// <summary>
        /// Converts the supplied <see cref="DateTime"/> value to its round-trip
        /// string representation (a full ISO-8601 timestamp) and returns the
        /// resulting string.
        /// </summary>
        /// <remarks>
        /// This method now emits detailed entry and exit logs, including the
        /// execution duration and any exception that might occur.
        /// </remarks>
        /// <param name="dateTime">The <see cref="DateTime"/> value to convert.</param>
        /// <returns>The round-trip formatted string.</returns>
        public static string ToRoundtripString(this DateTime dateTime)
        {
            // Start timing as early as possible
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Emit entry log with parameter information
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(DateTimeExtension)}.{nameof(ToRoundtripString)} started",
                    $"dateTime: {dateTime.ToString(FormatStringRoundtrip, CultureInfo.InvariantCulture)}"));

            try
            {
                string result = dateTime.ToString(DateTimeExtension.FormatStringRoundtrip, CultureInfo.InvariantCulture);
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
                        $"{nameof(DateTimeExtension)}.{nameof(ToRoundtripString)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}
