// ------------------------------------------------------------
//  Copyright (c) Microsoft Corporation.  All rights reserved.
// ------------------------------------------------------------

using System;
using System.Configuration;
using System.Diagnostics; // Added for precise timing
using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

namespace Microsoft.SCIM
{
    using System;
    using System.Configuration;

    internal class SystemForCrossDomainIdentityManagementConfigurationSection :
        ConfigurationSection, ISystemForCrossDomainIdentityManagementConfiguration
    {
        private const string DefaultValueAcceptLargeObjects = "false";

        private const string NameSection = "scimProtocol";

        private const string PropertyNameAcceptLargeObjects = "acceptLargeObjects";

        private static readonly bool DefaultAcceptLargeObjects =
            bool.Parse(SystemForCrossDomainIdentityManagementConfigurationSection.DefaultValueAcceptLargeObjects);

        private static readonly Lazy<SystemForCrossDomainIdentityManagementConfigurationSection> DefaultConfiguration =
            new Lazy<SystemForCrossDomainIdentityManagementConfigurationSection>(
                () =>
                    new SystemForCrossDomainIdentityManagementConfigurationSection());

        private static readonly Lazy<ConfigurationFactory<SystemForCrossDomainIdentityManagementConfigurationSection, ConfigurationErrorsException>> Factory =
            new Lazy<ConfigurationFactory<SystemForCrossDomainIdentityManagementConfigurationSection, ConfigurationErrorsException>>(
                () =>
                    new ConfigurationSectionFactory<SystemForCrossDomainIdentityManagementConfigurationSection>(
                        SystemForCrossDomainIdentityManagementConfigurationSection.NameSection));

        private static readonly Lazy<ISystemForCrossDomainIdentityManagementConfiguration> Singleton =
            new Lazy<ISystemForCrossDomainIdentityManagementConfiguration>(
                () =>
                    SystemForCrossDomainIdentityManagementConfigurationSection.Initialize());

        private SystemForCrossDomainIdentityManagementConfigurationSection()
        {
        }

        public static ISystemForCrossDomainIdentityManagementConfiguration Instance
        {
            get
            {
                return SystemForCrossDomainIdentityManagementConfigurationSection.Singleton.Value;
            }
        }

        public bool AcceptLargeObjects
        {
            get
            {
                if (!bool.TryParse(this.AcceptLargeObjectsValue, out bool result))
                {
                    result = SystemForCrossDomainIdentityManagementConfigurationSection.DefaultAcceptLargeObjects;
                }

                return result;
            }
        }

        [ConfigurationProperty(
            SystemForCrossDomainIdentityManagementConfigurationSection.PropertyNameAcceptLargeObjects,
            DefaultValue = SystemForCrossDomainIdentityManagementConfigurationSection.DefaultValueAcceptLargeObjects,
            IsRequired = false)]
        private string AcceptLargeObjectsValue
        {
            get
            {
                return (string)base[SystemForCrossDomainIdentityManagementConfigurationSection.PropertyNameAcceptLargeObjects];
            }
        }

        private static ISystemForCrossDomainIdentityManagementConfiguration Initialize()
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of Initialize
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is ignored so
            // that logging infrastructure issues don't affect business logic.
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
                        "SystemForCrossDomainIdentityManagementConfigurationSection.Initialize started",
                        correlationIdentifier,
                        null));
            }

            ISystemForCrossDomainIdentityManagementConfiguration result = null;
            try
            {
                result =
                    SystemForCrossDomainIdentityManagementConfigurationSection.Factory.Value.Create(
                        SystemForCrossDomainIdentityManagementConfigurationSection.DefaultConfiguration,
                        out ConfigurationErrorsException errors);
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
                            "SystemForCrossDomainIdentityManagementConfigurationSection.Initialize finished – duration {0} ms, exception: {1}",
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
