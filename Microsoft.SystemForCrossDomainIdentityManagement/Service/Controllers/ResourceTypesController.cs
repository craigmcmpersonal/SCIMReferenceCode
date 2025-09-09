// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Web.Http;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Diagnostics;

    [Route(ServiceConstants.RouteResourceTypes)]
    [Authorize]
    [ApiController]
    public sealed class ResourceTypesController : ControllerTemplate
    {
        public ResourceTypesController(IProvider provider, IMonitor monitor)
            : base(provider, monitor)
        {
        }

        public QueryResponseBase Get()
        {
            // Begin timing
            Stopwatch stopwatch = Stopwatch.StartNew();
            string correlationIdentifier = Guid.NewGuid().ToString();
            bool exceptionOccurred = false;
            Exception capturedException = null;

            // Emit start log
            if (this.TryGetMonitor(out IMonitor startMonitor))
            {
                IInformationNotification startNotification =
                    InformationNotificationFactory.Instance.FormatNotification(
                        "ResourceTypesController.Get started. Will return resource types.",
                        correlationIdentifier,
                        ServiceNotificationIdentifiers.ResourceTypesControllerGetArgumentException + 1); // unique id
                startMonitor.Inform(startNotification);
            }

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

                IReadOnlyCollection<Resource> resources = provider.ResourceTypes;
                QueryResponseBase result = new QueryResponse(resources);

                result.TotalResults =
                    result.ItemsPerPage =
                        resources.Count;
                result.StartIndex = 1;
                return result;

            }
            catch (ArgumentException argumentException)
            {
                exceptionOccurred = true;
                capturedException = argumentException;
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            argumentException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ResourceTypesControllerGetArgumentException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.BadRequest);
            }
            catch (NotImplementedException notImplementedException)
            {
                exceptionOccurred = true;
                capturedException = notImplementedException;
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notImplementedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ResourceTypesControllerGetNotImplementedException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.NotImplemented);
            }
            catch (NotSupportedException notSupportedException)
            {
                exceptionOccurred = true;
                capturedException = notSupportedException;
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                       ExceptionNotificationFactory.Instance.CreateNotification(
                           notSupportedException,
                           correlationIdentifier,
                           ServiceNotificationIdentifiers.ResourceTypesControllerGetNotSupportedException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.NotImplemented);
            }
            catch (Exception exception)
            {
                exceptionOccurred = true;
                capturedException = exception;
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                       ExceptionNotificationFactory.Instance.CreateNotification(
                           exception,
                           correlationIdentifier,
                           ServiceNotificationIdentifiers.ResourceTypesControllerGetException);
                    monitor.Report(notification);
                }

                throw;
            }
            finally
            {
                stopwatch.Stop();
                if (this.TryGetMonitor(out IMonitor endMonitor))
                {
                    string exceptionDetail = exceptionOccurred && null != capturedException ? capturedException.GetType().FullName + ": " + capturedException.Message : "None";
                    IInformationNotification endNotification =
                        InformationNotificationFactory.Instance.FormatNotification(
                            "ResourceTypesController.Get finished. Duration={0}ms. ExceptionOccurred={1}. Details={2}",
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ResourceTypesControllerGetArgumentException + 2, // unique id
                            stopwatch.Elapsed.TotalMilliseconds,
                            exceptionOccurred,
                            exceptionDetail);
                    endMonitor.Inform(endNotification);
                }
            }
        }
    }
}