//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // For resolving IMonitor
    using Microsoft.AspNetCore.Http; // For IHttpContextAccessor

    public abstract class RetrievalParameters : IRetrievalParameters
    {
        protected RetrievalParameters(
            string schemaIdentifier,
            string path,
            IReadOnlyCollection<string> requestedAttributePaths,
            IReadOnlyCollection<string> excludedAttributePaths)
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

        protected RetrievalParameters(string schemaIdentifier, string path)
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
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of ToString
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Failure is ignored so that
            // logging issues do not impact functional behavior.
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
                        "RetrievalParameters.ToString started – composing query string for path '" + this.Path + "'",
                        correlationIdentifier,
                        null));
            }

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
                            "RetrievalParameters.ToString finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}