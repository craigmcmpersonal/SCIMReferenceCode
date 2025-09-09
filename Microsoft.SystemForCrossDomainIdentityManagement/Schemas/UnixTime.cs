//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Globalization;
    using System.Diagnostics; // Added for timing
    using Microsoft.Extensions.DependencyInjection; // Resolve IMonitor
    using Microsoft.AspNetCore.Http; // IHttpContextAccessor

    // Refer to https://en.wikipedia.org/wiki/Unix_time
    public class UnixTime : IUnixTime
    {
        public static readonly DateTime Epoch =
            new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public UnixTime(long epochTimestamp)
        {
            this.EpochTimestamp = epochTimestamp;
        }

        public UnixTime(int epochTimestamp)
            : this(Convert.ToInt64(epochTimestamp))
        {
        }

        public UnixTime(double epochTimestamp)
            : this(Convert.ToInt64(epochTimestamp))
        {
        }

        public UnixTime(TimeSpan sinceEpoch)
            : this(sinceEpoch.TotalSeconds)
        {
        }

        public UnixTime(DateTime dateTime)
            : this(dateTime.ToUniversalTime().Subtract(UnixTime.Epoch))
        {
        }

        public DateTime ToUniversalTime()
        {
            // -------------------------------------------------------------
            // Detailed logging injected at entry/exit of ToUniversalTime
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve IMonitor lazily; ignore failures so that
            // logging issues do not break business logic.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            // Emit entry log if monitor available
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "UnixTime.ToUniversalTime started – epoch timestamp = {0}",
                        correlationIdentifier,
                        null,
                        this.EpochTimestamp));
            }

            try
            {
                DateTime result = UnixTime.Epoch.AddSeconds(this.EpochTimestamp);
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
                            "UnixTime.ToUniversalTime finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        public long EpochTimestamp
        {
            get;
            private set;
        }

        public override string ToString()
        {
            string result = this.EpochTimestamp.ToString(CultureInfo.InvariantCulture);
            return result;
        }
    }
}