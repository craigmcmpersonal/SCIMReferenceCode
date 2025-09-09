// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Net.Http;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor

    internal class HttpStringResponseMessageFactory : HttpResponseMessageFactory<string>
    {
        private const string ArgumentNameContent = "content";

        public override HttpContent ProvideContent(string content)
        {
            // ---------------------------------------------------------------
            // Detailed logging injected at entry/exit of ProvideContent
            // ---------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is
            // ignored so that logging infrastructure issues don't affect the
            // business logic of this method.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            // Emit entry log if a monitor instance is available
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "HttpStringResponseMessageFactory.ProvideContent started – content length = {0}",
                        correlationIdentifier,
                        null,
                        content == null ? "null" : content.Length.ToString()));
            }

            HttpContent result = null;
            try
            {
                if (string.IsNullOrWhiteSpace(content))
                {
                    throw new ArgumentNullException(HttpStringResponseMessageFactory.ArgumentNameContent);
                }

                result = new StringContent(content);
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
                            "HttpStringResponseMessageFactory.ProvideContent finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException == null ? "none" : caughtException.Message));
                }
            }
        }
    }
}
