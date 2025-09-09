//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    public class SingularUnsecuredEventTokenFactory : UnsecuredEventTokenFactory
    {
        public SingularUnsecuredEventTokenFactory(string issuer, string eventSchemaIdentifier)
            : base(issuer)
        {
            if (string.IsNullOrWhiteSpace(eventSchemaIdentifier))
            {
                throw new ArgumentNullException(nameof(eventSchemaIdentifier));
            }

            this.EventSchemaIdentifier = eventSchemaIdentifier;
        }

        private string EventSchemaIdentifier
        {
            get;
            set;
        }

        public override IEventToken Create(IDictionary<string, object> events)
        {
            // -------------------------------------------------------------
            // Detailed logging injected at entry/exit of Create
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily so that the
            // absence of logging infrastructure does not affect business logic.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            // Emit entry log if a monitor instance is available
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "SingularUnsecuredEventTokenFactory.Create started – events count = " + (events == null ? "null" : events.Count.ToString()),
                        correlationIdentifier,
                        null));
            }

            try
            {
                IDictionary<string, object> tokenEvents = new Dictionary<string, object>(1);
                tokenEvents.Add(this.EventSchemaIdentifier, events);
                IEventToken result = new EventToken(this.Issuer, this.Header, tokenEvents);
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
                            "SingularUnsecuredEventTokenFactory.Create finished – duration " + stopwatch.Elapsed.TotalMilliseconds + " ms, exception: " + (caughtException != null ? caughtException.Message : "none"),
                            correlationIdentifier,
                            null));
                }
            }
        }
    }
}