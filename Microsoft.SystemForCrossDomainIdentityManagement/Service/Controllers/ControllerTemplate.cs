// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Web.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.WebApiCompatShim;
    using System.Diagnostics; // Added for high-resolution timing

    public abstract class ControllerTemplate : ControllerBase
    {
        internal const string AttributeValueIdentifier = "{identifier}";
        private const string HeaderKeyContentType = "Content-Type";
        private const string HeaderKeyLocation = "Location";

        internal readonly IMonitor monitor;
        internal readonly IProvider provider;

        internal ControllerTemplate(IProvider provider, IMonitor monitor)
        {
            this.monitor = monitor;
            this.provider = provider;
        }

        protected virtual void ConfigureResponse(Resource resource)
        {
            // --- Entry logging and timing setup ---
            Stopwatch _sw = null;
            bool _exceptionOccurred = false;
            string _exceptionDetails = string.Empty;
            if (this.monitor != null)
            {
                var _start = InformationNotificationFactory.Instance.CreateNotification($"Starting ConfigureResponse for resource type {resource?.GetType().Name}.");
                this.monitor.Inform(_start);
            }
            _sw = Stopwatch.StartNew();
            // --------------------------------------

            try
            {
                this.Response.ContentType = ProtocolConstants.ContentType;
                this.Response.StatusCode = (int)HttpStatusCode.Created;

                if (null == this.Response.Headers)
                {
                    return;
                }

                if (!this.Response.Headers.ContainsKey(ControllerTemplate.HeaderKeyContentType))
                {
                    this.Response.Headers.Add(ControllerTemplate.HeaderKeyContentType, ProtocolConstants.ContentType);
                }

                Uri baseResourceIdentifier = this.ConvertRequest().GetBaseResourceIdentifier();
                Uri resourceIdentifier = resource.GetResourceIdentifier(baseResourceIdentifier);
                string resourceLocation = resourceIdentifier.AbsoluteUri;
                if (!this.Response.Headers.ContainsKey(ControllerTemplate.HeaderKeyLocation))
                {
                    this.Response.Headers.Add(ControllerTemplate.HeaderKeyLocation, resourceLocation);
                }
            }
            catch (Exception ex)
            {
                _exceptionOccurred = true;
                _exceptionDetails = ex.ToString();
                throw;
            }
            finally
            {
                _sw?.Stop();
                if (this.monitor != null)
                {
                    string _msg = _exceptionOccurred ?
                        $"Finished ConfigureResponse with ERROR in {_sw?.Elapsed.TotalMilliseconds} ms. Details: {_exceptionDetails}" :
                        $"Finished ConfigureResponse successfully in {_sw?.Elapsed.TotalMilliseconds} ms.";
                    var _end = InformationNotificationFactory.Instance.CreateNotification(_msg);
                    this.monitor.Inform(_end);
                }
            }
        }

        protected HttpRequestMessage ConvertRequest()
        {
            // --- Entry logging and timing setup ---
            Stopwatch _sw = null;
            bool _exceptionOccurred = false;
            string _exceptionDetails = string.Empty;
            if (this.monitor != null)
            {
                var _start = InformationNotificationFactory.Instance.CreateNotification("Starting ConvertRequest.");
                this.monitor.Inform(_start);
            }
            _sw = Stopwatch.StartNew();
            // --------------------------------------

            try
            {
                HttpRequestMessageFeature hreqmf = new HttpRequestMessageFeature(this.HttpContext);
                HttpRequestMessage result = hreqmf.HttpRequestMessage;
                return result;
            }
            catch (Exception ex)
            {
                _exceptionOccurred = true;
                _exceptionDetails = ex.ToString();
                throw;
            }
            finally
            {
                _sw?.Stop();
                if (this.monitor != null)
                {
                    string _msg = _exceptionOccurred ?
                        $"Finished ConvertRequest with ERROR in {_sw?.Elapsed.TotalMilliseconds} ms. Details: {_exceptionDetails}" :
                        $"Finished ConvertRequest successfully in {_sw?.Elapsed.TotalMilliseconds} ms.";
                    var _end = InformationNotificationFactory.Instance.CreateNotification(_msg);
                    this.monitor.Inform(_end);
                }
            }
        }

        protected ObjectResult ScimError(HttpStatusCode httpStatusCode, string message)
        {
            return StatusCode((int)httpStatusCode, new Core2Error(message, (int)httpStatusCode));
        }

        protected virtual bool TryGetMonitor(out IMonitor monitor)
        {
            // --- Entry logging and timing setup ---
            Stopwatch _sw = null;
            bool _exceptionOccurred = false;
            string _exceptionDetails = string.Empty;
            if (this.monitor != null)
            {
                var _start = InformationNotificationFactory.Instance.CreateNotification("Starting TryGetMonitor.");
                this.monitor.Inform(_start);
            }
            _sw = Stopwatch.StartNew();
            // --------------------------------------

            try
            {
                monitor = this.monitor;
                if (null == monitor)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _exceptionOccurred = true;
                _exceptionDetails = ex.ToString();
                throw;
            }
            finally
            {
                _sw?.Stop();
                if (this.monitor != null)
                {
                    string _msg = _exceptionOccurred ?
                        $"Finished TryGetMonitor with ERROR in {_sw?.Elapsed.TotalMilliseconds} ms. Details: {_exceptionDetails}" :
                        $"Finished TryGetMonitor successfully in {_sw?.Elapsed.TotalMilliseconds} ms.";
                    var _end = InformationNotificationFactory.Instance.CreateNotification(_msg);
                    this.monitor.Inform(_end);
                }
            }
        }
    }

    public abstract class ControllerTemplate<T> : ControllerTemplate where T : Resource
    {
        internal ControllerTemplate(IProvider provider, IMonitor monitor)
            : base(provider, monitor)
        {
        }

        protected abstract IProviderAdapter<T> AdaptProvider(IProvider provider);

        protected virtual IProviderAdapter<T> AdaptProvider()
        {
            // --- Entry logging and timing setup ---
            Stopwatch _sw = null;
            bool _exceptionOccurred = false;
            string _exceptionDetails = string.Empty;
            if (this.monitor != null)
            {
                var _start = InformationNotificationFactory.Instance.CreateNotification("Starting AdaptProvider (parameterless).");
                this.monitor.Inform(_start);
            }
            _sw = Stopwatch.StartNew();
            // --------------------------------------

            try
            {
                IProviderAdapter<T> result = this.AdaptProvider(this.provider);
                return result;
            }
            catch (Exception ex)
            {
                _exceptionOccurred = true;
                _exceptionDetails = ex.ToString();
                throw;
            }
            finally
            {
                _sw?.Stop();
                if (this.monitor != null)
                {
                    string _msg = _exceptionOccurred ?
                        $"Finished AdaptProvider (parameterless) with ERROR in {_sw?.Elapsed.TotalMilliseconds} ms. Details: {_exceptionDetails}" :
                        $"Finished AdaptProvider (parameterless) successfully in {_sw?.Elapsed.TotalMilliseconds} ms.";
                    var _end = InformationNotificationFactory.Instance.CreateNotification(_msg);
                    this.monitor.Inform(_end);
                }
            }
        }


        [HttpDelete(ControllerTemplate.AttributeValueIdentifier)]
        public virtual async Task<IActionResult> Delete(string identifier)
        {
            // --- Entry logging and timing setup ---
            Stopwatch _sw = null;
            bool _exceptionOccurred = false;
            string _exceptionDetails = string.Empty;
            if (this.TryGetMonitor(out IMonitor _entryMonitor))
            {
                var _start = InformationNotificationFactory.Instance.CreateNotification($"Starting Delete with identifier={identifier}.");
                _entryMonitor.Inform(_start);
            }
            _sw = Stopwatch.StartNew();
            // --------------------------------------

            string correlationIdentifier = null;
            try
            {
                if (string.IsNullOrWhiteSpace(identifier))
                {
                    return this.BadRequest();
                }

                identifier = Uri.UnescapeDataString(identifier);
                HttpRequestMessage request = this.ConvertRequest();
                if (!request.TryGetRequestIdentifier(out correlationIdentifier))
                {
                    throw new HttpResponseException(HttpStatusCode.InternalServerError);
                }

                IProviderAdapter<T> provider = this.AdaptProvider();
                await provider.Delete(request, identifier, correlationIdentifier).ConfigureAwait(false);
                return this.NoContent();
            }
            catch (ArgumentException argumentException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = argumentException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            argumentException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateDeleteArgumentException);
                    monitor.Report(notification);
                }

                return this.BadRequest();
            }
            catch (HttpResponseException responseException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = responseException.ToString();
                if (responseException.Response?.StatusCode == HttpStatusCode.NotFound)
                {
                    return this.NotFound();
                }

                throw;
            }
            catch (NotImplementedException notImplementedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notImplementedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notImplementedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateDeleteNotImplementedException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.NotImplemented);
            }
            catch (NotSupportedException notSupportedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notSupportedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notSupportedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateDeleteNotSupportedException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.NotImplemented);
            }
            catch (Exception exception)
            {
                _exceptionOccurred = true;
                _exceptionDetails = exception.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            exception,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateDeleteException);
                    monitor.Report(notification);
                }

                throw;
            }
            finally
            {
                _sw?.Stop();
                if (this.TryGetMonitor(out IMonitor _exitMonitor))
                {
                    string _msg = _exceptionOccurred ?
                        $"Finished Delete with ERROR in {_sw?.Elapsed.TotalMilliseconds} ms. Details: {_exceptionDetails}" :
                        $"Finished Delete successfully in {_sw?.Elapsed.TotalMilliseconds} ms.";
                    var _end = InformationNotificationFactory.Instance.CreateNotification(_msg);
                    _exitMonitor.Inform(_end);
                }
            }
        }

        [HttpGet]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Get", Justification = "The names of the methods of a controller must correspond to the names of hypertext markup verbs")]
        public virtual async Task<ActionResult<QueryResponseBase>> Get()
        {
            // --- Entry logging and timing setup ---
            Stopwatch _sw = null;
            bool _exceptionOccurred = false;
            string _exceptionDetails = string.Empty;
            if (this.TryGetMonitor(out IMonitor _entryMonitor))
            {
                var _start = InformationNotificationFactory.Instance.CreateNotification("Starting Get (query) with no identifier.");
                _entryMonitor.Inform(_start);
            }
            _sw = Stopwatch.StartNew();
            // --------------------------------------

            string correlationIdentifier = null;
            try
            {
                HttpRequestMessage request = this.ConvertRequest();
                if (!request.TryGetRequestIdentifier(out correlationIdentifier))
                {
                    throw new HttpResponseException(HttpStatusCode.InternalServerError);
                }

                IResourceQuery resourceQuery = new ResourceQuery(request.RequestUri);
                IProviderAdapter<T> provider = this.AdaptProvider();
                QueryResponseBase result =
                    await provider
                            .Query(
                                request,
                                resourceQuery.Filters,
                                resourceQuery.Attributes,
                                resourceQuery.ExcludedAttributes,
                                resourceQuery.PaginationParameters,
                                correlationIdentifier)
                            .ConfigureAwait(false);
                return this.Ok(result);
            }
            catch (ArgumentException argumentException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = argumentException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            argumentException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateQueryArgumentException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.BadRequest, argumentException.Message);
            }
            catch (NotImplementedException notImplementedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notImplementedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notImplementedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateQueryNotImplementedException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.NotImplemented, notImplementedException.Message);
            }
            catch (NotSupportedException notSupportedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notSupportedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notSupportedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateQueryNotSupportedException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.BadRequest, notSupportedException.Message);
            }
            catch (HttpResponseException responseException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = responseException.ToString();
                if (responseException.Response?.StatusCode != HttpStatusCode.NotFound)
                {
                    if (this.TryGetMonitor(out IMonitor monitor))
                    {
                        IExceptionNotification notification =
                            ExceptionNotificationFactory.Instance.CreateNotification(
                                responseException.InnerException ?? responseException,
                                correlationIdentifier,
                                ServiceNotificationIdentifiers.ControllerTemplateGetException);
                        monitor.Report(notification);
                    }
                }

                return this.ScimError(HttpStatusCode.InternalServerError, responseException.Message);
            }
            catch (Exception exception)
            {
                _exceptionOccurred = true;
                _exceptionDetails = exception.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            exception,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateQueryException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.InternalServerError, exception.Message);
            }
            finally
            {
                _sw?.Stop();
                if (this.TryGetMonitor(out IMonitor _exitMonitor))
                {
                    string _msg = _exceptionOccurred ?
                        $"Finished Get (query) with ERROR in {_sw?.Elapsed.TotalMilliseconds} ms. Details: {_exceptionDetails}" :
                        $"Finished Get (query) successfully in {_sw?.Elapsed.TotalMilliseconds} ms.";
                    var _end = InformationNotificationFactory.Instance.CreateNotification(_msg);
                    _exitMonitor.Inform(_end);
                }
            }
        }

        [HttpGet(ControllerTemplate.AttributeValueIdentifier)]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Get", Justification = "The names of the methods of a controller must correspond to the names of hypertext markup verbs")]
        public virtual async Task<IActionResult> Get([FromUri]string identifier)
        {
            // --- Entry logging and timing setup ---
            Stopwatch _sw = null;
            bool _exceptionOccurred = false;
            string _exceptionDetails = string.Empty;
            if (this.TryGetMonitor(out IMonitor _entryMonitor))
            {
                var _start = InformationNotificationFactory.Instance.CreateNotification($"Starting Get with identifier={identifier}.");
                _entryMonitor.Inform(_start);
            }
            _sw = Stopwatch.StartNew();
            // --------------------------------------

            string correlationIdentifier = null;
            try
            {
                if (string.IsNullOrWhiteSpace(identifier))
                {
                    return this.ScimError(HttpStatusCode.BadRequest, SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidIdentifier);
                }

                HttpRequestMessage request = this.ConvertRequest();
                if (!request.TryGetRequestIdentifier(out correlationIdentifier))
                {
                    throw new HttpResponseException(HttpStatusCode.InternalServerError);
                }

                IResourceQuery resourceQuery = new ResourceQuery(request.RequestUri);
                if (resourceQuery.Filters.Any())
                {
                    if (resourceQuery.Filters.Count != 1)
                    {
                        return this.ScimError(HttpStatusCode.BadRequest, SystemForCrossDomainIdentityManagementServiceResources.ExceptionFilterCount);
                    }

                    IFilter filter = new Filter(AttributeNames.Identifier, ComparisonOperator.Equals, identifier);
                    filter.AdditionalFilter = resourceQuery.Filters.Single();
                    IReadOnlyCollection<IFilter> filters =
                        new IFilter[]
                            {
                                filter
                            };
                    IResourceQuery effectiveQuery =
                        new ResourceQuery(
                            filters,
                            resourceQuery.Attributes,
                            resourceQuery.ExcludedAttributes);
                    IProviderAdapter<T> provider = this.AdaptProvider();
                    QueryResponseBase queryResponse =
                        await provider
                            .Query(
                                request,
                                effectiveQuery.Filters,
                                effectiveQuery.Attributes,
                                effectiveQuery.ExcludedAttributes,
                                effectiveQuery.PaginationParameters,
                                correlationIdentifier)
                            .ConfigureAwait(false);
                    if (!queryResponse.Resources.Any())
                    {
                        return this.ScimError(HttpStatusCode.NotFound, string.Format(SystemForCrossDomainIdentityManagementServiceResources.ResourceNotFoundTemplate, identifier));
                    }

                    Resource result = queryResponse.Resources.Single();
                    return this.Ok(result);
                }
                else
                {
                    IProviderAdapter<T> provider = this.AdaptProvider();
                    Resource result =
                        await provider
                            .Retrieve(
                                request,
                                identifier,
                                resourceQuery.Attributes,
                                resourceQuery.ExcludedAttributes,
                                correlationIdentifier)
                            .ConfigureAwait(false);
                    if (null == result)
                    {
                        return this.ScimError(HttpStatusCode.NotFound, string.Format(SystemForCrossDomainIdentityManagementServiceResources.ResourceNotFoundTemplate, identifier));
                    }

                    return this.Ok(result);
                }
            }
            catch (ArgumentException argumentException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = argumentException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            argumentException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateGetArgumentException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.BadRequest, argumentException.Message);
            }
            catch (NotImplementedException notImplementedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notImplementedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notImplementedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateGetNotImplementedException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.NotImplemented, notImplementedException.Message);
            }
            catch (NotSupportedException notSupportedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notSupportedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notSupportedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateGetNotSupportedException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.BadRequest, notSupportedException.Message);
            }
            catch (HttpResponseException responseException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = responseException.ToString();
                if (responseException.Response?.StatusCode != HttpStatusCode.NotFound)
                {
                    if (this.TryGetMonitor(out IMonitor monitor))
                    {
                        IExceptionNotification notification =
                            ExceptionNotificationFactory.Instance.CreateNotification(
                                responseException.InnerException ?? responseException,
                                correlationIdentifier,
                                ServiceNotificationIdentifiers.ControllerTemplateGetException);
                        monitor.Report(notification);
                    }
                }

                if (responseException.Response?.StatusCode == HttpStatusCode.NotFound)
                {
                    return this.ScimError(HttpStatusCode.NotFound, string.Format(SystemForCrossDomainIdentityManagementServiceResources.ResourceNotFoundTemplate, identifier));
                }

                return this.ScimError(HttpStatusCode.InternalServerError, responseException.Message);
            }
            catch (Exception exception)
            {
                _exceptionOccurred = true;
                _exceptionDetails = exception.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            exception,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplateGetException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.InternalServerError, exception.Message);
            }
            finally
            {
                _sw?.Stop();
                if (this.TryGetMonitor(out IMonitor _exitMonitor))
                {
                    string _msg = _exceptionOccurred ?
                        $"Finished Get (identifier) with ERROR in {_sw?.Elapsed.TotalMilliseconds} ms. Details: {_exceptionDetails}" :
                        $"Finished Get (identifier) successfully in {_sw?.Elapsed.TotalMilliseconds} ms.";
                    var _end = InformationNotificationFactory.Instance.CreateNotification(_msg);
                    _exitMonitor.Inform(_end);
                }
            }
        }

        [HttpPatch(ControllerTemplate.AttributeValueIdentifier)]
        public virtual async Task<IActionResult> Patch(string identifier, [FromBody]PatchRequest2 patchRequest)
        {
            // --- Entry logging and timing setup ---
            Stopwatch _sw = null;
            bool _exceptionOccurred = false;
            string _exceptionDetails = string.Empty;
            if (this.TryGetMonitor(out IMonitor _entryMonitor))
            {
                var _start = InformationNotificationFactory.Instance.CreateNotification($"Starting Patch with identifier={identifier}.");
                _entryMonitor.Inform(_start);
            }
            _sw = Stopwatch.StartNew();
            // --------------------------------------

            string correlationIdentifier = null;

            try
            {
                if (string.IsNullOrWhiteSpace(identifier))
                {
                    return this.BadRequest();
                }

                identifier = Uri.UnescapeDataString(identifier);

                if (null == patchRequest)
                {
                    return this.BadRequest();
                }

                HttpRequestMessage request = this.ConvertRequest();
                if (!request.TryGetRequestIdentifier(out correlationIdentifier))
                {
                    throw new HttpResponseException(HttpStatusCode.InternalServerError);
                }

                IProviderAdapter<T> provider = this.AdaptProvider();
                await provider.Update(request, identifier, patchRequest, correlationIdentifier).ConfigureAwait(false);

                // If EnterpriseUser, return HTTP code 200 and user object, otherwise HTTP code 204
                if (provider.SchemaIdentifier == SchemaIdentifiers.Core2EnterpriseUser)
                {
                    return await this.Get(identifier).ConfigureAwait(false);
                }
                else
                    return this.NoContent();
            }
            catch (ArgumentException argumentException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = argumentException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            argumentException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePatchArgumentException);
                    monitor.Report(notification);
                }

                return this.BadRequest();
            }
            catch (NotImplementedException notImplementedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notImplementedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notImplementedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePatchNotImplementedException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.NotImplemented);
            }
            catch (NotSupportedException notSupportedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notSupportedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notSupportedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePatchNotSupportedException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.NotImplemented);
            }
            catch (HttpResponseException responseException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = responseException.ToString();
                if (responseException.Response?.StatusCode == HttpStatusCode.NotFound)
                {
                    return this.NotFound();
                }
                else
                {
                    if (this.TryGetMonitor(out IMonitor monitor))
                    {
                        IExceptionNotification notification =
                            ExceptionNotificationFactory.Instance.CreateNotification(
                                responseException.InnerException ?? responseException,
                                correlationIdentifier,
                                ServiceNotificationIdentifiers.ControllerTemplateGetException);
                        monitor.Report(notification);
                    }
                }

                throw;

            }
            catch (Exception exception)
            {
                _exceptionOccurred = true;
                _exceptionDetails = exception.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            exception,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePatchException);
                    monitor.Report(notification);
                }

                throw;
            }
            finally
            {
                _sw?.Stop();
                if (this.TryGetMonitor(out IMonitor _exitMonitor))
                {
                    string _msg = _exceptionOccurred ?
                        $"Finished Patch with ERROR in {_sw?.Elapsed.TotalMilliseconds} ms. Details: {_exceptionDetails}" :
                        $"Finished Patch successfully in {_sw?.Elapsed.TotalMilliseconds} ms.";
                    var _end = InformationNotificationFactory.Instance.CreateNotification(_msg);
                    _exitMonitor.Inform(_end);
                }
            }
        }

        [HttpPost]
        public virtual async Task<ActionResult<Resource>> Post([FromBody]T resource)
        {
            // --- Entry logging and timing setup ---
            Stopwatch _sw = null;
            bool _exceptionOccurred = false;
            string _exceptionDetails = string.Empty;
            if (this.TryGetMonitor(out IMonitor _entryMonitor))
            {
                var _start = InformationNotificationFactory.Instance.CreateNotification("Starting Post.");
                _entryMonitor.Inform(_start);
            }
            _sw = Stopwatch.StartNew();
            // --------------------------------------

            string correlationIdentifier = null;

            try
            {
                if (null == resource)
                {
                    return this.BadRequest();
                }

                HttpRequestMessage request = this.ConvertRequest();
                if (!request.TryGetRequestIdentifier(out correlationIdentifier))
                {
                    throw new HttpResponseException(HttpStatusCode.InternalServerError);
                }

                IProviderAdapter<T> provider = this.AdaptProvider();
                Resource result = await provider.Create(request, resource, correlationIdentifier).ConfigureAwait(false);
                this.ConfigureResponse(result);
                return this.CreatedAtAction(nameof(Post), result);
            }
            catch (ArgumentException argumentException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = argumentException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            argumentException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePostArgumentException);
                    monitor.Report(notification);
                }

                return this.BadRequest();
            }
            catch (NotImplementedException notImplementedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notImplementedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notImplementedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePostNotImplementedException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.NotImplemented);
            }
            catch (NotSupportedException notSupportedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notSupportedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notSupportedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePostNotSupportedException);
                    monitor.Report(notification);
                }

                throw new HttpResponseException(HttpStatusCode.NotImplemented);
            }
            catch (HttpResponseException httpResponseException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = httpResponseException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            httpResponseException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePostNotSupportedException);
                    monitor.Report(notification);
                }

                if (httpResponseException.Response.StatusCode == HttpStatusCode.Conflict)
                    return this.Conflict();
                else
                    return this.BadRequest();
            }
            catch (Exception exception)
            {
                _exceptionOccurred = true;
                _exceptionDetails = exception.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            exception,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePostException);
                    monitor.Report(notification);
                }

                throw;
            }
            finally
            {
                _sw?.Stop();
                if (this.TryGetMonitor(out IMonitor _exitMonitor))
                {
                    string _msg = _exceptionOccurred ?
                        $"Finished Post with ERROR in {_sw?.Elapsed.TotalMilliseconds} ms. Details: {_exceptionDetails}" :
                        $"Finished Post successfully in {_sw?.Elapsed.TotalMilliseconds} ms.";
                    var _end = InformationNotificationFactory.Instance.CreateNotification(_msg);
                    _exitMonitor.Inform(_end);
                }
            }
        }

        [HttpPut(ControllerTemplate.AttributeValueIdentifier)]
        public virtual async Task<ActionResult<Resource>> Put([FromBody]T resource, string identifier)
        {
            // --- Entry logging and timing setup ---
            Stopwatch _sw = null;
            bool _exceptionOccurred = false;
            string _exceptionDetails = string.Empty;
            if (this.TryGetMonitor(out IMonitor _entryMonitor))
            {
                var _start = InformationNotificationFactory.Instance.CreateNotification($"Starting Put with identifier={identifier}.");
                _entryMonitor.Inform(_start);
            }
            _sw = Stopwatch.StartNew();
            // --------------------------------------

            string correlationIdentifier = null;

            try
            {
                if (null == resource)
                {
                    return this.ScimError(HttpStatusCode.BadRequest, SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidResource);
                }

                if (string.IsNullOrEmpty(identifier))
                {
                    return this.ScimError(HttpStatusCode.BadRequest, SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidIdentifier);
                }

                HttpRequestMessage request = this.ConvertRequest();
                if (!request.TryGetRequestIdentifier(out correlationIdentifier))
                {
                    throw new HttpResponseException(HttpStatusCode.InternalServerError);
                }

                IProviderAdapter<T> provider = this.AdaptProvider();
                Resource result = await provider.Replace(request, resource, correlationIdentifier).ConfigureAwait(false);
                this.ConfigureResponse(result);
                return this.Ok(result);
            }
            catch (ArgumentException argumentException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = argumentException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            argumentException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePutArgumentException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.BadRequest, argumentException.Message);
            }
            catch (NotImplementedException notImplementedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notImplementedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notImplementedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePutNotImplementedException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.NotImplemented, notImplementedException.Message);
            }
            catch (NotSupportedException notSupportedException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = notSupportedException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            notSupportedException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePutNotSupportedException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.BadRequest, notSupportedException.Message);
            }
            catch (HttpResponseException httpResponseException)
            {
                _exceptionOccurred = true;
                _exceptionDetails = httpResponseException.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            httpResponseException,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePostNotSupportedException);
                    monitor.Report(notification);
                }

                if (httpResponseException.Response.StatusCode == HttpStatusCode.NotFound)
                    return this.ScimError(HttpStatusCode.NotFound, string.Format(SystemForCrossDomainIdentityManagementServiceResources.ResourceNotFoundTemplate, identifier));
                else if (httpResponseException.Response.StatusCode == HttpStatusCode.Conflict)
                    return this.ScimError(HttpStatusCode.Conflict, SystemForCrossDomainIdentityManagementServiceResources.ExceptionInvalidRequest);
                else
                    return this.ScimError(HttpStatusCode.BadRequest, httpResponseException.Message);
            }
            catch (Exception exception)
            {
                _exceptionOccurred = true;
                _exceptionDetails = exception.ToString();
                if (this.TryGetMonitor(out IMonitor monitor))
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            exception,
                            correlationIdentifier,
                            ServiceNotificationIdentifiers.ControllerTemplatePutException);
                    monitor.Report(notification);
                }

                return this.ScimError(HttpStatusCode.InternalServerError, exception.Message);
            }
            finally
            {
                _sw?.Stop();
                if (this.TryGetMonitor(out IMonitor _exitMonitor))
                {
                    string _msg = _exceptionOccurred ?
                        $"Finished Put with ERROR in {_sw?.Elapsed.TotalMilliseconds} ms. Details: {_exceptionDetails}" :
                        $"Finished Put successfully in {_sw?.Elapsed.TotalMilliseconds} ms.";
                    var _end = InformationNotificationFactory.Instance.CreateNotification(_msg);
                    _exitMonitor.Inform(_end);
                }
            }
        }
    }
}
