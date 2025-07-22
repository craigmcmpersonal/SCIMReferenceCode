// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Diagnostics; // For Stopwatch

    public abstract class SystemForCrossDomainIdentityManagementRequest<TPayload> : IRequest<TPayload>
        where TPayload : class
    {
        // Static monitor instance so this class can log even when created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected SystemForCrossDomainIdentityManagementRequest(
            HttpRequestMessage request,
            TPayload payload,
            string correlationIdentifier,
            IReadOnlyCollection<IExtension> extensions)
        {
            // Emit entry/exit logs with duration measurement and exception capture
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(SystemForCrossDomainIdentityManagementRequest<TPayload>)} constructor started. correlationIdentifier={correlationIdentifier}",
                    correlationIdentifier));
            try
            {
                if (null == request)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                if (string.IsNullOrWhiteSpace(correlationIdentifier))
                {
                    throw new ArgumentNullException(nameof(extensions));
                }

                this.BaseResourceIdentifier = request.GetBaseResourceIdentifier();
                this.Request = request;
                this.Payload = payload ?? throw new ArgumentNullException(nameof(payload));
                this.CorrelationIdentifier = correlationIdentifier;
                this.Extensions = extensions;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex, correlationIdentifier));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(SystemForCrossDomainIdentityManagementRequest<TPayload>)} constructor finished. duration={stopwatch.Elapsed.TotalMilliseconds} ms. exception={(caughtException?.Message ?? "none")}",
                        correlationIdentifier));
            }
        }

        public Uri BaseResourceIdentifier
        {
            get;
            private set;
        }

        public string CorrelationIdentifier
        {
            get;
            private set;
        }

        public IReadOnlyCollection<IExtension> Extensions
        {
            get;
            private set;
        }

        public TPayload Payload
        {
            get;
            private set;
        }

        public HttpRequestMessage Request
        {
            get;
            private set;
        }
    }
}
