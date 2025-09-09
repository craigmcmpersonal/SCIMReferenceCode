//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM.WebHostSample.Middleware
{
    using System;
    using System.Security.Claims;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Http;
    using Microsoft.SCIM;
    using System.IdentityModel.Tokens.Jwt; // Leverage JwtRegisteredClaimNames constants
    using Microsoft.Extensions.DependencyInjection; // For GetRequiredService
    using System.Diagnostics;

    /// <summary>
    /// ASP.NET Core middleware that extracts the caller identity and token-level session identifier
    /// from the current <see cref="HttpContext"/> and stores the information in <see cref="RequestContext"/>
    /// so that it is available to monitors and loggers further down the pipeline.
    /// </summary>
    /// <remarks>
    /// The middleware relies on the authentication middleware having already populated <see cref="HttpContext.User"/>,
    /// i.e. <see cref="HttpContext.User.Identity"/> is authenticated when present.
    /// </remarks>
    public sealed class LoggingContextMiddleware
    {
        private readonly RequestDelegate _next;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoggingContextMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware in the HTTP request pipeline.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="next"/> is <see langword="null"/>.</exception>
        public LoggingContextMiddleware(RequestDelegate next)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
        }

        /// <summary>
        /// Processes an individual HTTP request.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        public async Task Invoke(HttpContext context)
        {
            // Acquire monitor lazily because middleware itself is registered by type and constructor injection
            // would require breaking changes.
            IMonitor monitor = context.RequestServices.GetRequiredService<IMonitor>();
            string correlationId = context.TraceIdentifier ?? Guid.NewGuid().ToString();

            // Start stopwatch for precise duration measurement
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            // Emit entry log – include the request path so downstream diagnostics know what is being processed
            monitor.Inform(
                InformationNotificationFactory.Instance.FormatNotification(
                    "LoggingContextMiddleware.Invoke started → path={0}",
                    correlationId,
                    null,
                    context.Request?.Path.Value));

            try
            {
                if (context.User?.Identity?.IsAuthenticated == true)
                {
                    // Attempt to locate a stable user identifier in the token/claims principal.
                    string userId =
                        context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                        context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value ??
                        context.User.FindFirst("oid")?.Value ??
                        context.User.FindFirst(ClaimTypes.Upn)?.Value ??
                        context.User.FindFirst(ClaimTypes.Email)?.Value ??
                        context.User.Identity?.Name ??
                        "anonymous";

                    // Attempt to locate a unique token / session identifier.
                    string sessionId =
                        context.User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value ??
                        context.User.FindFirst("sid")?.Value ??
                        context.TraceIdentifier;

                    RequestContext.Set(userId, sessionId);
                }
                else
                {
                    // No authenticated principal – fall back to anonymous semantics.
                    RequestContext.Set("anonymous", context.TraceIdentifier);
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                // Emit error log immediately – do not swallow exception
                monitor.Report(
                    ExceptionNotificationFactory.Instance.CreateNotification(
                        ex,
                        correlationId,
                        null));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                long elapsedNanoseconds = (long)(stopwatch.ElapsedTicks * (1_000_000_000.0 / Stopwatch.Frequency));
                string outcome = caughtException == null ? "succeeded" : "failed";

                // Emit exit log – always runs, even when an exception was thrown.
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "LoggingContextMiddleware.Invoke finished → outcome={0}, duration={1}ns",
                        correlationId,
                        null,
                        outcome,
                        elapsedNanoseconds));

                // Clear any data so it does not leak to the next request if thread re-used.
                RequestContext.Clear();
            }
        }
    }

    /// <summary>
    /// Extension helpers for registering the <see cref="LoggingContextMiddleware"/> in an <see cref="IApplicationBuilder"/>.
    /// </summary>
    public static class LoggingContextMiddlewareExtensions
    {
        /// <summary>
        /// Adds <see cref="LoggingContextMiddleware"/> to the specified <see cref="IApplicationBuilder"/> pipeline.
        /// </summary>
        /// <param name="builder">The application builder.</param>
        public static IApplicationBuilder UseLoggingContext(this IApplicationBuilder builder)
        {
            if (builder == null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            return builder.UseMiddleware<LoggingContextMiddleware>();
        }
    }
}