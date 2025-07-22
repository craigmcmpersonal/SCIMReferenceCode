//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Net.Http;
    using System.Diagnostics;

    public abstract class Extension : IExtension
    {
        private const string ArgumentNameController = "controller";
        private const string ArgumentNameJsonDeserializingFactory = "jsonDeserializingFactory";
        private const string ArgumentNamePath = "path";
        private const string ArgumentNameSchemaIdentifier = "schemaIdentifier";
        private const string ArgumentNameTypeName = "typeName";

        // Static monitor instance for emitting logs from within this class
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected Extension(
            string schemaIdentifier,
            string typeName,
            string path,
            Type controller,
            JsonDeserializingFactory jsonDeserializingFactory)
        {
            // Begin logging for constructor execution
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(Extension)} constructor started",
                    $"schemaIdentifier: {schemaIdentifier}, typeName: {typeName}, path: {path}, controller: {controller?.FullName ?? "null"}"));
            try
            {
                if (string.IsNullOrWhiteSpace(schemaIdentifier))
                {
                    throw new ArgumentNullException(Extension.ArgumentNameSchemaIdentifier);
                }

                if (string.IsNullOrWhiteSpace(typeName))
                {
                    throw new ArgumentNullException(Extension.ArgumentNameTypeName);
                }

                if (string.IsNullOrWhiteSpace(path))
                {
                    throw new ArgumentNullException(Extension.ArgumentNamePath);
                }

                this.SchemaIdentifier = schemaIdentifier;
                this.TypeName = typeName;
                this.Path = path;
                this.Controller = controller ?? throw new ArgumentNullException(Extension.ArgumentNameController);
                this.JsonDeserializingFactory = jsonDeserializingFactory ?? throw new ArgumentNullException(Extension.ArgumentNameJsonDeserializingFactory);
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
                        $"{nameof(Extension)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public Type Controller
        {
            get;
            private set;
        }

        public JsonDeserializingFactory JsonDeserializingFactory
        {
            get;
            private set;
        }

        public string Path
        {
            get;
            private set;
        }

        public string SchemaIdentifier
        {
            get;
            private set;
        }

        public string TypeName
        {
            get;
            private set;
        }

        public virtual bool Supports(HttpRequestMessage request)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(Extension)}.{nameof(Supports)} started",
                    $"request: {(request?.RequestUri?.AbsoluteUri ?? "null")}"));
            try
            {
                if (request == null)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                bool result =
                    request.RequestUri?.AbsolutePath?.EndsWith(
                           this.Path,
                           StringComparison.OrdinalIgnoreCase) == true;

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
                        $"{nameof(Extension)}.{nameof(Supports)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}