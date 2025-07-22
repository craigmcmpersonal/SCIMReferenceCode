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
            // Prepare monitoring and performance tracking
            IMonitor localMonitor = null;
            Stopwatch stopwatch = null;
            bool exceptionThrown = false;

            if (this.TryGetMonitor(out localMonitor) && localMonitor != null)
            {
                var entryNotification = InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(GroupsController)}.{nameof(AdaptProvider)}. Parameter provider is {(provider == null ? "null" : provider.ToString())}.");
                localMonitor.Inform(entryNotification);
                stopwatch = Stopwatch.StartNew();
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
                exceptionThrown = true;
                if (localMonitor == null && this.TryGetMonitor(out localMonitor) && localMonitor == null)
                {
                    // nothing to do, monitor is unavailable
                }

                if (localMonitor != null)
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            ex,
                            correlationIdentifier: null,
                            identifier: "GroupsControllerAdaptProviderException");
                    localMonitor.Report(notification);
                }

                throw;
            }
            finally
            {
                if (stopwatch != null)
                {
                    stopwatch.Stop();
                    if (localMonitor == null && this.TryGetMonitor(out localMonitor) && localMonitor == null)
                    {
                        // still unavailable
                    }

                    if (localMonitor != null)
                    {
                        var exitNotification = InformationNotificationFactory.Instance.CreateNotification(
                            $"Exiting {nameof(GroupsController)}.{nameof(AdaptProvider)} after {stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionThrown: {exceptionThrown}.");
                        localMonitor.Inform(exitNotification);
                    }
                }
            }
        }
    }
}