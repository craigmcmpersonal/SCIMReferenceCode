//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using Newtonsoft.Json;

    public class TrustedJsonFactory : JsonFactory
    {
        // Static monitor instance so this non-DI class can still emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public override Dictionary<string, object> Create(string json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(TrustedJsonFactory)}.{nameof(Create)} started",
                    $"parameter json length: {json?.Length ?? 0}"));
            try
            {
                Dictionary<string, object> result =
                    (Dictionary<string, object>)JsonConvert.DeserializeObject(
                        json);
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
                        $"{nameof(TrustedJsonFactory)}.{nameof(Create)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override string Create(string[] json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(TrustedJsonFactory)}.{nameof(Create)} started",
                    $"parameter json array length: {json?.Length ?? 0}"));
            try
            {
                string result = JsonConvert.SerializeObject(json);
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
                        $"{nameof(TrustedJsonFactory)}.{nameof(Create)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override string Create(Dictionary<string, object> json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(TrustedJsonFactory)}.{nameof(Create)} started",
                    $"parameter dictionary count: {json?.Count ?? 0}"));
            try
            {
                string result = JsonConvert.SerializeObject(json);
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
                        $"{nameof(TrustedJsonFactory)}.{nameof(Create)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override string Create(IDictionary<string, object> json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(TrustedJsonFactory)}.{nameof(Create)} started",
                    $"parameter dictionary count: {json?.Count ?? 0}"));
            try
            {
                string result = JsonConvert.SerializeObject(json);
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
                        $"{nameof(TrustedJsonFactory)}.{nameof(Create)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override string Create(IReadOnlyDictionary<string, object> json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(TrustedJsonFactory)}.{nameof(Create)} started",
                    $"parameter dictionary count: {json?.Count ?? 0}"));
            try
            {
                string result = JsonConvert.SerializeObject(json);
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
                        $"{nameof(TrustedJsonFactory)}.{nameof(Create)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}