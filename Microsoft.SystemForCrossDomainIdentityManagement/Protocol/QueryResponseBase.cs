//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Diagnostics; // For Stopwatch

    [DataContract]
    public abstract class QueryResponseBase : Schematized
    {
        [DataMember(Name = ProtocolAttributeNames.Resources, Order = 3)]
        private Resource[] resources = null;

        // Static monitor instance so this class can log even when created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected QueryResponseBase()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase)} constructor 1 started", string.Empty));
            try
            {
                this.AddSchema(ProtocolSchemaIdentifiers.Version2ListResponse);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase)} constructor 1 finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        protected QueryResponseBase(IReadOnlyCollection<Resource> resources)
            : this()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase)} constructor 2 started", $"resources count: {resources?.Count}"));
            try
            {
                if (null == resources)
                {
                    throw new ArgumentNullException(nameof(resources));
                }

                this.resources = resources.ToArray();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase)} constructor 2 finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        protected QueryResponseBase(IList<Resource> resources)
            : this()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase)} constructor 3 started", $"resources count: {resources?.Count}"));
            try
            {
                if (null == resources)
                {
                    throw new ArgumentNullException(nameof(resources));
                }

                this.resources = resources.ToArray();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase)} constructor 3 finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        [DataMember(Name = ProtocolAttributeNames.ItemsPerPage, Order = 1)]
        public int ItemsPerPage
        {
            get;
            set;
        }

        public IEnumerable<Resource> Resources
        {
            get
            {
                return this.resources;
            }

            set
            {
                if (null == value)
                {
                    throw new InvalidOperationException(SystemForCrossDomainIdentityManagementProtocolResources.ExceptionInvalidValue);
                }

                this.resources = value.ToArray();
            }
        }

        [DataMember(Name = ProtocolAttributeNames.StartIndex, Order = 2)]
        public int? StartIndex
        {
            get;
            set;
        }

        [DataMember(Name = ProtocolAttributeNames.TotalResults, Order = 0)]
        public int TotalResults
        {
            get;
            set;
        }
    }

    [DataContract]
    public abstract class QueryResponseBase<TResource> : Schematized where TResource : Resource
    {
        [DataMember(Name = ProtocolAttributeNames.Resources, Order = 3)]
        private TResource[] resources;

        // Static monitor instance so this class can log even when created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected QueryResponseBase(string schemaIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase<TResource>)} constructor 1 started", $"schemaIdentifier: {schemaIdentifier}"));
            try
            {
                if (string.IsNullOrWhiteSpace(schemaIdentifier))
                {
                    throw new ArgumentNullException(nameof(schemaIdentifier));
                }

                this.AddSchema(schemaIdentifier);
                this.OnInitialization();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase<TResource>)} constructor 1 finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        protected QueryResponseBase(string schemaIdentifier, IReadOnlyCollection<TResource> resources)
            : this(schemaIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase<TResource>)} constructor 2 started", $"resources count: {resources?.Count}"));
            try
            {
                if (null == resources)
                {
                    throw new ArgumentNullException(nameof(resources));
                }

                this.resources = resources.ToArray();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase<TResource>)} constructor 2 finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        protected QueryResponseBase(string schemaIdentifier, IList<TResource> resources)
            : this(schemaIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase<TResource>)} constructor 3 started", $"resources count: {resources?.Count}"));
            try
            {
                if (null == resources)
                {
                    throw new ArgumentNullException(nameof(resources));
                }

                this.resources = resources.ToArray();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QueryResponseBase<TResource>)} constructor 3 finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        [DataMember(Name = ProtocolAttributeNames.ItemsPerPage, Order = 1)]
        public int ItemsPerPage
        {
            get;
            set;
        }

        public IEnumerable<TResource> Resources
        {
            get
            {
                return this.resources;
            }

            set
            {
                if (null == value)
                {
                    throw new InvalidOperationException(SystemForCrossDomainIdentityManagementProtocolResources.ExceptionInvalidValue);
                }
                this.resources = value.ToArray();
            }
        }

        [DataMember(Name = ProtocolAttributeNames.StartIndex, Order = 2)]
        public int? StartIndex
        {
            get;
            set;
        }

        [DataMember(Name = ProtocolAttributeNames.TotalResults, Order = 0)]
        public int TotalResults
        {
            get;
            set;
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            // Method has a single statement; per instructions we do not modify it for logging.
            this.OnInitialization();
        }

        private void OnInitialization()
        {
            // Method has a single statement; per instructions we do not modify it for logging.
            this.resources = Array.Empty<TResource>();
        }
    }
}