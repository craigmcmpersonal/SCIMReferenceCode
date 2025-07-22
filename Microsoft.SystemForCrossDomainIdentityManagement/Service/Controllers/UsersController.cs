// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route(ServiceConstants.RouteUsers)]
    [Authorize]
    [ApiController]
    public sealed class UsersController : ControllerTemplate<Core2EnterpriseUser>
    {
        public UsersController(IProvider provider, IMonitor monitor)
            : base(provider, monitor)
        {
            // Emit entry/exit logs for constructor execution
            Stopwatch stopwatch = null;
            try
            {
                if (monitor != null)
                {
                    stopwatch = Stopwatch.StartNew();
                    IInformationNotification startNotification =
                        InformationNotificationFactory.Instance.CreateNotification(
                            $"Starting construction of {nameof(UsersController)}.");
                    monitor.Inform(startNotification);
                }
            }
            catch
            {
                // Swallow; constructor should not throw due to logging issues
            }
            finally
            {
                if (monitor != null && stopwatch != null)
                {
                    stopwatch.Stop();
                    IInformationNotification endNotification =
                        InformationNotificationFactory.Instance.CreateNotification(
                            $"Finished construction of {nameof(UsersController)} in {stopwatch.Elapsed}.");
                    monitor.Inform(endNotification);
                }
            }
        }

        protected override IProviderAdapter<Core2EnterpriseUser> AdaptProvider(IProvider provider)
        {
            Stopwatch stopwatch = null;
            Exception capturedException = null;

            if (this.monitor != null)
            {
                stopwatch = Stopwatch.StartNew();
                IInformationNotification startNotification =
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Entering {nameof(UsersController)}.{nameof(AdaptProvider)} with provider type '{provider?.GetType()?.FullName ?? "null"}'.");
                this.monitor.Inform(startNotification);
            }

            try
            {
                if (null == provider)
                {
                    throw new ArgumentNullException(nameof(provider));
                }

                IProviderAdapter<Core2EnterpriseUser> result = new Core2EnterpriseUserProviderAdapter(provider);
                return result;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                throw;
            }
            finally
            {
                if (this.monitor != null && stopwatch != null)
                {
                    stopwatch.Stop();
                    string completionMessage = capturedException == null ?
                        $"Successfully exited {nameof(UsersController)}.{nameof(AdaptProvider)} in {stopwatch.Elapsed}." :
                        $"Exited {nameof(UsersController)}.{nameof(AdaptProvider)} after {stopwatch.Elapsed} due to exception: {capturedException}";
                    IInformationNotification endNotification =
                        InformationNotificationFactory.Instance.CreateNotification(completionMessage);
                    this.monitor.Inform(endNotification);
                }
            }
        }
    }
}