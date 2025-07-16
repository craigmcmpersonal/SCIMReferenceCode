//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.
//------------------------------------------------------------

namespace Microsoft.SCIM.WebHostSample
{
    using System;
    using System.Security.Claims;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Middleware that captures the authenticated principal and a request id
    /// (drawn from the incoming HTTP context) and stores them in
    /// <see cref="Microsoft.SCIM.LoggingContext"/> so that downstream code in
    /// any assembly can include those details in its logging output.
    /// </summary>
    public sealed class LoggingContextMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<LoggingContextMiddleware> logger;

        public LoggingContextMiddleware(RequestDelegate next, ILogger<LoggingContextMiddleware> logger)
        {
            this.next = next ?? throw new ArgumentNullException(nameof(next));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            if (httpContext == null)
            {
                throw new ArgumentNullException(nameof(httpContext));
            }

            // Capture principal and session id for this logical execution context
            ClaimsPrincipal principal = httpContext.User;

            // Use the TraceIdentifier supplied by ASP.NET Core as a per-request id.
            string sessionId = httpContext.TraceIdentifier;

            // Store in static ambient holder so any code deeper in the call chain can reach it.
            Microsoft.SCIM.LoggingContext.CurrentPrincipal = principal;
            Microsoft.SCIM.LoggingContext.CurrentSessionId = sessionId;

            try
            {
                await this.next(httpContext).ConfigureAwait(false);
            }
            finally
            {
                // Clear to avoid leaking to unrelated requests that reuse the thread.
                Microsoft.SCIM.LoggingContext.CurrentPrincipal = null;
                Microsoft.SCIM.LoggingContext.CurrentSessionId = null;
            }
        }
    }
}
