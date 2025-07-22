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
    using System.Diagnostics; // Added for high-resolution timing

    public abstract class JsonDeserializingFactory<TDataContract> : IJsonNormalizationBehavior
    {
        // Static monitor instance so this non-DI class can still emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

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
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonDeserializingFactory<TDataContract>)}.{nameof(Create)}({typeof(IReadOnlyDictionary<string, object>).Name}) started",
                    $"parameter dictionary count: {json?.Count ?? 0}"));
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
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(JsonDeserializingFactory<TDataContract>)}.{nameof(Create)}({typeof(IReadOnlyDictionary<string, object>).Name}) finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual TDataContract Create(string json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonDeserializingFactory<TDataContract>)}.{nameof(Create)}({typeof(string).Name}) started",
                    $"parameter json length: {json?.Length ?? 0}"));
            try
            {
                if (string.IsNullOrWhiteSpace(json))
                {
                    throw new ArgumentNullException(nameof(json));
                }

                IReadOnlyDictionary<string, object> keyedValues = JsonFactory.Instance.Create(json, this.AcceptLargeObjects);
                TDataContract result = this.Create(keyedValues);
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
                        $"{nameof(JsonDeserializingFactory<TDataContract>)}.{nameof(Create)}({typeof(string).Name}) finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public IReadOnlyDictionary<string, object> Normalize(IReadOnlyDictionary<string, object> json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonDeserializingFactory<TDataContract>)}.{nameof(Normalize)} started",
                    $"parameter dictionary count: {json?.Count ?? 0}"));
            try
            {
                if (null == json)
                {
                    throw new ArgumentNullException(nameof(json));
                }

                IReadOnlyDictionary<string, object> result = this.JsonNormalizer.Normalize(json);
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
                        $"{nameof(JsonDeserializingFactory<TDataContract>)}.{nameof(Normalize)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual TDataContract Read(string json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonDeserializingFactory<TDataContract>)}.{nameof(Read)} started",
                    $"parameter json length: {json?.Length ?? 0}"));
            try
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
                        $"{nameof(JsonDeserializingFactory<TDataContract>)}.{nameof(Read)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}