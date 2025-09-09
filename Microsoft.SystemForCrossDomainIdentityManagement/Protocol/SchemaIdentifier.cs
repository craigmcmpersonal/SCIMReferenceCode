//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public class SchemaIdentifier : ISchemaIdentifier
    {
        public SchemaIdentifier(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentNullException(nameof(value));
            }

            this.Value = value;
        }

        public string Value
        {
            get;
            private set;
        }

        public string FindPath()
        {
            // -------------------------------------------------------------
            // Detailed logging injected at entry/exit of FindPath
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is
            // ignored so that issues in logging infrastructure do not affect
            // business logic.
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
                        "SchemaIdentifier.FindPath started - schema identifier = {0}",
                        correlationIdentifier,
                        null,
                        this.Value));
            }

            try
            {
                if (!this.TryFindPath(out string result))
                {
                    throw new NotSupportedException(this.Value);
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
                            "SchemaIdentifier.FindPath finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        public bool TryFindPath(out string path)
        {
            path = null;

            switch (this.Value)
            {
                case SchemaIdentifiers.Core2EnterpriseUser:
                case SchemaIdentifiers.Core2User:
                    path = ProtocolConstants.PathUsers;
                    return true;
                case SchemaIdentifiers.Core2Group:
                    path = ProtocolConstants.PathGroups;
                    return true;
                case SchemaIdentifiers.None:
                    path = SchemaConstants.PathInterface;
                    return true;
                default:
                    return false;
            }
        }
    }
}