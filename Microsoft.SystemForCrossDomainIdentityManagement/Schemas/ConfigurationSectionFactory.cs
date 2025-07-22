//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Configuration;
    using System.Diagnostics;

    public class ConfigurationSectionFactory<TConfiguration> :
        ConfigurationFactory<TConfiguration, ConfigurationErrorsException>
        where TConfiguration : ConfigurationSection
    {
        // Static monitor instance so this non-DI class can still emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public ConfigurationSectionFactory(string sectionName)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ConfigurationSectionFactory<TConfiguration>)} constructor started",
                    $"parameter sectionName: {sectionName ?? "<null>"}"));
            try
            {
                if (string.IsNullOrEmpty(sectionName))
                {
                    throw new ArgumentNullException(nameof(sectionName));
                }

                this.SectionName = sectionName;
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
                        $"{nameof(ConfigurationSectionFactory<TConfiguration>)} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private string SectionName
        {
            get;
            set;
        }

        public override TConfiguration Create(
            Lazy<TConfiguration> defaultConfiguration,
            out ConfigurationErrorsException errors)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ConfigurationSectionFactory<TConfiguration>)}.{nameof(Create)} started",
                    $"parameter defaultConfiguration is null: {defaultConfiguration == null}, sectionName: {this.SectionName}"));
            try
            {
                errors = null;

                if (null == defaultConfiguration)
                {
                    throw new ArgumentNullException(nameof(defaultConfiguration));
                }

                TConfiguration result = null;
                try
                {
                    result = (TConfiguration)ConfigurationManager.GetSection(this.SectionName);
                }
                catch (ConfigurationErrorsException exception)
                {
                    errors = exception;
                }

                if (null == result)
                {
                    result = defaultConfiguration.Value;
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
                        $"{nameof(ConfigurationSectionFactory<TConfiguration>)}.{nameof(Create)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}
