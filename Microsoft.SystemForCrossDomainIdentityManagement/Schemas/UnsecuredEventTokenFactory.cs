//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.IdentityModel.Tokens.Jwt;
    using System.Diagnostics;

    public abstract class UnsecuredEventTokenFactory : EventTokenFactory
    {
        // Static monitor instance so the factory can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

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
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(UnsecuredEventTokenFactory)}.{nameof(ComposeHeader)} started", string.Empty));
            JwtHeader result = null;
            try
            {
                result = new JwtHeader();
                result.Add(EventToken.HeaderKeyAlgorithm, EventToken.JwtAlgorithmNone);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"{nameof(UnsecuredEventTokenFactory)}.{nameof(ComposeHeader)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
            return result;
        }
    }
}