//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics; // Added for Stopwatch
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;

    public static class ProtocolConstants
    {
        public const string ContentType = "application/scim+json";
        public const string PathGroups = "Groups";
        public const string PathUsers = "Users";
        public const string PathBulk = "Bulk";
        public const string PathWebBatchInterface = SchemaConstants.PathInterface + "/batch";

        public readonly static Lazy<JsonSerializerSettings> JsonSettings =
            new Lazy<JsonSerializerSettings>(() => ProtocolConstants.InitializeSettings());

        // Static monitor instance so this class can log even when used outside DI
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private static JsonSerializerSettings InitializeSettings()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Emit entry log
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProtocolConstants)}.{nameof(InitializeSettings)} started", string.Empty));

            try
            {
                JsonSerializerSettings result = new JsonSerializerSettings();
                result.Error = delegate (object sender, ErrorEventArgs args) { args.ErrorContext.Handled = true; };
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                // Emit exception details
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                // Emit exit log with duration and exception info (if any)
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(ProtocolConstants)}.{nameof(InitializeSettings)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}