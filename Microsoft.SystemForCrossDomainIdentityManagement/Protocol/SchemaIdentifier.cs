//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;

    public class SchemaIdentifier : ISchemaIdentifier
    {
        // Static monitor instance so this non-DI class can still emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public SchemaIdentifier(string value)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(SchemaIdentifier)} constructor started",
                    $"parameters: value={value}"));
            try
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(nameof(value));
                }

                this.Value = value;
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
                        $"{nameof(SchemaIdentifier)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public string Value
        {
            get;
            private set;
        }

        public string FindPath()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(FindPath)} started",
                    $"current Value={this.Value}"));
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
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(FindPath)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public bool TryFindPath(out string path)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(TryFindPath)} started",
                    $"initializing path output parameter"));
            try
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
                        $"{nameof(TryFindPath)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}, final path: {path ?? "null"}"));
            }
        }
    }
}