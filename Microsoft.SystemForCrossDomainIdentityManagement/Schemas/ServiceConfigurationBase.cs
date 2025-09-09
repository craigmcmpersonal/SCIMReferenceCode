//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    [DataContract]
    public abstract class ServiceConfigurationBase : Schematized
    {
        [DataMember(Name = AttributeNames.AuthenticationSchemes)]
        private List<AuthenticationScheme> authenticationSchemes;
        private IReadOnlyCollection<AuthenticationScheme> authenticationSchemesWrapper;

        private object thisLock;

        protected ServiceConfigurationBase()
        {
            this.OnInitialization();
            this.OnInitialized();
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
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of AddAuthenticationScheme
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
                        "ServiceConfigurationBase.AddAuthenticationScheme started – authenticationScheme name = {0}",
                        correlationIdentifier,
                        null,
                        authenticationScheme == null ? "null" : authenticationScheme.Name));
            }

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
                            "ServiceConfigurationBase.AddAuthenticationScheme finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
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
            this.thisLock = new object();
            this.authenticationSchemes = new List<AuthenticationScheme>();
        }

        private void OnInitialized()
        {
            this.authenticationSchemesWrapper = this.authenticationSchemes.AsReadOnly();
        }
    }
}