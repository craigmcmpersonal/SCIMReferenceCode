// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Diagnostics; // For Stopwatch
    using Microsoft.Extensions.DependencyInjection; // For GetRequiredService
    using Microsoft.AspNetCore.Http; // For IHttpContextAccessor

    internal abstract class HttpResponseMessageFactory<T>
    {
        public abstract HttpContent ProvideContent(T content);

        public HttpResponseMessage CreateMessage(HttpStatusCode statusCode, T content)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of CreateMessage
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
                        "HttpResponseMessageFactory.CreateMessage started – statusCode={0}",
                        correlationIdentifier,
                        null,
                        statusCode));
            }

            try
            {
                HttpContent messageContent = null;
                try
                {
                    messageContent = this.ProvideContent(content);
                    HttpResponseMessage result = null;
                    try
                    {
                        result = new HttpResponseMessage(statusCode);
                        result.Content = messageContent;
                        messageContent = null;
                        return result;
                    }
                    catch
                    {
                        if (result != null)
                        {
                            result.Dispose();
                            result = null;
                        };

                        throw;
                    }
                }
                finally
                {
                    if (messageContent != null)
                    {
                        messageContent.Dispose();
                        messageContent = null;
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
                long elapsedNanoseconds = (long)(stopwatch.ElapsedTicks * (1_000_000_000.0 / Stopwatch.Frequency));
                string outcome = caughtException == null ? "succeeded" : "failed";

                if (monitor != null)
                {
                    monitor.Inform(
                        InformationNotificationFactory.Instance.FormatNotification(
                            "HttpResponseMessageFactory.CreateMessage finished – outcome={0}, duration={1}ns",
                            correlationIdentifier,
                            null,
                            outcome,
                            elapsedNanoseconds));
                }
            }
        }
    }
}
