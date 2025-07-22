//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    public sealed class ResourceRetrievalParameters : RetrievalParameters, IResourceRetrievalParameters
    {
        // Static monitor instance so this class can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public ResourceRetrievalParameters(
            string schemaIdentifier,
            string path,
            string resourceIdentifier,
            IReadOnlyCollection<string> requestedAttributePaths,
            IReadOnlyCollection<string> excludedAttributePaths)
            : base(schemaIdentifier, path, requestedAttributePaths, excludedAttributePaths)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ResourceRetrievalParameters)} constructor 1 started",
                    $"schemaIdentifier: {schemaIdentifier}, path: {path}, resourceIdentifier: {resourceIdentifier}, requestedAttributePaths count: {requestedAttributePaths?.Count}, excludedAttributePaths count: {excludedAttributePaths?.Count}"));
            try
            {
                if (null == resourceIdentifier)
                {
                    throw new ArgumentNullException(nameof(resourceIdentifier));
                }

                this.ResourceIdentifier =
                    new ResourceIdentifier()
                    {
                        Identifier = resourceIdentifier,
                        SchemaIdentifier = this.SchemaIdentifier
                    };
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
                        $"{nameof(ResourceRetrievalParameters)} constructor 1 finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public ResourceRetrievalParameters(
            string schemaIdentifier,
            string path,
            string resourceIdentifier)
            : base(schemaIdentifier, path)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ResourceRetrievalParameters)} constructor 2 started",
                    $"schemaIdentifier: {schemaIdentifier}, path: {path}, resourceIdentifier: {resourceIdentifier}"));
            try
            {
                if (null == resourceIdentifier)
                {
                    throw new ArgumentNullException(nameof(resourceIdentifier));
                }

                this.ResourceIdentifier =
                    new ResourceIdentifier()
                    {
                        Identifier = resourceIdentifier,
                        SchemaIdentifier = this.SchemaIdentifier
                    };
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
                        $"{nameof(ResourceRetrievalParameters)} constructor 2 finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public IResourceIdentifier ResourceIdentifier
        {
            get;
            private set;
        }
    }
}