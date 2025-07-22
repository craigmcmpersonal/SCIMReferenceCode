//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Globalization;
    using System.Linq;
    using System.Runtime.Serialization;

    [DataContract]
    public abstract class QualifiedResource : Resource
    {
        private const string ResourceSchemaIdentifierTemplateSuffix = "{0}";

        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private string resourceSchemaIdentifierTemplate;

        protected QualifiedResource(string schemaIdentifier, string resourceSchemaPrefix)
        {
            // Constructor contains a single statement; per instructions we do not modify it for logging
            this.OnInitialized(schemaIdentifier, resourceSchemaPrefix);
        }

        private string ResourceSchemaPrefix
        {
            get;
            set;
        }

        public virtual void AddResourceSchemaIdentifier(string resourceTypeName)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QualifiedResource)}.{nameof(AddResourceSchemaIdentifier)} started", $"resourceTypeName: {resourceTypeName}"));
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
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"{nameof(QualifiedResource)}.{nameof(AddResourceSchemaIdentifier)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public void OnDeserialized(string schemaIdentifier, string resourceSchemaPrefix)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QualifiedResource)}.{nameof(OnDeserialized)} started", $"schemaIdentifier: {schemaIdentifier}, resourceSchemaPrefix: {resourceSchemaPrefix}"));
            try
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
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"{nameof(QualifiedResource)}.{nameof(OnDeserialized)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private void OnInitialized(string schemaIdentifier, string resourceSchemaPrefix)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QualifiedResource)}.{nameof(OnInitialized)} started", $"schemaIdentifier: {schemaIdentifier}, resourceSchemaPrefix: {resourceSchemaPrefix}"));
            try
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
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"{nameof(QualifiedResource)}.{nameof(OnInitialized)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual bool TryGetResourceTypeName(out string resourceTypeName)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QualifiedResource)}.{nameof(TryGetResourceTypeName)} started", string.Empty));
            bool result = false;
            resourceTypeName = null;
            try
            {
                string resourceSchemaIdentifier =
                    this
                    .Schemas
                    .SingleOrDefault(
                        (string item) =>
                            item.StartsWith(this.ResourceSchemaPrefix, StringComparison.Ordinal));
                if (string.IsNullOrWhiteSpace(resourceSchemaIdentifier))
                {
                    result = false;
                    return result;
                }
                string buffer = resourceSchemaIdentifier.Substring(this.ResourceSchemaPrefix.Length);
                if (buffer.Length <= 0)
                {
                    result = false;
                    return result;
                }
                resourceTypeName = buffer;
                result = true;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QualifiedResource)}.{nameof(TryGetResourceTypeName)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}, result: {result}"));
            }
        }
    }
}