// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;

    public sealed class RootController : ControllerTemplate<Resource>
    {
        public RootController(IProvider provider, IMonitor monitor)
            : base(provider, monitor)
        {
        }

        protected override IProviderAdapter<Resource> AdaptProvider(IProvider provider)
        {
            // -------------------------------------------------------------------
            // Logging: emit entry and exit notifications including duration
            // -------------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            bool exceptionOccurred = false;

            if (this.TryGetMonitor(out IMonitor monitor))
            {
                var entryNotification = InformationNotificationFactory.Instance.CreateNotification(
                    $"Starting {nameof(RootController)}.{nameof(AdaptProvider)} execution. Parameter 'provider' is {(provider == null ? "null" : provider.ToString())}.");
                monitor.Inform(entryNotification);
            }

            try
            {
                if (null == provider)
                {
                    throw new ArgumentNullException(nameof(provider));
                }

                IProviderAdapter<Resource> result = new RootProviderAdapter(provider);
                return result;
            }
            catch
            {
                exceptionOccurred = true;
                throw;
            }
            finally
            {
                stopwatch.Stop();

                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    var exitNotification = InformationNotificationFactory.Instance.CreateNotification(
                        $"Finished {nameof(RootController)}.{nameof(AdaptProvider)} execution. Duration: {stopwatch.Elapsed}. ExceptionOccurred: {exceptionOccurred}.");
                    monitor.Inform(exitNotification);
                }
            }
        }
    }
}