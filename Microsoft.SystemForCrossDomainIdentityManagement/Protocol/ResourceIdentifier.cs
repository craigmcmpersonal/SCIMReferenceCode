//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Globalization;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public sealed class ResourceIdentifier : IResourceIdentifier
    {
        public ResourceIdentifier()
        {
        }

        public ResourceIdentifier(string schemaIdentifier, string resourceIdentifier)
        {
            if (string.IsNullOrWhiteSpace(schemaIdentifier))
            {
                throw new ArgumentNullException(nameof(schemaIdentifier));
            }

            if (string.IsNullOrWhiteSpace(resourceIdentifier))
            {
                throw new ArgumentNullException(nameof(resourceIdentifier));
            }

            this.SchemaIdentifier = schemaIdentifier;
            this.Identifier = resourceIdentifier;
        }

        public string Identifier
        {
            get;
            set;
        }

        public string SchemaIdentifier
        {
            get;
            set;
        }

        public override bool Equals(object obj)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of Equals
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "ResourceIdentifier.Equals started – obj parameter type = {0}",
                        correlationIdentifier,
                        null,
                        obj == null ? "null" : obj.GetType().FullName));
            }

            bool result = false;
            try
            {
                if (obj == null)
                {
                    result = false;
                }
                else
                {
                    IResourceIdentifier otherIdentifier = obj as IResourceIdentifier;
                    if (null == otherIdentifier)
                    {
                        result = false;
                    }
                    else if (!string.Equals(this.SchemaIdentifier, otherIdentifier.SchemaIdentifier, StringComparison.OrdinalIgnoreCase))
                    {
                        result = false;
                    }
                    else if (!string.Equals(this.Identifier, otherIdentifier.Identifier, StringComparison.OrdinalIgnoreCase))
                    {
                        result = false;
                    }
                    else
                    {
                        result = true;
                    }
                }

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
                            "ResourceIdentifier.Equals finished – duration {0} ms, exception: {1}, result: {2}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none",
                            result));
                }
            }
        }

        public override int GetHashCode()
        {
            int identifierCode = string.IsNullOrWhiteSpace(this.Identifier) ? 0 : this.Identifier.GetHashCode(StringComparison.InvariantCulture);
            int schemaIdentifierCode = string.IsNullOrWhiteSpace(this.SchemaIdentifier) ? 0 : this.SchemaIdentifier.GetHashCode(StringComparison.InvariantCulture);
            int result = identifierCode ^ schemaIdentifierCode;
            return result;
        }

        public override string ToString()
        {
            string result =
                string.Format(
                    CultureInfo.InvariantCulture,
                    SystemForCrossDomainIdentityManagementProtocolResources.ResourceIdentifierTemplate,
                    this.SchemaIdentifier,
                    this.Identifier);
            return result;
        }
    }
}