//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Net;
    using System.Runtime.Serialization;
    using System.Diagnostics; // For Stopwatch

    [DataContract]
    public sealed class ErrorResponse : Schematized
    {
        private ErrorType errorType;

        [DataMember(Name = ProtocolAttributeNames.ErrorType)]
        private string errorTypeValue;

        private Response response;

        // Static monitor instance so this class can log even when created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public ErrorResponse()
        {
            // Emit entry/exit logs with duration measurement and exception capture
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ErrorResponse)} constructor started", string.Empty));
            try
            {
                this.Initialize();
                this.AddSchema(ProtocolSchemaIdentifiers.Version2Error);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ErrorResponse)} constructor finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        [DataMember(Name = ProtocolAttributeNames.Detail)]
        public string Detail
        {
            get;
            set;
        }

        public ErrorType ErrorType
        {
            get
            {
                return this.errorType;
            }

            set
            {
                this.errorType = value;
                this.errorTypeValue = Enum.GetName(typeof(ErrorType), value);
            }
        }

        public HttpStatusCode Status
        {
            get
            {
                return this.response.Status;
            }

            set
            {
                this.response.Status = value;
            }
        }

        private void Initialize()
        {
            this.response = new Response();
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            this.Initialize();
        }
    }
}