//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Diagnostics;

    [DataContract]
    public abstract class ServiceConfigurationBase : Schematized
    {
        [DataMember(Name = AttributeNames.AuthenticationSchemes)]
        private List<AuthenticationScheme> authenticationSchemes;
        private IReadOnlyCollection<AuthenticationScheme> authenticationSchemesWrapper;

        private object thisLock;

        protected ServiceConfigurationBase()
        {
            // Begin logging for constructor
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification("Begin execution of ServiceConfigurationBase constructor."));
            try
            {
                this.OnInitialization();
                this.OnInitialized();
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of ServiceConfigurationBase constructor in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        public IReadOnlyCollection<AuthenticationScheme> AuthenticationSchemes
        {
            get
            {
                return this.authenticationSchemesWrapper;
            }
        }

        [DataMember(Name = AttributeNames.Bulk)]
        public BulkRequestsFeature BulkRequests
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.Documentation)]
        public Uri DocumentationResource
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.EntityTag)]
        public Feature EntityTags
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.Filter)]
        public Feature Filtering
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.ChangePassword)]
        public Feature PasswordChange
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.Patch)]
        public Feature Patching
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.Sort)]
        public Feature Sorting
        {
            get;
            set;
        }

        public void AddAuthenticationScheme(AuthenticationScheme authenticationScheme)
        {
            // Begin logging for AddAuthenticationScheme
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of AddAuthenticationScheme with authenticationScheme={(authenticationScheme == null ? "null" : authenticationScheme.Name)}."));
            try
            {
                if (null == authenticationScheme)
                {
                    throw new ArgumentNullException(nameof(authenticationScheme));
                }

                if (string.IsNullOrWhiteSpace(authenticationScheme.Name))
                {
                    throw new ArgumentException(
                        SystemForCrossDomainIdentityManagementSchemasResources.ExceptionUnnamedAuthenticationScheme);
                }

                Func<bool> containsFunction =
                    new Func<bool>(
                            () =>
                                this
                                .authenticationSchemes
                                .Any(
                                    (AuthenticationScheme item) =>
                                        string.Equals(item.Name, authenticationScheme.Name, StringComparison.OrdinalIgnoreCase)));


                if (!containsFunction())
                {
                    lock (this.thisLock)
                    {
                        if (!containsFunction())
                        {
                            this.authenticationSchemes.Add(authenticationScheme);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of AddAuthenticationScheme in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            this.OnInitialized();
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            this.OnInitialization();
        }

        private void OnInitialization()
        {
            // Begin logging for OnInitialization
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification("Begin execution of OnInitialization."));
            try
            {
                this.thisLock = new object();
                this.authenticationSchemes = new List<AuthenticationScheme>();
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of OnInitialization in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        private void OnInitialized()
        {
            this.authenticationSchemesWrapper = this.authenticationSchemes.AsReadOnly();
        }
    }
}