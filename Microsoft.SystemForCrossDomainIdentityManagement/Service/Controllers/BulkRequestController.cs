//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Web.Http;
    using System.Diagnostics; // Added for Stopwatch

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
            // Correlation identifier will be updated once the request identifier is retrieved, but we want a value now for entry logging
            string correlationIdentifier = Guid.NewGuid().ToString();
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception capturedException = null;

            // Entry log – the operation is about to start
            if (this.TryGetMonitor(out IMonitor entryMonitor))
            {
                IInformationNotification startNotification =
                    InformationNotificationFactory.Instance.FormatNotification(
                        "BulkRequestController.Post started. Preparing to process a bulk request.",
                        correlationIdentifier,
                        ServiceNotificationIdentifiers.BulkRequest2ControllerPostException + 1);
                entryMonitor.Inform(startNotification);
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
                capturedException = argumentException;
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
                capturedException = notImplementedException;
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
                capturedException = notSupportedException;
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
                capturedException = exception;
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
                    string message;
                    if (null == capturedException)
                    {
                        message = "BulkRequestController.Post completed successfully. Duration (ms)={0}";
                    }
                    else
                    {
                        message = "BulkRequestController.Post finished with an exception. Duration (ms)={0} ExceptionType={1}";
                    }

                    IInformationNotification completionNotification =
                        (null == capturedException)
                        ? InformationNotificationFactory.Instance.FormatNotification(
                            message,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.BulkRequest2ControllerPostException + 2,
                            stopwatch.Elapsed.TotalMilliseconds)
                        : InformationNotificationFactory.Instance.FormatNotification(
                            message,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.BulkRequest2ControllerPostException + 2,
                            stopwatch.Elapsed.TotalMilliseconds,
                            capturedException.GetType().FullName);

                    exitMonitor.Inform(completionNotification);
                }
            }
        }
    }
}
