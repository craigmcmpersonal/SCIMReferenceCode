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
    using Microsoft.SCIM; // Added for OperationLogger
    using System.Diagnostics; // Added for Stopwatch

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
            Exception caughtException = null;
            var stopwatch = Stopwatch.StartNew();
            OperationLogger.Log($"SchemasController.Get – Start executing. No parameters. Returns all schemas for the service.");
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
                OperationLogger.Log($"SchemasController.Get – Finished executing. Duration: {stopwatch.Elapsed.TotalMilliseconds} ms. Exception occurred: {(caughtException != null ? "Yes" : "No")}. Exception details: {(caughtException != null ? caughtException.ToString() : "None")}");
            }
        }
    }
}
