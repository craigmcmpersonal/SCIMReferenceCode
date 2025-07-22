//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Runtime.Serialization;

    [DataContract]
    public abstract class Resource : Schematized
    {
        // Static monitor instance so the model can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        [DataMember(Name = AttributeNames.ExternalIdentifier, IsRequired = false, EmitDefaultValue = false)]
        public string ExternalIdentifier
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.Identifier)]
        public string Identifier
        {
            get;
            set;
        }

        public virtual bool TryGetIdentifier(Uri baseIdentifier, out Uri identifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            identifier = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{this.GetType().Name}.{nameof(TryGetIdentifier)} started",
                    $"baseIdentifier: {baseIdentifier}"));
            try
            {
                return false;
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
                        $"{this.GetType().Name}.{nameof(TryGetIdentifier)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual bool TryGetPathIdentifier(out Uri pathIdentifier)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            pathIdentifier = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{this.GetType().Name}.{nameof(TryGetPathIdentifier)} started",
                    string.Empty));
            try
            {
                return false;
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
                        $"{this.GetType().Name}.{nameof(TryGetPathIdentifier)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}