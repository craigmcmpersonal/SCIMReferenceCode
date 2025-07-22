// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

    public abstract class DeserializingFactory<TResource> :
            JsonDeserializingFactory<TResource>,
            IResourceJsonDeserializingFactory<TResource> where TResource : Resource, new()
    {
        // Static monitor instance so this class can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public new TResource Create(IReadOnlyDictionary<string, object> json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Compose a concise representation of the keys contained in the JSON dictionary for logging.
            string jsonKeys = json == null ? "null" : string.Join(", ", json.Keys.Take(10));
            if (json != null && json.Count > 10)
            {
                jsonKeys += ", ..."; // indicate there are more keys we are not listing
            }

            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(DeserializingFactory<TResource>)}.{nameof(Create)} started",
                    $"jsonKeys: {jsonKeys}"));

            try
            {
                TResource result = base.Create(json);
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
                    new InformationNotification(
                        $"{nameof(DeserializingFactory<TResource>)}.{nameof(Create)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}
