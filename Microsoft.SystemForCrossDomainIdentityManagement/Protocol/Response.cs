//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Globalization;
    using System.Linq;
    using System.Net;

    internal class Response : IResponse
    {
        private readonly object thisLock = new object();

        private HttpResponseClass responseClass;
        private HttpStatusCode statusCode;
        private string statusCodeValue;

        // Static monitor instance so this class can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private enum HttpResponseClass
        {
            Informational = 1,
            Success = 2,
            Redirection = 3,
            ClientError = 4,
            ServerError = 5
        }

        public HttpStatusCode Status
        {
            get
            {
                return this.statusCode;
            }

            set
            {
                this.StatusCodeValue = ((int)value).ToString(CultureInfo.InvariantCulture);
            }
        }

        public string StatusCodeValue
        {
            get
            {
                return this.statusCodeValue;
            }

            set
            {
                lock (this.thisLock)
                {
                    this.statusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), value);
                    this.statusCodeValue = value;
                    char responseClassSignifier = this.statusCodeValue.First();
                    double responseClassNumber = char.GetNumericValue(responseClassSignifier);
                    int responseClassCode = Convert.ToInt32(responseClassNumber);
                    this.responseClass = (HttpResponseClass)Enum.ToObject(typeof(HttpResponseClass), responseClassCode);
                }
            }
        }

        public bool IsError()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(Response)}.{nameof(IsError)} started", $"currentResponseClass: {this.responseClass}"));
            try
            {
                bool result = HttpResponseClass.ClientError == this.responseClass
                                || HttpResponseClass.ServerError == this.responseClass;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(Response)}.{nameof(IsError)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}