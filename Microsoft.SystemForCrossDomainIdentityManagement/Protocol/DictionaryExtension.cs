//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Diagnostics; // For high-precision timing

    internal static class DictionaryExtension
    {
        // Static monitor instance so that this static extension class can emit logs even when
        // dependency injection is not available at the call-site.
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public static void Trim(this IDictionary<string, object> dictionary)
        {
            // ---------------------------------------------------------------------
            // Emit entry log including method parameters (dictionary count) and purpose
            // ---------------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"Entering {nameof(DictionaryExtension)}.{nameof(Trim)}. About to remove null/empty entries from dictionary. Current count: {dictionary?.Count ?? 0}."));

            try
            {
                IReadOnlyCollection<string> keys = dictionary.Keys.ToArray();
                foreach (string key in keys)
                {
                    object value = dictionary[key];
                    if (null == value)
                    {
                        dictionary.Remove(key);
                    }

                    IDictionary<string, object> dictionaryValue = value as IDictionary<string, object>;
                    if (dictionaryValue != null)
                    {
                        dictionaryValue.Trim();
                        if (dictionaryValue.Count <= 0)
                        {
                            dictionary.Remove(key);
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                caughtException = ex;
                // Report the exception so that it is visible in monitoring.
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw; // Preserve stack trace for upstream handlers.
            }
            finally
            {
                // -----------------------------------------------------------------
                // Emit exit log with duration and exception information (if any)
                // -----------------------------------------------------------------
                stopwatch.Stop();
                string exitMessage = $"Exiting {nameof(DictionaryExtension)}.{nameof(Trim)}. Duration: {stopwatch.Elapsed}. Exception occurred: {(caughtException == null ? "none" : caughtException.GetType().Name + ": " + caughtException.Message)}.";
                StaticMonitor.Inform(new InformationNotification(exitMessage));
            }
        }
    }
}