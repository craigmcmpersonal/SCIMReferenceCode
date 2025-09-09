//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Diagnostics; // Added for precise timing of method execution
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor instance
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    internal class Response : IResponse
    {
        private readonly object thisLock = new object();

        private HttpResponseClass responseClass;
        private HttpStatusCode statusCode;
        private string statusCodeValue;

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
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of IsError
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily so that any issue in
            // the logging pipeline does not interfere with functional behavior.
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
                        "Response.IsError started – evaluating error status for responseClass = {0}",
                        correlationIdentifier,
                        null,
                        this.responseClass));
            }

            bool result = false;
            try
            {
                result = HttpResponseClass.ClientError == this.responseClass
                            || HttpResponseClass.ServerError == this.responseClass;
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
                            "Response.IsError finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }

            return result;
        }
    }
}