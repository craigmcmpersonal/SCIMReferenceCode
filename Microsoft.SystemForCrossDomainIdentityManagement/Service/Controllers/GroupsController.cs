// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Route(ServiceConstants.RouteGroups)]
    [Authorize]
    [ApiController]
    public sealed class GroupsController : ControllerTemplate<Core2Group>
    {
        public GroupsController(IProvider provider, IMonitor monitor)
            : base(provider, monitor)
        {
        }

        protected override IProviderAdapter<Core2Group> AdaptProvider(IProvider provider)
        {
            // Begin detailed instrumentation for method execution
            string correlationId = Guid.NewGuid().ToString();
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception capturedException = null;

            if (this.monitor != null)
            {
                this.monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "GroupsController.AdaptProvider started → provider is null? {0}",
                        correlationId,
                        ServiceNotificationIdentifiers.GroupsControllerAdaptProviderStarted,
                        provider == null));
            }

            try
            {
                if (null == provider)
                {
                    throw new ArgumentNullException(nameof(provider));
                }

                IProviderAdapter<Core2Group> result = new Core2GroupProviderAdapter(provider);
                return result;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                if (this.monitor != null)
                {
                    IExceptionNotification notification = ExceptionNotificationFactory.Instance.CreateNotification(
                        ex,
                        correlationId,
                        ServiceNotificationIdentifiers.GroupsControllerAdaptProviderException);
                    this.monitor.Report(notification);
                }
                throw;
            }
            finally
            {
                stopwatch.Stop();
                if (this.monitor != null)
                {
                    this.monitor.Inform(
                        InformationNotificationFactory.Instance.FormatNotification(
                            "GroupsController.AdaptProvider finished → duration {0} ms, exception? {1}",
                            correlationId,
                            ServiceNotificationIdentifiers.GroupsControllerAdaptProviderFinished,
                            stopwatch.Elapsed.TotalMilliseconds,
                            capturedException != null));
                }
            }
        }
    }
}