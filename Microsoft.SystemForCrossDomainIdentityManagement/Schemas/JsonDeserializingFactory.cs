//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.Serialization;
    using System.Runtime.Serialization.Json;
    using System.Threading;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public abstract class JsonDeserializingFactory<TDataContract> : IJsonNormalizationBehavior
    {
        private static readonly Lazy<DataContractJsonSerializerSettings> JsonSerializerSettings =
            new Lazy<DataContractJsonSerializerSettings>(
                () =>
                    new DataContractJsonSerializerSettings()
                    {
                        EmitTypeInformation = EmitTypeInformation.Never
                    });

        private static readonly Lazy<DataContractJsonSerializer> JsonSerializer =
            new Lazy<DataContractJsonSerializer>(
                () =>
                    new DataContractJsonSerializer(
                        typeof(TDataContract),
                        JsonDeserializingFactory<TDataContract>.JsonSerializerSettings.Value));

        private IJsonNormalizationBehavior jsonNormalizer;

        public bool AcceptLargeObjects
        {
            get;
            set;
        }

        public virtual IJsonNormalizationBehavior JsonNormalizer
        {
            get
            {
                IJsonNormalizationBehavior result =
                    LazyInitializer.EnsureInitialized<IJsonNormalizationBehavior>(
                        ref this.jsonNormalizer,
                        () =>
                            new JsonNormalizer());
                return result;
            }
        }

        public virtual TDataContract Create(IReadOnlyDictionary<string, object> json)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of Create(IReadOnlyDictionary<...>)
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is ignored so that
            // logging infrastructure issues don't affect business logic.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "JsonDeserializingFactory.Create started – AcceptLargeObjects = {0}",
                        correlationIdentifier,
                        null,
                        this.AcceptLargeObjects));
            }

            try
            {
                if (null == json)
                {
                    throw new ArgumentNullException(nameof(json));
                }

                IReadOnlyDictionary<string, object> normalizedJson = this.Normalize(json);
                string serialized = JsonFactory.Instance.Create(normalizedJson, this.AcceptLargeObjects);

                MemoryStream stream = null;
                try
                {
                    stream = new MemoryStream();
                    Stream streamed = stream;
                    StreamWriter writer = null;
                    try
                    {
                        writer = new StreamWriter(stream);
                        stream = null;
                        writer.Write(serialized);
                        writer.Flush();

                        streamed.Position = 0;
                        TDataContract result =
                            (TDataContract)JsonDeserializingFactory<TDataContract>.JsonSerializer.Value.ReadObject(
                                streamed);
                        return result;
                    }
                    finally
                    {
                        if (writer != null)
                        {
                            writer.Close();
                            writer = null;
                        }
                    }
                }
                finally
                {
                    if (stream != null)
                    {
                        stream.Close();
#pragma warning disable IDE0059 // Value assigned to symbol is never used
                        stream = null;
#pragma warning restore IDE0059 // Value assigned to symbol is never used
                    }
                }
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
                            "JsonDeserializingFactory.Create finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        public virtual TDataContract Create(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new ArgumentNullException(nameof(json));
            }

            IReadOnlyDictionary<string, object> keyedValues = JsonFactory.Instance.Create(json, this.AcceptLargeObjects);
            TDataContract result = this.Create(keyedValues);
            return result;
        }

        public IReadOnlyDictionary<string, object> Normalize(IReadOnlyDictionary<string, object> json)
        {
            if (null == json)
            {
                throw new ArgumentNullException(nameof(json));
            }

            IReadOnlyDictionary<string, object> result = this.JsonNormalizer.Normalize(json);
            return result;
        }

        public virtual TDataContract Read(string json)
        {
            MemoryStream stream = null;
            try
            {
                stream = new MemoryStream();
                Stream streamed = stream;
                StreamWriter writer = null;
                try
                {
                    writer = new StreamWriter(stream);
                    stream = null;
                    writer.Write(json);
                    writer.Flush();

                    streamed.Position = 0;
                    TDataContract result =
                        (TDataContract)JsonDeserializingFactory<TDataContract>.JsonSerializer.Value.ReadObject(
                            streamed);
                    return result;
                }
                finally
                {
                    if (writer != null)
                    {
                        writer.Close();
                        writer = null;
                    }
                }
            }
            finally
            {
                if (stream != null)
                {
                    stream.Close();
#pragma warning disable IDE0059 // Value assigned to symbol is never used
                    stream = null;
#pragma warning restore IDE0059 // Value assigned to symbol is never used
                }
            }
        }
    }
}