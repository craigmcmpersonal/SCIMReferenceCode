//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.DependencyInjection;
    using Newtonsoft.Json;

    public class TrustedJsonFactory : JsonFactory
    {
        public override Dictionary<string, object> Create(string json)
        {
            // -------------------------------------------------------------
            // Logging injected – entry/exit, duration, exception details
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            string correlationIdentifier = Guid.NewGuid().ToString();
            IMonitor monitor = null;

            try
            {
                // Attempt to resolve an IMonitor instance lazily via HttpContext
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null; // Swallow – logging not available in this context
            }

            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        string.Concat(
                            "TrustedJsonFactory.Create started – json length = ",
                            string.IsNullOrEmpty(json) ? "0" : json.Length.ToString()),
                        correlationIdentifier,
                        null));
            }

            Dictionary<string, object> result = null;
            try
            {
                result = (Dictionary<string, object>)JsonConvert.DeserializeObject(json);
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
                            string.Concat(
                                "TrustedJsonFactory.Create finished – duration ",
                                stopwatch.Elapsed.TotalMilliseconds.ToString(),
                                " ms, exception: ",
                                caughtException != null ? caughtException.Message : "none"),
                            correlationIdentifier,
                            null));
                }
            }

            return result;
        }

        public override string Create(string[] json)
        {
            string result = JsonConvert.SerializeObject(json);
            return result;
        }

        public override string Create(Dictionary<string, object> json)
        {
            string result = JsonConvert.SerializeObject(json);
            return result;
        }

        public override string Create(IDictionary<string, object> json)
        {
            string result = JsonConvert.SerializeObject(json);
            return result;
        }

        public override string Create(IReadOnlyDictionary<string, object> json)
        {
            string result = JsonConvert.SerializeObject(json);
            return result;
        }
    }
}
