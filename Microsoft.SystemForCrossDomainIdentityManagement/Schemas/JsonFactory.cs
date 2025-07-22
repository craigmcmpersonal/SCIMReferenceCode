//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using Newtonsoft.Json;

    public abstract class JsonFactory
    {
        // Static monitor instance so this non-DI class can still emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private static readonly Lazy<JsonFactory> LargeObjectFactory =
            new Lazy<JsonFactory>(
                () =>
                    new TrustedJsonFactory());

        private static readonly Lazy<JsonFactory> Singleton =
            new Lazy<JsonFactory>(
                () =>
                    JsonFactory.InitializeFactory());

        public static JsonFactory Instance
        {
            get
            {
                return JsonFactory.Singleton.Value;
            }
        }

        public abstract Dictionary<string, object> Create(string json);

        public virtual Dictionary<string, object> Create(string json, bool acceptLargeObjects)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonFactory)}.{nameof(Create)}({typeof(string).Name}, bool) started",
                    $"parameter json length: {json?.Length ?? 0}, acceptLargeObjects: {acceptLargeObjects}"));
            try
            {
                Dictionary<string, object> result =
                    acceptLargeObjects ?
                        JsonFactory.LargeObjectFactory.Value.Create(json) :
                        this.Create(json);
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
                        $"{nameof(JsonFactory)}.{nameof(Create)}({typeof(string).Name}, bool) finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public abstract string Create(string[] json);

        public virtual string Create(string[] json, bool acceptLargeObjects)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonFactory)}.{nameof(Create)}({typeof(string[]).Name}, bool) started",
                    $"parameter json array length: {json?.Length ?? 0}, acceptLargeObjects: {acceptLargeObjects}"));
            try
            {
                string result =
                    acceptLargeObjects ?
                        JsonFactory.LargeObjectFactory.Value.Create(json) :
                        this.Create(json);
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
                        $"{nameof(JsonFactory)}.{nameof(Create)}({typeof(string[]).Name}, bool) finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public abstract string Create(Dictionary<string, object> json);

        public virtual string Create(Dictionary<string, object> json, bool acceptLargeObjects)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonFactory)}.{nameof(Create)}({typeof(Dictionary<string, object>).Name}, bool) started",
                    $"parameter dictionary count: {json?.Count ?? 0}, acceptLargeObjects: {acceptLargeObjects}"));
            try
            {
                string result =
                    acceptLargeObjects ?
                        JsonFactory.LargeObjectFactory.Value.Create(json) :
                        this.Create(json);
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
                        $"{nameof(JsonFactory)}.{nameof(Create)}({typeof(Dictionary<string, object>).Name}, bool) finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public abstract string Create(IDictionary<string, object> json);

        public virtual string Create(IDictionary<string, object> json, bool acceptLargeObjects)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonFactory)}.{nameof(Create)}({typeof(IDictionary<string, object>).Name}, bool) started",
                    $"parameter dictionary count: {json?.Count ?? 0}, acceptLargeObjects: {acceptLargeObjects}"));
            try
            {
                string result =
                    acceptLargeObjects ?
                        JsonFactory.LargeObjectFactory.Value.Create(json) :
                        this.Create(json);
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
                        $"{nameof(JsonFactory)}.{nameof(Create)}({typeof(IDictionary<string, object>).Name}, bool) finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public abstract string Create(IReadOnlyDictionary<string, object> json);

        public virtual string Create(IReadOnlyDictionary<string, object> json, bool acceptLargeObjects)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonFactory)}.{nameof(Create)}({typeof(IReadOnlyDictionary<string, object>).Name}, bool) started",
                    $"parameter dictionary count: {json?.Count ?? 0}, acceptLargeObjects: {acceptLargeObjects}"));
            try
            {
                string result =
                    acceptLargeObjects ?
                        JsonFactory.LargeObjectFactory.Value.Create(json) :
                        this.Create(json);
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
                        $"{nameof(JsonFactory)}.{nameof(Create)}({typeof(IReadOnlyDictionary<string, object>).Name}, bool) finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private static JsonFactory InitializeFactory()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(JsonFactory)}.{nameof(InitializeFactory)} started",
                    "Initializing JsonFactory instance"));
            try
            {
                JsonFactory result;
                if (SystemForCrossDomainIdentityManagementConfigurationSection.Instance.AcceptLargeObjects)
                {
                    result = new TrustedJsonFactory();
                }
                else
                {
                    result = new Implementation();
                }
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
                        $"{nameof(JsonFactory)}.{nameof(InitializeFactory)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private class Implementation : JsonFactory
        {
            public override Dictionary<string, object> Create(string json)
            {
                var stopwatch = Stopwatch.StartNew();
                Exception caughtException = null;
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(Implementation)}.{nameof(Create)}({typeof(string).Name}) started",
                        $"parameter json length: {json?.Length ?? 0}"));
                try
                {
                    Dictionary<string, object> result =
                        JsonConvert.DeserializeObject<Dictionary<string, object>>(json);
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
                            $"{nameof(Implementation)}.{nameof(Create)}({typeof(string).Name}) finished",
                            $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
                }
            }

            public override string Create(string[] json)
            {
                var stopwatch = Stopwatch.StartNew();
                Exception caughtException = null;
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(Implementation)}.{nameof(Create)}({typeof(string[]).Name}) started",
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
                            $"{nameof(Implementation)}.{nameof(Create)}({typeof(string[]).Name}) finished",
                            $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
                }
            }

            public override string Create(Dictionary<string, object> json)
            {
                var stopwatch = Stopwatch.StartNew();
                Exception caughtException = null;
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(Implementation)}.{nameof(Create)}({typeof(Dictionary<string, object>).Name}) started",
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
                            $"{nameof(Implementation)}.{nameof(Create)}({typeof(Dictionary<string, object>).Name}) finished",
                            $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
                }
            }

            public override string Create(IDictionary<string, object> json)
            {
                var stopwatch = Stopwatch.StartNew();
                Exception caughtException = null;
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(Implementation)}.{nameof(Create)}({typeof(IDictionary<string, object>).Name}) started",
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
                            $"{nameof(Implementation)}.{nameof(Create)}({typeof(IDictionary<string, object>).Name}) finished",
                            $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
                }
            }

            public override string Create(IReadOnlyDictionary<string, object> json)
            {
                var stopwatch = Stopwatch.StartNew();
                Exception caughtException = null;
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(Implementation)}.{nameof(Create)}({typeof(IReadOnlyDictionary<string, object>).Name}) started",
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
                            $"{nameof(Implementation)}.{nameof(Create)}({typeof(IReadOnlyDictionary<string, object>).Name}) finished",
                            $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
                }
            }
        }
    }
}
