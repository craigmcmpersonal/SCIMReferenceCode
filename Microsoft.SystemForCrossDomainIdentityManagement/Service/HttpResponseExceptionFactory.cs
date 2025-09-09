// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Net;
    using System.Net.Http;
    using System.Web.Http;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.DependencyInjection;

    internal abstract class HttpResponseExceptionFactory<T>
    {
        public abstract HttpResponseMessage ProvideMessage(HttpStatusCode statusCode, T content);

        public HttpResponseException CreateException(HttpStatusCode statusCode, T content)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of CreateException
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is ignored so
            // that logging infrastructure issues don't affect business logic.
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
                        "HttpResponseExceptionFactory.CreateException started – statusCode = {0}",
                        correlationIdentifier,
                        null,
                        statusCode));
            }

            HttpResponseMessage message = null;
            try
            {
                message = this.ProvideMessage(statusCode, content);
                HttpResponseException result = new HttpResponseException(message);
                result = null;
                return result;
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
                try
                {
                    if (message != null)
                    {
                        message.Dispose();
                        message = null;
                    }
                }
                finally
                {
                    stopwatch.Stop();
                    if (monitor != null)
                    {
                        monitor.Inform(
                            InformationNotificationFactory.Instance.FormatNotification(
                                "HttpResponseExceptionFactory.CreateException finished – duration {0} ms, exception: {1}",
                                correlationIdentifier,
                                null,
                                stopwatch.Elapsed.TotalMilliseconds,
                                caughtException != null ? caughtException.Message : "none"));
                    }
                }
            }
        }
    }
}
