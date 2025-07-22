//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    public sealed class Core2GroupJsonDeserializingFactory : JsonDeserializingFactory<Core2Group>
    {
        public override Core2Group Create(IReadOnlyDictionary<string, object> json)
        {
            // Logging: begin execution
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Starting execution of {nameof(Core2GroupJsonDeserializingFactory)}.{nameof(this.Create)}. Parameter json is {(json == null ? "null" : $"dictionary with {json.Count} entries")}."));
            Exception __exception = null;

            try
            {
                if (null == json)
                {
                    throw new ArgumentNullException(nameof(json));
                }

                Core2Group result = base.Create(json);

                foreach (KeyValuePair<string, object> entry in json)
                {
                    if
                    (
                            entry.Key.StartsWith(SchemaIdentifiers.PrefixExtension, StringComparison.OrdinalIgnoreCase)
                        && entry.Value is Dictionary<string, object> nestedObject
                    )
                    {
                        result.AddCustomAttribute(entry.Key, nestedObject);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                // capture and report exception
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(Core2GroupJsonDeserializingFactory)}.{nameof(this.Create)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }
    }
}