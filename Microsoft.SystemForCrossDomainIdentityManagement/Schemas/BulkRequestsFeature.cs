//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Runtime.Serialization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.DependencyInjection;

    [DataContract]
    public sealed class BulkRequestsFeature : FeatureBase
    {
        private BulkRequestsFeature()
        {
        }

        public int ConcurrentOperations
        {
            get;
            private set;
        }

        [DataMember(Name = AttributeNames.MaximumOperations)]
        public int MaximumOperations
        {
            get;
            private set;
        }

        [DataMember(Name = AttributeNames.MaximumPayloadSize)]
        public int MaximumPayloadSize
        {
            get;
            private set;
        }

        public static BulkRequestsFeature CreateUnsupportedFeature()
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of CreateUnsupportedFeature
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

            // Emit entry log if monitor is available
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "BulkRequestsFeature.CreateUnsupportedFeature started",
                        correlationIdentifier,
                        null));
            }

            try
            {
                BulkRequestsFeature result =
                    new BulkRequestsFeature()
                    {
                        Supported = false
                    };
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
                            "BulkRequestsFeature.CreateUnsupportedFeature finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}