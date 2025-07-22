//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Web;

    public static class IReadOnlyCollectionExtensions
    {
        // Static monitor instance so this class can log even when it is used outside DI
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public static IReadOnlyCollection<string> Encode(this IReadOnlyCollection<string> collection)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Entry log
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(IReadOnlyCollectionExtensions)}.{nameof(Encode)}. Parameters: collectionCount={(collection == null ? "null" : collection.Count.ToString())}."));

            try
            {
                IReadOnlyCollection<string> result =
                    collection
                    .Select((string item) => HttpUtility.UrlEncode(item))
                    .ToArray();
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(IReadOnlyCollectionExtensions)}.{nameof(Encode)}. Duration: {stopwatch.Elapsed}. Exception: {(caughtException == null ? "none" : caughtException.Message)}"));
            }
        }

        public static bool TryGetPath(
            this IReadOnlyCollection<IExtension> extensions,
            string schemaIdentifier,
            out string path)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Entry log
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(IReadOnlyCollectionExtensions)}.{nameof(TryGetPath)}. Parameters: schemaIdentifier={schemaIdentifier ?? "null"}."));

            try
            {
                if (string.IsNullOrWhiteSpace(schemaIdentifier))
                {
                    throw new ArgumentNullException(nameof(schemaIdentifier));
                }

                path = null;
                IExtension extension =
                    extensions
                    .SingleOrDefault(
                        (IExtension item) =>
                            string.Equals(schemaIdentifier, item.SchemaIdentifier, StringComparison.OrdinalIgnoreCase));
                if (null == extension)
                {
                    return false;
                }

                path = extension.Path;
                return true;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(IReadOnlyCollectionExtensions)}.{nameof(TryGetPath)}. Duration: {stopwatch.Elapsed}. Exception: {(caughtException == null ? "none" : caughtException.Message)}"));
            }
        }
    }
}