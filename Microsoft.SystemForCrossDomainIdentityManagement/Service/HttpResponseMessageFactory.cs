// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Net;
    using System.Net.Http;

    internal abstract class HttpResponseMessageFactory<T>
    {
        // Static monitor instance so the factory can emit logs even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public abstract HttpContent ProvideContent(T content);

        public HttpResponseMessage CreateMessage(HttpStatusCode statusCode, T content)
        {
            // Start timing and log the entry of the method
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(HttpResponseMessageFactory<T>)}.{nameof(CreateMessage)} started",
                    $"statusCode: {statusCode}, contentType: {typeof(T).Name}")
                );

            HttpContent messageContent = null;
            try
            {
                messageContent = this.ProvideContent(content);
                HttpResponseMessage result = null;
                try
                {
                    result = new HttpResponseMessage(statusCode)
                    {
                        Content = messageContent
                    };
                    messageContent = null;
                    return result;
                }
                catch (Exception ex)
                {
                    // Capture exception details and rethrow after logging
                    caughtException = ex;
                    StaticMonitor.Report(new ExceptionNotification(ex));
                    if (result != null)
                    {
                        result.Dispose();
                        result = null;
                    }

                    throw;
                }
            }
            catch (Exception ex)
            {
                // Capture any exception that might have originated from ProvideContent
                if (caughtException == null)
                {
                    caughtException = ex;
                    StaticMonitor.Report(new ExceptionNotification(ex));
                }
                throw;
            }
            finally
            {
                // Ensure resources are disposed
                if (messageContent != null)
                {
                    messageContent.Dispose();
                    messageContent = null;
                }

                // Stop timing and log the exit of the method
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(HttpResponseMessageFactory<T>)}.{nameof(CreateMessage)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}
