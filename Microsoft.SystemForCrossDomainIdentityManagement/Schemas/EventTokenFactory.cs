//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.Diagnostics;

    public abstract class EventTokenFactory
    {
        // Static monitor instance so the factory can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected EventTokenFactory(string issuer, JwtHeader header)
        {
            // Start timing – prefer highest resolution available
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Emit entry log with parameter details
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(EventTokenFactory)} constructor started",
                    $"issuer: {issuer ?? "null"}, header supplied: {(header != null).ToString()}"));

            try
            {
                if (string.IsNullOrWhiteSpace(issuer))
                {
                    throw new ArgumentNullException(nameof(issuer));
                }

                this.Issuer = issuer;
                this.Header = header ?? throw new ArgumentNullException(nameof(header));
            }
            catch (Exception ex)
            {
                caughtException = ex;
                // Emit exception details
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                // Emit exit log including duration and exception information
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(EventTokenFactory)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public JwtHeader Header
        {
            get;
            private set;
        }

        public string Issuer
        {
            get;
            private set;
        }

        public abstract IEventToken Create(IDictionary<string, object> events);
    }
}