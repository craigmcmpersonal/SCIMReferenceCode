//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System.Runtime.Serialization;
    using System.Diagnostics;

    [DataContract]
    public sealed class Core2ServiceConfiguration : ServiceConfigurationBase
    {
        public Core2ServiceConfiguration(
            BulkRequestsFeature bulkRequestsSupport,
            bool supportsEntityTags,
            bool supportsFiltering,
            bool supportsPasswordChange,
            bool supportsPatching,
            bool supportsSorting)
        {
            // Begin logging for constructor
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Begin execution of Core2ServiceConfiguration constructor. Parameters: bulkRequestsSupport={bulkRequestsSupport}, supportsEntityTags={supportsEntityTags}, supportsFiltering={supportsFiltering}, supportsPasswordChange={supportsPasswordChange}, supportsPatching={supportsPatching}, supportsSorting={supportsSorting}."));
            Exception __exception = null;
            try
            {
                this.AddSchema(SchemaIdentifiers.Core2ServiceConfiguration);
                this.Metadata =
                    new Core2Metadata()
                    {
                        ResourceType = Types.ServiceProviderConfiguration
                    };

                this.BulkRequests = bulkRequestsSupport;
                this.EntityTags = new Feature(supportsEntityTags);
                this.Filtering = new Feature(supportsFiltering);
                this.PasswordChange = new Feature(supportsPasswordChange);
                this.Patching = new Feature(supportsPatching);
                this.Sorting = new Feature(supportsSorting);
            }
            catch (System.Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of Core2ServiceConfiguration constructor in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        [DataMember(Name = AttributeNames.Metadata)]
        public Core2Metadata Metadata
        {
            get;
            set;
        }
    }
}