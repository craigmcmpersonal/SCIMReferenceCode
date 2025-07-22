//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Runtime.Serialization;
    using System.Runtime.Serialization.Json;

    internal class JsonSerializer : IJsonSerializable
    {
        private static readonly Lazy<DataContractJsonSerializerSettings> SerializerSettings =
            new Lazy<DataContractJsonSerializerSettings>(
                () =>
                    new DataContractJsonSerializerSettings()
                    {
                        EmitTypeInformation = EmitTypeInformation.Never
                    });

        // Static monitor instance so this non-DI class can still emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private readonly object dataContractValue;

        public JsonSerializer(object dataContract)
        {
            this.dataContractValue = dataContract ??
                throw new ArgumentNullException(nameof(dataContract));
        }

        public string Serialize()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonSerializer)}.{nameof(Serialize)} started",
                    "Serializing data contract to JSON string"));
            try
            {
                IDictionary<string, object> json = this.ToJson();
                string result = JsonFactory.Instance.Create(json, true);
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
                        $"{nameof(JsonSerializer)}.{nameof(Serialize)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public Dictionary<string, object> ToJson()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonSerializer)}.{nameof(ToJson)} started",
                    $"data contract type: {this.dataContractValue?.GetType().FullName}"));
            try
            {
                Type type = this.dataContractValue.GetType();
                DataContractJsonSerializer serializer =
                    new DataContractJsonSerializer(type, JsonSerializer.SerializerSettings.Value);

                string json;
                MemoryStream stream = null;
                try
                {
                    stream = new MemoryStream();
                    serializer.WriteObject(stream, this.dataContractValue);
                    stream.Position = 0;
                    StreamReader streamReader = null;
                    try
                    {
                        streamReader = new StreamReader(stream);
                        stream = null;
                        json = streamReader.ReadToEnd();
                    }
                    finally
                    {
                        if (streamReader != null)
                        {
                            streamReader.Close();
                            streamReader = null;
                        }
                    }
                }
                finally
                {
                    if (stream != null)
                    {
                        stream.Close();
                        stream = null;
                    }
                }

                Dictionary<string, object> result = JsonFactory.Instance.Create(json, true);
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
                        $"{nameof(JsonSerializer)}.{nameof(ToJson)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}