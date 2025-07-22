//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Runtime.Serialization;

    [DataContract]
    public abstract class Schematized : IJsonSerializable
    {
        // Static monitor instance so this class can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        [DataMember(Name = AttributeNames.Schemas, Order = 0)]
        private List<string> schemas;
        private IReadOnlyCollection<string> schemasWrapper;

        private object thisLock;
        private IJsonSerializable serializer;

        protected Schematized()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{this.GetType().Name} constructor started",
                    string.Empty));
            try
            {
                this.OnInitialization();
                this.OnInitialized();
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
                        $"{this.GetType().Name} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }


        public virtual IReadOnlyCollection<string> Schemas
        {
            get
            {
                return this.schemasWrapper;
            }
        }

        public void AddSchema(string schemaIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(AddSchema)} started",
                    $"schemaIdentifier: {schemaIdentifier ?? "null"}"));
            try
            {
                if (string.IsNullOrWhiteSpace(schemaIdentifier))
                {
                    throw new ArgumentNullException(nameof(schemaIdentifier));
                }

                Func<bool> containsFunction =
                    new Func<bool>(
                        () =>
                            this
                            .schemas
                            .Any(
                                (string item) =>
                                    string.Equals(
                                        item,
                                        schemaIdentifier,
                                        StringComparison.OrdinalIgnoreCase)));


                if (!containsFunction())
                {
                    lock (this.thisLock)
                    {
                        if (!containsFunction())
                        {
                            this.schemas.Add(schemaIdentifier);
                        }
                    }
                }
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
                        $"{nameof(AddSchema)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public bool Is(string scheme)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(Is)} started",
                    $"scheme: {scheme ?? "null"}"));
            try
            {
                if (string.IsNullOrWhiteSpace(scheme))
                {
                    throw new ArgumentNullException(nameof(scheme));
                }

                bool result =
                    this
                    .schemas
                    .Any(
                        (string item) =>
                            string.Equals(item, scheme, StringComparison.OrdinalIgnoreCase));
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
                        $"{nameof(Is)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            // Single statement method – skip logging as per guidelines.
            this.OnInitialized();
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            // Single statement method – skip logging as per guidelines.
            this.OnInitialization();
        }

        private void OnInitialization()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(OnInitialization)} started", string.Empty));
            try
            {
                this.thisLock = new object();
                this.serializer = new JsonSerializer(this);
                this.schemas = new List<string>();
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
                        $"{nameof(OnInitialization)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private void OnInitialized()
        {
            // Single statement method – skip logging as per guidelines.
            this.schemasWrapper = this.schemas.AsReadOnly();
        }

        public virtual Dictionary<string, object> ToJson()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ToJson)} started", string.Empty));
            try
            {
                Dictionary<string, object> result = this.serializer.ToJson();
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
                        $"{nameof(ToJson)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual string Serialize()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(Serialize)} started", string.Empty));
            try
            {
                IDictionary<string, object> json = this.ToJson();
                string result = JsonFactory.Instance.Create(json, true);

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
                        $"{nameof(Serialize)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override string ToString()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ToString)} started", string.Empty));
            try
            {
                string result = this.Serialize();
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
                        $"{nameof(ToString)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual bool TryGetPath(out string path)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(TryGetPath)} started", string.Empty));
            try
            {
                path = null;
                return false;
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
                        $"{nameof(TryGetPath)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual bool TryGetSchemaIdentifier(out string schemaIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(TryGetSchemaIdentifier)} started", string.Empty));
            try
            {
                schemaIdentifier = null;
                return false;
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
                        $"{nameof(TryGetSchemaIdentifier)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}