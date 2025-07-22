// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Net;
    using System.Net.Http;

    internal class HttpStringResponseExceptionFactory : HttpResponseExceptionFactory<string>
    {
        private const string ArgumentNameContent = "content";

        // Static monitor instance so that this factory can emit logs even when it is not created via DI
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private static readonly Lazy<HttpResponseMessageFactory<string>> ResponseMessageFactory =
            new Lazy<HttpResponseMessageFactory<string>>(
                () =>
                    new HttpStringResponseMessageFactory());

        public override HttpResponseMessage ProvideMessage(HttpStatusCode statusCode, string content)
        {
            // Start timing and log entry
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(HttpStringResponseExceptionFactory)}.{nameof(ProvideMessage)} started",
                    $"statusCode: {statusCode}, contentLength: {(content?.Length ?? 0)}"));

            if (string.IsNullOrWhiteSpace(content))
            {
                var ex = new ArgumentNullException(HttpStringResponseExceptionFactory.ArgumentNameContent);
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw ex;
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

                // Emit exception log
                StaticMonitor.Report(new ExceptionNotification(ex));

                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(HttpStringResponseExceptionFactory)}.{nameof(ProvideMessage)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}
