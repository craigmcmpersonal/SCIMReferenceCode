//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Diagnostics;

    public sealed class SystemForCrossDomainIdentityManagementResourceIdentifier :
        ISystemForCrossDomainIdentityManagementResourceIdentifier
    {
        private const string SeparatorSegments = "/";

        private static readonly Lazy<string[]> SeperatorsSegments =
            new Lazy<string[]>(
                () =>
                    new string[]
                        {
                            SystemForCrossDomainIdentityManagementResourceIdentifier.SeparatorSegments
                        });

        // Static monitor instance so this class can emit logs even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public SystemForCrossDomainIdentityManagementResourceIdentifier(Uri identifier)
        {
            // --- BEGIN logging boilerplate ---
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(SystemForCrossDomainIdentityManagementResourceIdentifier)} constructor started",
                    $"identifier: {identifier}"));
            try
            {
                // --- ORIGINAL IMPLEMENTATION ----------------------------------------------------
                if (null == identifier)
                {
                    throw new ArgumentNullException(nameof(identifier));
                }

                string path = identifier.OriginalString;

                // System.Uri.Segments is not supported for relative identifiers.  
                var segmentsIndexed =
                    path.Split(SystemForCrossDomainIdentityManagementResourceIdentifier.SeperatorsSegments.Value, StringSplitOptions.None)
                    .Select(
                        (string item, int index) =>
                            new
                            {
                                Segment = item,
                                Index = index
                            })
                    .ToArray(); ;

                var segmentSystemForCrossDomainIdentityManagement =
                    segmentsIndexed
                    .LastOrDefault(
                        (item) =>
                            item.Segment.Equals(SchemaConstants.PathInterface, StringComparison.OrdinalIgnoreCase));
                if (null == segmentSystemForCrossDomainIdentityManagement)
                {
                    if (identifier.IsAbsoluteUri)
                    {
                        string exceptionMessage =
                            string.Format(
                                CultureInfo.InvariantCulture,
                                SystemForCrossDomainIdentityManagementSchemasResources.ExceptionInvalidIdentifierTemplate,
                                path);
                        throw new ArgumentException(exceptionMessage);
                    }
                }
                else
                {
                    segmentsIndexed =
                        segmentsIndexed
                        .Where(
                            (item) =>
                                item.Index > segmentSystemForCrossDomainIdentityManagement.Index)
                        .ToArray();
                }

                IReadOnlyCollection<string> segmentsRelative =
                    segmentsIndexed
                    .Select(
                        (item) =>
                            item.Segment)
                    .ToArray();

                string relativePath = string.Join(SystemForCrossDomainIdentityManagementResourceIdentifier.SeparatorSegments, segmentsRelative);

                if (!relativePath.StartsWith(SystemForCrossDomainIdentityManagementResourceIdentifier.SeparatorSegments, StringComparison.OrdinalIgnoreCase))
                {
                    relativePath = string.Concat(SystemForCrossDomainIdentityManagementResourceIdentifier.SeparatorSegments, relativePath);
                }

                this.RelativePath = relativePath;
                // --- END ORIGINAL IMPLEMENTATION ----------------------------------------------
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
                        $"{nameof(SystemForCrossDomainIdentityManagementResourceIdentifier)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public string RelativePath
        {
            get;
            private set;
        }
    }
}
