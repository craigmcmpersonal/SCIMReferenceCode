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
            // Detailed entry/exit logging added
            string localCorrelationIdentifier = Guid.NewGuid().ToString();
            Stopwatch stopwatch = null;
            Exception caughtException = null;

            // Emit start log
            if (this.TryGetMonitor(out IMonitor startMonitor))
            {
                IInformationNotification startNotification =
                    InformationNotificationFactory.Instance.FormatNotification(
                        "RootController.AdaptProvider started",
                        localCorrelationIdentifier,
                        ServiceNotificationIdentifiers.RootControllerAdaptProviderStarted);
                startMonitor.Inform(startNotification);
            }

            try
            {
                stopwatch = Stopwatch.StartNew();

                if (null == provider)
                {
                    throw new ArgumentNullException(nameof(provider));
                }

                IProviderAdapter<Resource> result = new RootProviderAdapter(provider);
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                if (this.TryGetMonitor(out IMonitor errorMonitor))
                {
                    IExceptionNotification exceptionNotification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            ex,
                            localCorrelationIdentifier,
                            ServiceNotificationIdentifiers.RootControllerAdaptProviderException);
                    errorMonitor.Report(exceptionNotification);
                }

                throw;
            }
            finally
            {
                if (stopwatch != null)
                {
                    stopwatch.Stop();
                }

                if (this.TryGetMonitor(out IMonitor finishMonitor))
                {
                    IInformationNotification finishNotification =
                        InformationNotificationFactory.Instance.FormatNotification(
                            "RootController.AdaptProvider finished in {0} ms. Exception: {1}",
                            localCorrelationIdentifier,
                            ServiceNotificationIdentifiers.RootControllerAdaptProviderFinished,
                            stopwatch != null ? stopwatch.Elapsed.TotalMilliseconds.ToString() : "N/A",
                            null == caughtException ? "None" : caughtException.GetType().FullName + ": " + caughtException.Message);
                    finishMonitor.Inform(finishNotification);
                }
            }
        }
    }
}