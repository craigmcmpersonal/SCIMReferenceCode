// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Net.Http;

    internal class HttpStringResponseMessageFactory : HttpResponseMessageFactory<string>
    {
        private const string ArgumentNameContent = "content";

        // Static monitor instance so this non-DI class can still emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public override HttpContent ProvideContent(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentNullException(HttpStringResponseMessageFactory.ArgumentNameContent);
            }

            // Start timing the operation and emit entry log
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Emit entry log with parameter details
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(HttpStringResponseMessageFactory)}.{nameof(ProvideContent)}. Content length: {content?.Length ?? 0}"));

            HttpContent result = null;
            try
            {
                result = new StringContent(content);
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;

                // Dispose of partially created result to avoid leaks
                if (result != null)
                {
                    result.Dispose();
                    result = null;
                }

                // Emit exception log
                StaticMonitor.Report(
                    ExceptionNotificationFactory.Instance.CreateNotification(ex));

                throw;
            }
            finally
            {
                stopwatch.Stop();

                string exitMessage = caughtException == null
                    ? $"Exiting {nameof(HttpStringResponseMessageFactory)}.{nameof(ProvideContent)} successfully in {stopwatch.Elapsed.TotalMilliseconds} ms."
                    : $"Exiting {nameof(HttpStringResponseMessageFactory)}.{nameof(ProvideContent)} with exception {caughtException.GetType().Name} in {stopwatch.Elapsed.TotalMilliseconds} ms.";

                // Emit exit log
                StaticMonitor.Inform(
                    InformationNotificationFactory.Instance.CreateNotification(exitMessage));
            }
        }
    }
}
