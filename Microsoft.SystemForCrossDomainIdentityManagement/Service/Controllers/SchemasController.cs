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

    [Route(ServiceConstants.RouteSchemas)]
    [Authorize]
    [ApiController]
    public sealed class SchemasController : ControllerTemplate
    {
        public SchemasController(IProvider provider, IMonitor monitor)
            : base(provider, monitor)
        {
        }

        public QueryResponseBase Get()
        {
            string correlationIdentifier = null;
            string localCorrelationIdentifier = Guid.NewGuid().ToString();
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Emit start log
            if (this.TryGetMonitor(out IMonitor startMonitor))
            {
                IInformationNotification startNotification =
                    InformationNotificationFactory.Instance.FormatNotification(
                        "SchemasController.Get started – retrieving schema collection",
                        localCorrelationIdentifier,
                        ServiceNotificationIdentifiers.SchemasControllerGetArgumentException + 1);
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

                IReadOnlyCollection<Resource> resources = provider.Schema;
                QueryResponseBase result = new QueryResponse(resources);
                
                result.TotalResults =
                    result.ItemsPerPage =
                        resources.Count;
                result.StartIndex = 1;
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
                            ServiceNotificationIdentifiers.SchemasControllerGetArgumentException);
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
                            ServiceNotificationIdentifiers.SchemasControllerGetNotImplementedException);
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
                            ServiceNotificationIdentifiers.SchemasControllerGetNotSupportedException);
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
                            ServiceNotificationIdentifiers.SchemasControllerGetException);
                    monitor.Report(notification);
                }

                throw;
            }
            finally
            {
                stopwatch.Stop();

                if (this.TryGetMonitor(out IMonitor finishMonitor))
                {
                    string exceptionDetails = null == caughtException ? "None" : caughtException.GetType().FullName + ": " + caughtException.Message;
                    IInformationNotification finishNotification =
                        InformationNotificationFactory.Instance.FormatNotification(
                            "SchemasController.Get finished in {0} ms. Exception: {1}",
                            localCorrelationIdentifier,
                            ServiceNotificationIdentifiers.SchemasControllerGetArgumentException + 2,
                            stopwatch.Elapsed.TotalMilliseconds.ToString(),
                            exceptionDetails);
                    finishMonitor.Inform(finishNotification);
                }
            }
        }
    }
}