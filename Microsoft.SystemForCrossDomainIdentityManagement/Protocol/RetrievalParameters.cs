//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    public abstract class RetrievalParameters : IRetrievalParameters
    {
        // Static monitor instance so this class can emit logs even when not created via DI
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected RetrievalParameters(
            string schemaIdentifier,
            string path,
            IReadOnlyCollection<string> requestedAttributePaths,
            IReadOnlyCollection<string> excludedAttributePaths)
        {
            // Begin logging
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(RetrievalParameters)} constructor with schemaIdentifier='{schemaIdentifier}', path='{path}', requestedAttributePathsCount='{requestedAttributePaths?.Count ?? 0}', excludedAttributePathsCount='{excludedAttributePaths?.Count ?? 0}'."));
            try
            {
                if (string.IsNullOrWhiteSpace(schemaIdentifier))
                {
                    throw new ArgumentNullException(nameof(schemaIdentifier));
                }

                if (string.IsNullOrWhiteSpace(path))
                {
                    throw new ArgumentNullException(nameof(path));
                }

                this.SchemaIdentifier = schemaIdentifier;
                this.Path = path;
                this.RequestedAttributePaths =
                    requestedAttributePaths ?? throw new ArgumentNullException(nameof(requestedAttributePaths));
                this.ExcludedAttributePaths =
                    excludedAttributePaths ?? throw new ArgumentNullException(nameof(excludedAttributePaths));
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
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(RetrievalParameters)} constructor (duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException == null ? "none" : caughtException.Message)})"));
            }
        }

        protected RetrievalParameters(string schemaIdentifier, string path)
        {
            // Begin logging
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(RetrievalParameters)} constructor with schemaIdentifier='{schemaIdentifier}', path='{path}'."));
            try
            {
                if (string.IsNullOrWhiteSpace(schemaIdentifier))
                {
                    throw new ArgumentNullException(nameof(schemaIdentifier));
                }

                if (string.IsNullOrWhiteSpace(path))
                {
                    throw new ArgumentNullException(nameof(path));
                }

                this.SchemaIdentifier = schemaIdentifier;
                this.Path = path;
                this.RequestedAttributePaths = Array.Empty<string>();
                this.ExcludedAttributePaths = Array.Empty<string>();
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
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(RetrievalParameters)} constructor (duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException == null ? "none" : caughtException.Message)})"));
            }
        }

        public IReadOnlyCollection<string> ExcludedAttributePaths
        {
            get;
            private set;
        }

        public string Path
        {
            get;
            private set;
        }

        public IReadOnlyCollection<string> RequestedAttributePaths
        {
            get;
            private set;
        }

        public string SchemaIdentifier
        {
            get;
            private set;
        }

        public override string ToString()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(ToString)} for {nameof(RetrievalParameters)} instance."));
            try
            {
                string result =
                    new Query
                    {
                        RequestedAttributePaths = this.RequestedAttributePaths,
                        ExcludedAttributePaths = this.ExcludedAttributePaths
                    }.Compose();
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
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(ToString)} (duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException == null ? "none" : caughtException.Message)})"));
            }
        }
    }
}