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
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    internal class JsonSerializer : IJsonSerializable
    {
        private static readonly Lazy<DataContractJsonSerializerSettings> SerializerSettings =
            new Lazy<DataContractJsonSerializerSettings>(
                () =>
                    new DataContractJsonSerializerSettings()
                    {
                        EmitTypeInformation = EmitTypeInformation.Never
                    });

        private readonly object dataContractValue;

        public JsonSerializer(object dataContract)
        {
            this.dataContractValue = dataContract ??
                throw new ArgumentNullException(nameof(dataContract));
        }

        public string Serialize()
        {
            IDictionary<string, object> json = this.ToJson();
            string result = JsonFactory.Instance.Create(json, true);
            return result;
        }

        public Dictionary<string, object> ToJson()
        {
            // -------------------------------------------------------------
            // Detailed logging injected at entry/exit of ToJson
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily so that logging
            // infrastructure issues never impact business logic.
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
                        "JsonSerializer.ToJson started – data contract type: {0}",
                        correlationIdentifier,
                        null,
                        this.dataContractValue?.GetType()?.FullName));
            }

            Dictionary<string, object> result = null;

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

                result = JsonFactory.Instance.Create(json, true);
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
                long elapsedNanoseconds = (long)(stopwatch.ElapsedTicks * (1_000_000_000.0 / Stopwatch.Frequency));

                if (monitor != null)
                {
                    monitor.Inform(
                        InformationNotificationFactory.Instance.FormatNotification(
                            "JsonSerializer.ToJson finished – duration={0}ns, exception={1}",
                            correlationIdentifier,
                            null,
                            elapsedNanoseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }

            return result;
        }
    }
}