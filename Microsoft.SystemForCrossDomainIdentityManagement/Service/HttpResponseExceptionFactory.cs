// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Net;
    using System.Net.Http;
    using System.Web.Http;

    internal abstract class HttpResponseExceptionFactory<T>
    {
        // Static monitor instance so the factory can emit logs even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public abstract HttpResponseMessage ProvideMessage(HttpStatusCode statusCode, T content);

        public HttpResponseException CreateException(HttpStatusCode statusCode, T content)
        {
            // Start timing and log the entry of the method
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(HttpResponseExceptionFactory<T>)}.{nameof(CreateException)} started",
                    $"statusCode: {statusCode}, contentType: {typeof(T).Name}")
                );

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
                // Capture exception details and rethrow after logging
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                if (message != null)
                {
                    message.Dispose();
                    message = null;
                }

                // Stop timing and log the exit of the method
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(HttpResponseExceptionFactory<T>)}.{nameof(CreateException)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}
