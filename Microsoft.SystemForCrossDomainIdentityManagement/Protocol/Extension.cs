//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Net.Http;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public abstract class Extension : IExtension
    {
        private const string ArgumentNameController = "controller";
        private const string ArgumentNameJsonDeserializingFactory = "jsonDeserializingFactory";
        private const string ArgumentNamePath = "path";
        private const string ArgumentNameSchemaIdentifier = "schemaIdentifier";
        private const string ArgumentNameTypeName = "typeName";

        protected Extension(
            string schemaIdentifier,
            string typeName,
            string path,
            Type controller,
            JsonDeserializingFactory jsonDeserializingFactory)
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
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of Supports
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            bool result = false;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is ignored so
            // that logging infrastructure issues don't affect business logic.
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
                        "Extension.Supports started – evaluating request for path {0}",
                        correlationIdentifier,
                        null,
                        request?.RequestUri?.AbsolutePath));
            }

            try
            {
                if (request == null)
                {
                    throw new ArgumentNullException(nameof(request));
                }

                result =
                    request.RequestUri?.AbsolutePath?.EndsWith(
                           this.Path,
                           StringComparison.OrdinalIgnoreCase) == true;

                return result;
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
                            "Extension.Supports finished – duration {0} ms, result {1}, exception: {2}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            result,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}