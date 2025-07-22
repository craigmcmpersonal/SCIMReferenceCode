//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Diagnostics;

    public abstract class SingularEventToken : EventTokenDecorator
    {
        // Static monitor instance so the class can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected SingularEventToken(IEventToken innerToken)
            : base(innerToken)
        {
            // Start logging
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(SingularEventToken)} constructor started",
                    $"innerToken events count: {innerToken?.Events?.Count}"));
            try
            {
                if (this.InnerToken.Events.Count != 1)
                {
                    throw new ArgumentException(SystemForCrossDomainIdentityManagementSchemasResources.ExceptionSingleEventExpected);
                }

                KeyValuePair<string, object> singleEvent = this.InnerToken.Events.Single();
                this.SchemaIdentifier = singleEvent.Key;
                this.Event = new ReadOnlyDictionary<string, object>((IDictionary<string, object>)singleEvent.Value);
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
                        $"{nameof(SingularEventToken)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        protected SingularEventToken(string serialized)
            : this(new EventToken(serialized))
        {
        }

        public IReadOnlyDictionary<string, object> Event
        {
            get;
            private set;
        }

        public string SchemaIdentifier
        {
            get;
            private set;
        }
    }
}