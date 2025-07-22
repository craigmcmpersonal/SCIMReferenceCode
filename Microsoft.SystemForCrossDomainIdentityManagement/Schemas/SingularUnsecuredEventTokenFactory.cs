//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    public class SingularUnsecuredEventTokenFactory : UnsecuredEventTokenFactory
    {
        // Monitoring infrastructure – create a monitor we can use for logging
        private readonly IMonitor monitor = new ConsoleMonitor();

        public SingularUnsecuredEventTokenFactory(string issuer, string eventSchemaIdentifier)
            : base(issuer)
        {
            // Start timing as early as possible in the ctor body
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(SingularUnsecuredEventTokenFactory)} constructor. Parameters: issuer={issuer}, eventSchemaIdentifier={eventSchemaIdentifier} ."));
            Exception capturedException = null;
            try
            {
                if (string.IsNullOrWhiteSpace(eventSchemaIdentifier))
                {
                    throw new ArgumentNullException(nameof(eventSchemaIdentifier));
                }

                this.EventSchemaIdentifier = eventSchemaIdentifier;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(SingularUnsecuredEventTokenFactory)} constructor. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        private string EventSchemaIdentifier
        {
            get;
            set;
        }

        public override IEventToken Create(IDictionary<string, object> events)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(Create)} method. Parameters: events.Count={events?.Count}."));
            Exception capturedException = null;
            try
            {
                IDictionary<string, object> tokenEvents = new Dictionary<string, object>(1);
                tokenEvents.Add(this.EventSchemaIdentifier, events);
                IEventToken result = new EventToken(this.Issuer, this.Header, tokenEvents);
                return result;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(Create)} method. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }
    }
}