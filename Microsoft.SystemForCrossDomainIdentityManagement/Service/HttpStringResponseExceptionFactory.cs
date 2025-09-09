// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    internal class HttpStringResponseExceptionFactory : HttpResponseExceptionFactory<string>
    {
        private const string ArgumentNameContent = "content";

        private static readonly Lazy<HttpResponseMessageFactory<string>> ResponseMessageFactory =
            new Lazy<HttpResponseMessageFactory<string>>(
                () =>
                    new HttpStringResponseMessageFactory());

        public override HttpResponseMessage ProvideMessage(HttpStatusCode statusCode, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentNullException(HttpStringResponseExceptionFactory.ArgumentNameContent);
            }

            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of ProvideMessage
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
                        "HttpStringResponseExceptionFactory.ProvideMessage started - statusCode = {0}, contentLength = {1}",
                        correlationIdentifier,
                        null,
                        statusCode,
                        content == null ? "null" : content.Length.ToString()));
            }

            HttpResponseMessage result = null;
            try
            {
                result = HttpStringResponseExceptionFactory.ResponseMessageFactory.Value.CreateMessage(statusCode, content);
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                if (result != null)
                {
                    result.Dispose();
                    result = null;
                }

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
                            "HttpStringResponseExceptionFactory.ProvideMessage finished - duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}
