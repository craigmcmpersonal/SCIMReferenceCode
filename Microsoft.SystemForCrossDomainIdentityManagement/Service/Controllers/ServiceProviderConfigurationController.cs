// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Web.Http;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Diagnostics;

    [Route(ServiceConstants.RouteServiceConfiguration)]
    [Authorize]
    [ApiController]
    public sealed class ServiceProviderConfigurationController : ControllerTemplate
    {
        public ServiceProviderConfigurationController(IProvider provider, IMonitor monitor)
            : base(provider, monitor)
        {
        }

        public ServiceConfigurationBase Get()
        {
            string correlationIdentifier = null;
            string localCorrelationIdentifier = Guid.NewGuid().ToString();
            Stopwatch stopwatch = null;
            Exception caughtException = null;

            // Emit start log
            if (this.TryGetMonitor(out IMonitor startMonitor))
            {
                IInformationNotification startNotification =
                    InformationNotificationFactory.Instance.FormatNotification(
                        "ServiceProviderConfigurationController.Get started",
                        localCorrelationIdentifier,
                        ServiceNotificationIdentifiers.ServiceProviderConfigurationControllerGetArgumentException + 1);
                startMonitor.Inform(startNotification);
            }

            try
            {
                stopwatch = Stopwatch.StartNew();

                HttpRequestMessage request = this.ConvertRequest();
                if (!request.TryGetRequestIdentifier(out correlationIdentifier))
                {
                    throw new HttpResponseException(HttpStatusCode.InternalServerError);
                }

                IProvider provider = this.provider;
                if (null == provider)
                {
                    throw new HttpResponseException(HttpStatusCode.InternalServerError);
                }

                ServiceConfigurationBase result = provider.Configuration;
                return result;
            }
            catch (ArgumentException argumentException)
            {
                caughtException = argumentException;
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            argumentException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ServiceProviderConfigurationControllerGetArgumentException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.BadRequest);
            }
            catch (NotImplementedException notImplementedException)
            {
                caughtException = notImplementedException;
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notImplementedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ServiceProviderConfigurationControllerGetNotImplementedException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.NotImplemented);
            }
            catch (NotSupportedException notSupportedException)
            {
                caughtException = notSupportedException;
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notSupportedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ServiceProviderConfigurationControllerGetNotSupportedException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.NotImplemented);
            }
            catch (Exception exception)
            {
                caughtException = exception;
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            exception,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ServiceProviderConfigurationControllerGetException);
                    monitor.Report(notification);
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
                            "ServiceProviderConfigurationController.Get finished in {0} ms. Exception: {1}",
                            localCorrelationIdentifier,
                            ServiceNotificationIdentifiers.ServiceProviderConfigurationControllerGetArgumentException + 2,
                            stopwatch != null ? stopwatch.Elapsed.TotalMilliseconds.ToString() : "N/A",
                            caughtException == null ? "None" : caughtException.GetType().FullName + ": " + caughtException.Message);
                    finishMonitor.Inform(finishNotification);
                }
            }
        }
    }
}
