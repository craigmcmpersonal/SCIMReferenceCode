// ------------------------------------------------------------
//  Copyright (c) Microsoft Corporation.  All rights reserved.
// ------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Configuration;
    using System.Diagnostics;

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

        // Static monitor instance so this class can log even outside DI
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private SystemForCrossDomainIdentityManagementConfigurationSection()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{this.GetType().Name} constructor started",
                    string.Empty));
            try
            {
                // No initialization logic in the original constructor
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
                        $"{this.GetType().Name} constructor finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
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
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(Initialize)} started",
                    string.Empty));
            try
            {
                ISystemForCrossDomainIdentityManagementConfiguration result =
                    SystemForCrossDomainIdentityManagementConfigurationSection.Factory.Value.Create(
                        SystemForCrossDomainIdentityManagementConfigurationSection.DefaultConfiguration,
                        out ConfigurationErrorsException errors);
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
                        $"{nameof(Initialize)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}
