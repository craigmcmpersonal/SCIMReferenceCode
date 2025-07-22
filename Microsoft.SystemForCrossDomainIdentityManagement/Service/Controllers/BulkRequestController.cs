//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Web.Http;

    [Route(ServiceConstants.RouteBulk)]
    [Authorize]
    [ApiController]
    public sealed class BulkRequestController : ControllerTemplate
    {
        public BulkRequestController(IProvider provider, IMonitor monitor)
            : base(provider, monitor)
        {
        }

        public async Task<BulkResponse2> Post([FromBody] BulkRequest2 bulkRequest)
        {
            string correlationIdentifier = null;
            // Start timing the operation for detailed exit logging
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Emit entry log with parameter values
            if (this.TryGetMonitor(out IMonitor entryMonitor))
            {
                string entryMessage =
                    $"Entering BulkRequestController.Post. BulkRequest null?: {bulkRequest == null}. Operations count: {bulkRequest?.Operations?.Count}";
                IInformationNotification entryNotification =
                    InformationNotificationFactory.Instance.CreateNotification(entryMessage);
                entryMonitor.Inform(entryNotification);
            }

            try
            {
                HttpRequestMessage request = this.ConvertRequest();
                if (null == bulkRequest)
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }

                if (!request.TryGetRequestIdentifier(out correlationIdentifier))
                {
                    throw new HttpResponseException(HttpStatusCode.InternalServerError);
                }

                IProvider provider = this.provider;
                if (null == provider)
                {
                    throw new HttpResponseException(HttpStatusCode.InternalServerError);
                }

                IReadOnlyCollection<IExtension> extensions = provider.ReadExtensions();
                IRequest<BulkRequest2> request2 = new BulkRequest(request, bulkRequest, correlationIdentifier, extensions);
                BulkResponse2 result = await provider.ProcessAsync(request2).ConfigureAwait(false);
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
                            ServiceNotificationIdentifiers.BulkRequest2ControllerPostArgumentException);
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
                            ServiceNotificationIdentifiers.BulkRequest2ControllerPostNotImplementedException);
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
                            ServiceNotificationIdentifiers.BulkRequest2ControllerPostNotSupportedException);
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
                            ServiceNotificationIdentifiers.BulkRequest2ControllerPostException);
                    monitor.Report(notification);
                }

                throw;
            }
            finally
            {
                stopwatch.Stop();
                if (this.TryGetMonitor(out IMonitor exitMonitor))
                {
                    string exitMessage = caughtException == null
                        ? $"Completed BulkRequestController.Post successfully in {stopwatch.Elapsed.TotalMilliseconds} ms."
                        : $"Completed BulkRequestController.Post with exception {caughtException.GetType().Name} in {stopwatch.Elapsed.TotalMilliseconds} ms.";

                    IInformationNotification exitNotification =
                        InformationNotificationFactory.Instance.CreateNotification(exitMessage);
                    exitMonitor.Inform(exitNotification);
                }
            }
        }
    }
}
