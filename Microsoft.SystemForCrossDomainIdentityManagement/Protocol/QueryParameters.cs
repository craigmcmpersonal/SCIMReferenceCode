//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    public sealed class QueryParameters : RetrievalParameters, IQueryParameters
    {
        // Static monitor instance so this class can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public QueryParameters(
            string schemaIdentifier,
            string path,
            IFilter filter,
            IReadOnlyCollection<string> requestedAttributePaths,
            IReadOnlyCollection<string> excludedAttributePaths)
            : base(schemaIdentifier, path, requestedAttributePaths, excludedAttributePaths)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QueryParameters)} constructor 1 started", $"schemaIdentifier: {schemaIdentifier}, path: {path}, filter: {filter}, requestedAttributePaths count: {requestedAttributePaths?.Count}, excludedAttributePaths count: {excludedAttributePaths?.Count}"));
            try
            {
                if (null == filter)
                {
                    throw new ArgumentNullException(nameof(filter));
                }

                this.AlternateFilters = filter.ToCollection();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QueryParameters)} constructor 1 finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public QueryParameters(
            string schemaIdentifier,
            string path,
            IReadOnlyCollection<IFilter> alternateFilters,
            IReadOnlyCollection<string> requestedAttributePaths,
            IReadOnlyCollection<string> excludedAttributePaths)
            : base(schemaIdentifier, path, requestedAttributePaths, excludedAttributePaths)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QueryParameters)} constructor 2 started", $"schemaIdentifier: {schemaIdentifier}, path: {path}, alternateFilters count: {alternateFilters?.Count}, requestedAttributePaths count: {requestedAttributePaths?.Count}, excludedAttributePaths count: {excludedAttributePaths?.Count}"));
            try
            {
                this.AlternateFilters = alternateFilters ?? throw new ArgumentNullException(nameof(alternateFilters));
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QueryParameters)} constructor 2 finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public QueryParameters(
            string schemaIdentifier,
            string path,
            IPaginationParameters paginationParameters)
            : this(schemaIdentifier, path, Array.Empty<IFilter>(), Array.Empty<string>(), Array.Empty<string>())
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QueryParameters)} constructor 3 started", $"schemaIdentifier: {schemaIdentifier}, path: {path}, paginationParameters: {paginationParameters}"));
            try
            {
                this.PaginationParameters = paginationParameters ?? throw new ArgumentNullException(nameof(paginationParameters));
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QueryParameters)} constructor 3 finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        [Obsolete("Use QueryParameters(string, string, IFilter, IReadOnlyCollection<string>, IReadOnlyCollection<string>) instead")]
        public QueryParameters(
            string schemaIdentifier,
            IFilter filter,
            IReadOnlyCollection<string> requestedAttributePaths,
            IReadOnlyCollection<string> excludedAttributePaths)
            : this(
                schemaIdentifier,
                new SchemaIdentifier(schemaIdentifier).FindPath(),
                filter,
                requestedAttributePaths,
                excludedAttributePaths)
        {
            // No additional implementation required; logging happens in the chained constructor.
        }

        [Obsolete("Use QueryParameters(string, string, IReadOnlyCollection<IFilter>, IReadOnlyCollection<string>, IReadOnlyCollection<string>) instead")]
        public QueryParameters(
            string schemaIdentifier,
            IReadOnlyCollection<IFilter> alternateFilters,
            IReadOnlyCollection<string> requestedAttributePaths,
            IReadOnlyCollection<string> excludedAttributePaths)
            : this(
                schemaIdentifier,
                new SchemaIdentifier(schemaIdentifier).FindPath(),
                alternateFilters,
                requestedAttributePaths,
                excludedAttributePaths)
        {
            // No additional implementation required; logging happens in the chained constructor.
        }

        public IReadOnlyCollection<IFilter> AlternateFilters
        {
            get;
            private set;
        }

        public IPaginationParameters PaginationParameters
        {
            get;
            set;
        }

        public override string ToString()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(QueryParameters)}.{nameof(ToString)} started", string.Empty));
            string result = null;
            try
            {
                result =
                    new Query
                    {
                        AlternateFilters = this.AlternateFilters,
                        RequestedAttributePaths = this.RequestedAttributePaths,
                        ExcludedAttributePaths = this.ExcludedAttributePaths,
                        PaginationParameters = this.PaginationParameters
                    }.Compose();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(QueryParameters)}.{nameof(ToString)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
            return result;
        }
    }
}