//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Runtime.Serialization;
    using System.Diagnostics; // For Stopwatch

    [DataContract]
    public sealed class BulkRequestOperation : BulkOperation
    {
        private Uri path;

        [DataMember(Name = ProtocolAttributeNames.Path, Order = 0)]
        private string pathValue;

        // Static monitor instance so this class can log even when created from static helpers
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private BulkRequestOperation()
        {
        }

        [DataMember(Name = ProtocolAttributeNames.Data, Order = 4)]
        public object Data
        {
            get;
            set;
        }

        public Uri Path
        {
            get => this.path;

            set
            {
                this.path = value;
                this.pathValue = new SystemForCrossDomainIdentityManagementResourceIdentifier(value).RelativePath;
            }
        }

        public static BulkRequestOperation CreateDeleteOperation(Uri resource) =>
            new BulkRequestOperation
            {
                Method = HttpMethod.Delete,
                Path = resource ?? throw new ArgumentNullException(nameof(resource))
            };

        public static BulkRequestOperation CreatePatchOperation(Uri resource, PatchRequest2 data)
        {
            // BEGIN logging boilerplate
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(BulkRequestOperation)}.{nameof(CreatePatchOperation)} with resource={(resource == null ? "null" : resource.ToString())}, data={(data == null ? "null" : "PatchRequest2")}."));
            // END logging boilerplate
            try
            {
                if (null == resource)
                {
                    throw new ArgumentNullException(nameof(resource));
                }

                if (null == data)
                {
                    throw new ArgumentNullException(nameof(data));
                }
                PatchRequest2 patchRequest = new PatchRequest2(data.Operations);
                BulkRequestOperation result = new BulkRequestOperation
                {
                    Method = ProtocolExtensions.PatchMethod,
                    Path = resource,
                    Data = patchRequest
                };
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
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(BulkRequestOperation)}.{nameof(CreatePatchOperation)}. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}."));
            }
        }

        public static BulkRequestOperation CreatePostOperation(Resource data)
        {
            // BEGIN logging boilerplate
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(BulkRequestOperation)}.{nameof(CreatePostOperation)} with data={(data == null ? "null" : data.GetType().Name)}."));
            // END logging boilerplate
            try
            {
                if (null == data)
                {
                    throw new ArgumentNullException(nameof(data));
                }

                if (null == data.Schemas)
                {
                    throw new ArgumentException(SystemForCrossDomainIdentityManagementProtocolResources.ExceptionUnidentifiableSchema);
                }

                if (!data.Schemas.Any())
                {
                    throw new ArgumentException(SystemForCrossDomainIdentityManagementProtocolResources.ExceptionUnidentifiableSchema);
                }

                IList<Uri> paths = new List<Uri>(1);
                IEnumerable<ISchemaIdentifier> schemaIdentifiers =
                    data
                    .Schemas
                    .Select(
                        (string item) =>
                            new SchemaIdentifier(item));
                foreach (ISchemaIdentifier schemaIdentifier in schemaIdentifiers)
                {
                    Uri schemaIdentifierPath = null;
                    if (schemaIdentifier.TryFindPath(out string pathValue))
                    {
                        schemaIdentifierPath = new Uri(pathValue, UriKind.Relative);
                        if
                        (
                            !paths
                            .Any(
                                (Uri item) =>
                                    0 == Uri.Compare(
                                            item,
                                            schemaIdentifierPath,
                                            UriComponents.AbsoluteUri,
                                            UriFormat.UriEscaped,
                                            StringComparison.OrdinalIgnoreCase))
                        )
                        {
                            paths.Add(schemaIdentifierPath);
                        }
                    }

                    if (data.TryGetPathIdentifier(out Uri resourcePath))
                    {
                        if
                       (
                           !paths
                           .Any(
                               (Uri item) =>
                                   0 == Uri.Compare(
                                           item,
                                           resourcePath,
                                           UriComponents.AbsoluteUri,
                                           UriFormat.UriEscaped,
                                           StringComparison.OrdinalIgnoreCase))
                       )
                        {
                            paths.Add(resourcePath);
                        }
                    }
                }

                if (paths.Count != 1)
                {
                    string schemas = string.Join(Environment.NewLine, data.Schemas);
                    throw new NotSupportedException(schemas);
                }

                BulkRequestOperation result = new BulkRequestOperation
                {
                    path = paths.Single(),
                    Method = HttpMethod.Post,
                    Data = data
                };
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
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(BulkRequestOperation)}.{nameof(CreatePostOperation)}. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}."));
            }
        }

        private void InitializePath(string value)
        {
            // BEGIN logging boilerplate
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(BulkRequestOperation)}.{nameof(InitializePath)} with value={(string.IsNullOrWhiteSpace(value) ? "<null or whitespace>" : value)}."));
            // END logging boilerplate
            try
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    this.path = null;
                    return;
                }

                this.path = new Uri(value, UriKind.Relative);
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
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(BulkRequestOperation)}.{nameof(InitializePath)}. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception: {(caughtException == null ? "none" : caughtException.Message)}."));
            }
        }

        private void InitializePath() => this.InitializePath(this.pathValue);
        
        [OnDeserialized]
        private void OnDeserialized(StreamingContext _) => this.InitializePath();
    }
}
