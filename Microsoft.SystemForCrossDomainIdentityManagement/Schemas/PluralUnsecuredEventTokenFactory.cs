//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    public class PluralUnsecuredEventTokenFactory : UnsecuredEventTokenFactory
    {
        // Static monitor instance so this non-DI class can still emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public PluralUnsecuredEventTokenFactory(string issuer)
            : base(issuer)
        {
            // Emit start/finish logs for the constructor body (currently empty)
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(PluralUnsecuredEventTokenFactory)} constructor started",
                    $"parameter issuer: {issuer ?? "null"}"));
            try
            {
                // No additional constructor logic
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
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(PluralUnsecuredEventTokenFactory)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override IEventToken Create(IDictionary<string, object> events)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(PluralUnsecuredEventTokenFactory)}.{nameof(Create)} started",
                    $"parameter events null?: {events == null}"));
            try
            {
                if (null == events)
                {
                    throw new ArgumentNullException(nameof(events));
                }

                IEventToken result = new EventToken(this.Issuer, this.Header, events);
                return result;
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
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(PluralUnsecuredEventTokenFactory)}.{nameof(Create)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}