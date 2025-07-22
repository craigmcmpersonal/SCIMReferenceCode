//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Globalization;
    using System.Diagnostics;

    // Refer to https://en.wikipedia.org/wiki/Unix_time
    public class UnixTime : IUnixTime
    {
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public static readonly DateTime Epoch =
            new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public UnixTime(long epochTimestamp)
        {
            // Begin detailed logging for constructor execution
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(UnixTime)} constructor started", $"epochTimestamp: {epochTimestamp}"));
            try
            {
                this.EpochTimestamp = epochTimestamp;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(UnixTime)} constructor finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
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
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(UnixTime)}.{nameof(ToUniversalTime)} started", $"epochTimestamp: {this.EpochTimestamp}"));
            try
            {
                DateTime result = UnixTime.Epoch.AddSeconds(this.EpochTimestamp);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(UnixTime)}.{nameof(ToUniversalTime)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public long EpochTimestamp
        {
            get;
            private set;
        }

        public override string ToString()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(UnixTime)}.{nameof(ToString)} started", $"epochTimestamp: {this.EpochTimestamp}"));
            try
            {
                string result = this.EpochTimestamp.ToString(CultureInfo.InvariantCulture);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(UnixTime)}.{nameof(ToString)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}