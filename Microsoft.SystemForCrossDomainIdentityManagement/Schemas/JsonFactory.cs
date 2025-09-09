//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public abstract class JsonFactory
    {
        private static readonly Lazy<JsonFactory> LargeObjectFactory =
            new Lazy<JsonFactory>(
                () =>
                    new TrustedJsonFactory());

        private static readonly Lazy<JsonFactory> Singleton =
            new Lazy<JsonFactory>(
                () =>
                    JsonFactory.InitializeFactory());

        public static JsonFactory Instance
        {
            get
            {
                return JsonFactory.Singleton.Value;
            }
        }

        public abstract Dictionary<string, object> Create(string json);

        public virtual Dictionary<string, object> Create(string json, bool acceptLargeObjects)
        {
            Dictionary<string, object> result =
                acceptLargeObjects ?
                    JsonFactory.LargeObjectFactory.Value.Create(json) :
                    this.Create(json);
            return result;
        }

        public abstract string Create(string[] json);

        public virtual string Create(string[] json, bool acceptLargeObjects)
        {
            string result =
                acceptLargeObjects ?
                    JsonFactory.LargeObjectFactory.Value.Create(json) :
                    this.Create(json);
            return result;
        }

        public abstract string Create(Dictionary<string, object> json);

        public virtual string Create(Dictionary<string, object> json, bool acceptLargeObjects)
        {
            string result =
                acceptLargeObjects ?
                    JsonFactory.LargeObjectFactory.Value.Create(json) :
                    this.Create(json);
            return result;
        }

        public abstract string Create(IDictionary<string, object> json);

        public virtual string Create(IDictionary<string, object> json, bool acceptLargeObjects)
        {
            string result =
                acceptLargeObjects ?
                    JsonFactory.LargeObjectFactory.Value.Create(json) :
                    this.Create(json);
            return result;
        }

        public abstract string Create(IReadOnlyDictionary<string, object> json);

        public virtual string Create(IReadOnlyDictionary<string, object> json, bool acceptLargeObjects)
        {
            string result =
                acceptLargeObjects ?
                    JsonFactory.LargeObjectFactory.Value.Create(json) :
                    this.Create(json);
            return result;
        }

        private static JsonFactory InitializeFactory()
        {
            JsonFactory result;
            if (SystemForCrossDomainIdentityManagementConfigurationSection.Instance.AcceptLargeObjects)
            {
                result = new TrustedJsonFactory();
            }
            else
            {
                result = new Implementation();
            }
            return result;
        }

        private class Implementation : JsonFactory
        {
            public override Dictionary<string, object> Create(string json)
            {
                // -------------------------------------------------------------
                // Detailed logging injected at entry/exit of Create(string json)
                // -------------------------------------------------------------
                Stopwatch stopwatch = Stopwatch.StartNew();
                Exception caughtException = null;
                IMonitor monitor = null;
                string correlationIdentifier = Guid.NewGuid().ToString();

                // Attempt to resolve an IMonitor instance lazily.
                try
                {
                    IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                    monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
                }
                catch
                {
                    monitor = null;
                }

                // Emit entry log if monitor is available
                if (monitor != null)
                {
                    monitor.Inform(
                        InformationNotificationFactory.Instance.FormatNotification(
                            "JsonFactory.Implementation.Create started – json length = {0}",
                            correlationIdentifier,
                            null,
                            string.IsNullOrEmpty(json) ? 0 : json.Length));
                }

                Dictionary<string, object> result = null;

                try
                {
                    result = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);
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
                                "JsonFactory.Implementation.Create finished – duration {0} ms, exception: {1}",
                                correlationIdentifier,
                                null,
                                stopwatch.Elapsed.TotalMilliseconds,
                                caughtException != null ? caughtException.Message : "none"));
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
}
