//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM.WebHostSample.Middleware
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Copies authentication and per-request data from <see cref="HttpContext"/> into the
    /// cross-cutting <see cref="Microsoft.SCIM.RequestContext"/> so that lower layers of the
    /// service (which are shared between the web host and other potential hosts) can access it.
    /// </summary>
    public sealed class RequestContextMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestContextMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            // Populate before the rest of the pipeline executes so downstream components see it.
            Microsoft.SCIM.RequestContext.Principal = context.User;
            Microsoft.SCIM.RequestContext.SessionIdentifier = context.TraceIdentifier;

            try
            {
                await _next(context);
            }
            finally
            {
                // Ensure we clear the AsyncLocal values so they do not leak to the next request
                // when the server reuses threads from the pool.
                Microsoft.SCIM.RequestContext.Clear();
            }
        }
    }
}
