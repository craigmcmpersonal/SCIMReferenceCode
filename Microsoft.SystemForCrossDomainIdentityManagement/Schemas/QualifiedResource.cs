//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    [DataContract]
    public abstract class QualifiedResource : Resource
    {
        private const string ResourceSchemaIdentifierTemplateSuffix = "{0}";

        private string resourceSchemaIdentifierTemplate;

        protected QualifiedResource(string schemaIdentifier, string resourceSchemaPrefix)
        {
            this.OnInitialized(schemaIdentifier, resourceSchemaPrefix);
        }

        private string ResourceSchemaPrefix
        {
            get;
            set;
        }

        public virtual void AddResourceSchemaIdentifier(string resourceTypeName)
        {
            // -------------------------------------------------------------
            // Detailed logging injected at entry/exit of AddResourceSchemaIdentifier
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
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
                        "QualifiedResource.AddResourceSchemaIdentifier started – resourceTypeName={0}",
                        correlationIdentifier,
                        null,
                        string.IsNullOrWhiteSpace(resourceTypeName) ? "null or whitespace" : resourceTypeName));
            }

            try
            {
                if (this.TryGetResourceTypeName(out string value))
                {
                    string typeName = this.GetType().Name;
                    string errorMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionMultipleQualifiedResourceTypeIdentifiersTemplate,
                            typeName);
                    throw new InvalidOperationException(errorMessage);
                }
                string schemaIdentifier =
                    string.Format(
                        CultureInfo.InvariantCulture,
                        this.resourceSchemaIdentifierTemplate,
                        resourceTypeName);
                this.AddSchema(schemaIdentifier);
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
                            "QualifiedResource.AddResourceSchemaIdentifier finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        public void OnDeserialized(string schemaIdentifier, string resourceSchemaPrefix)
        {
            this.OnInitialized(schemaIdentifier, resourceSchemaPrefix);
            int countResourceSchemaIdentifiers =
                this
                .Schemas
                .Where(
                    (string item) =>
                        item.StartsWith(this.ResourceSchemaPrefix, StringComparison.Ordinal))
                .Count();
            if (countResourceSchemaIdentifiers > 1)
            {
                string typeName = this.GetType().Name;
                string errorMessage =
                    string.Format(
                        CultureInfo.InvariantCulture,
                        SystemForCrossDomainIdentityManagementSchemasResources.ExceptionMultipleQualifiedResourceTypeIdentifiersTemplate,
                        typeName);
                throw new InvalidOperationException(errorMessage);
            }
        }

        private void OnInitialized(string schemaIdentifier, string resourceSchemaPrefix)
        {
            if (string.IsNullOrWhiteSpace(schemaIdentifier))
            {
                throw new ArgumentNullException(nameof(schemaIdentifier));
            }

            if (string.IsNullOrWhiteSpace(resourceSchemaPrefix))
            {
                throw new ArgumentNullException(nameof(resourceSchemaPrefix));
            }

            this.ResourceSchemaPrefix = resourceSchemaPrefix;
            this.resourceSchemaIdentifierTemplate =
                this.ResourceSchemaPrefix + QualifiedResource.ResourceSchemaIdentifierTemplateSuffix;
        }

        public virtual bool TryGetResourceTypeName(out string resourceTypeName)
        {
            resourceTypeName = null;

            string resourceSchemaIdentifier =
                this
                .Schemas
                .SingleOrDefault(
                    (string item) =>
                        item.StartsWith(this.ResourceSchemaPrefix, StringComparison.Ordinal));
            if (string.IsNullOrWhiteSpace(resourceSchemaIdentifier))
            {
                return false;
            }
            string buffer = resourceSchemaIdentifier.Substring(this.ResourceSchemaPrefix.Length);
            if (buffer.Length <= 0)
            {
                return false;
            }
            resourceTypeName = buffer;
            return true;
        }
    }
}