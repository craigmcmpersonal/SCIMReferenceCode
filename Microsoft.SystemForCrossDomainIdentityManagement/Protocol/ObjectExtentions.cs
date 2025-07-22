//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Linq;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System.Diagnostics; // Added for Stopwatch

    public static class ObjectExtentions
    {
        // Added monitoring infrastructure
        private static readonly IMonitor monitor = new ConsoleMonitor();

        public static bool IsResourceType(this object json, string scheme)
        {
            var stopwatch = Stopwatch.StartNew();
            monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(IsResourceType)}. Parameters: scheme={scheme}, jsonLength={json?.ToString()?.Length}."));
            Exception capturedException = null;
            try
            {
                if (null == json)
                {
                    throw new ArgumentNullException(nameof(json));
                }
                if (string.IsNullOrWhiteSpace(scheme))
                {
                    throw new ArgumentNullException(nameof(scheme));
                }

                dynamic operationDataJson = JsonConvert.DeserializeObject(json.ToString());
                bool result = false;

                switch (operationDataJson.schemas)
                {
                    case JArray schemas:
                        string[] schemasList = schemas.ToObject<string[]>();
                        result =
                            schemasList
                            .Any(
                                (string item) =>
                                    string.Equals(item, scheme, StringComparison.OrdinalIgnoreCase));
                        break;
                    default:
                        break;
                }
                return result;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(IsResourceType)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }
    }
}