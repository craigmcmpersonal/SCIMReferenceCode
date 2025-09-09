//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Configuration;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor

    public class ConfigurationSectionFactory<TConfiguration> :
        ConfigurationFactory<TConfiguration, ConfigurationErrorsException>
        where TConfiguration : ConfigurationSection
    {
        public ConfigurationSectionFactory(string sectionName)
        {
            if (string.IsNullOrEmpty(sectionName))
            {
                throw new ArgumentNullException(nameof(sectionName));
            }

            this.SectionName = sectionName;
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
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of Create
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            errors = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is ignored so
            // that logging infrastructure issues don't affect business logic.
            IMonitor monitor = null;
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
                        "ConfigurationSectionFactory.Create started – section name = {0}",
                        correlationIdentifier,
                        null,
                        this.SectionName));
            }

            TConfiguration result = null;
            try
            {
                if (null == defaultConfiguration)
                {
                    throw new ArgumentNullException(nameof(defaultConfiguration));
                }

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
                            "ConfigurationSectionFactory.Create finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }

            return result;
        }
    }
}
