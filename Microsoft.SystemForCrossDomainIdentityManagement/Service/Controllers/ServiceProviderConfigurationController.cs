// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Net;
    using System.Net.Http;
    using System.Web.Http;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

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

            // -------------------------------------------------------------------
            // BEGIN automatic instrumentation (added by code transformation)
            // -------------------------------------------------------------------
            Stopwatch executionTimer = Stopwatch.StartNew();
            bool exceptionOccurred = false;
            string exceptionDetail = null;

            if (this.TryGetMonitor(out IMonitor entryMonitor))
            {
                var entryNotification = InformationNotificationFactory.Instance.CreateNotification(
                    "Begin execution of ServiceProviderConfigurationController.Get().");
                entryMonitor.Inform(entryNotification);
            }
            // -------------------------------------------------------------------
            // END automatic instrumentation (entry)
            // -------------------------------------------------------------------

            try
            {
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
                exceptionOccurred = true;
                exceptionDetail = argumentException.ToString();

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
                exceptionOccurred = true;
                exceptionDetail = notImplementedException.ToString();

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
                exceptionOccurred = true;
                exceptionDetail = notSupportedException.ToString();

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
                exceptionOccurred = true;
                exceptionDetail = exception.ToString();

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
                executionTimer.Stop();

                if (this.TryGetMonitor(out IMonitor exitMonitor))
                {
                    string completionMessage =
                        $"Completed execution of ServiceProviderConfigurationController.Get(). Duration: {executionTimer.Elapsed}. ExceptionOccurred: {exceptionOccurred}.";
                    if (exceptionOccurred && !string.IsNullOrWhiteSpace(exceptionDetail))
                    {
                        completionMessage += $" Exception Detail: {exceptionDetail}";
                    }

                    var completionNotification = InformationNotificationFactory.Instance.CreateNotification(completionMessage);
                    exitMonitor.Inform(completionNotification);
                }
            }
        }
    }
}
