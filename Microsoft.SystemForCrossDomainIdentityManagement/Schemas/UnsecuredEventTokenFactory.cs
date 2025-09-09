//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.IdentityModel.Tokens.Jwt;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public abstract class UnsecuredEventTokenFactory : EventTokenFactory
    {

        private static readonly Lazy<JwtHeader> UnsecuredTokenHeader =
            new Lazy<JwtHeader>(
                () =>
                    UnsecuredEventTokenFactory.ComposeHeader());

        protected UnsecuredEventTokenFactory(string issuer)
            : base(issuer, UnsecuredEventTokenFactory.UnsecuredTokenHeader.Value)
        {
        }

        private static JwtHeader ComposeHeader()
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of ComposeHeader
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is
            // ignored so that logging infrastructure issues don't affect business logic.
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
                        "UnsecuredEventTokenFactory.ComposeHeader started", // message
                        correlationIdentifier,
                        null));
            }

            JwtHeader result = null;
            try
            {
                result = new JwtHeader();
                result.Add(EventToken.HeaderKeyAlgorithm, EventToken.JwtAlgorithmNone);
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
                if (monitor != null)
                {
                    monitor.Inform(
                        InformationNotificationFactory.Instance.FormatNotification(
                            "UnsecuredEventTokenFactory.ComposeHeader finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }

            return result;
        }
    }
}