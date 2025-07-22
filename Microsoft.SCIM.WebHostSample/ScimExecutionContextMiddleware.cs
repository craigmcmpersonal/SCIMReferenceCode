//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM.WebHostSample
{
    using System;
    using System.Diagnostics;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.SCIM;

    /// <summary>
    /// ASP.NET Core middleware that extracts the caller identity and a request/session identifier
    /// from the current <see cref="HttpContext"/> and stores them in <see cref="ExecutionContext"/>
    /// (AsyncLocal static properties) so they become available to every downstream component on the
    /// async call-chain. The information is later consumed by <see cref="ConsoleMonitor"/> to enrich
    /// log messages.
    /// </summary>
    public sealed class ScimExecutionContextMiddleware
    {
        private readonly RequestDelegate next;
        private readonly IMonitor monitor;

        // Fallback monitor instance for static helper methods.
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public ScimExecutionContextMiddleware(RequestDelegate next, IMonitor monitor)
        {
            var constructorStopwatch = Stopwatch.StartNew();
            this.monitor = monitor ?? throw new ArgumentNullException(nameof(monitor));
            this.monitor.Inform(
                new InformationNotification(
                    $"{nameof(ScimExecutionContextMiddleware)} constructor started",
                    $"next is null: {next == null}"));

            try
            {
                this.next = next ?? throw new ArgumentNullException(nameof(next));
            }
            catch (Exception ex)
            {
                this.monitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                constructorStopwatch.Stop();
                this.monitor.Inform(
                    new InformationNotification(
                        $"{nameof(ScimExecutionContextMiddleware)} constructor finished",
                        $"duration: {constructorStopwatch.Elapsed.TotalMilliseconds} ms"));
            }
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            if (httpContext == null)
            {
                throw new ArgumentNullException(nameof(httpContext));
            }

            Exception caughtException = null;
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(
                new InformationNotification(
                    $"{nameof(ScimExecutionContextMiddleware)}.{nameof(InvokeAsync)} started",
                    $"traceId: {httpContext.TraceIdentifier}"));

            try
            {
                PopulateExecutionContext(httpContext);
                await this.next(httpContext).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                this.monitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                // Ensure we do not leak information across requests when HTTP/2 reuse the same thread.
                ExecutionContext.UserId = null;
                ExecutionContext.SessionId = null;

                stopwatch.Stop();
                this.monitor.Inform(
                    new InformationNotification(
                        $"{nameof(ScimExecutionContextMiddleware)}.{nameof(InvokeAsync)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private static void PopulateExecutionContext(HttpContext httpContext)
        {
            Exception caughtException = null;
            var stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ScimExecutionContextMiddleware)}.{nameof(PopulateExecutionContext)} started",
                    $"traceId: {httpContext?.TraceIdentifier}"));

            try
            {
                ClaimsPrincipal user = httpContext.User;
                string userId = user?.Identity?.IsAuthenticated == true ? GetUserIdentifier(user) : null;
                string sessionId = GetSessionIdentifier(user, httpContext);

                ExecutionContext.UserId = userId;
                ExecutionContext.SessionId = sessionId;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(ScimExecutionContextMiddleware)}.{nameof(PopulateExecutionContext)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private static string GetUserIdentifier(ClaimsPrincipal user)
        {
            Exception caughtException = null;
            var stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ScimExecutionContextMiddleware)}.{nameof(GetUserIdentifier)} started",
                    string.Empty));

            try
            {
                // Try standard claim types first, then fall back to Name if present.
                string[] candidateClaims = { "sub", ClaimTypes.NameIdentifier, ClaimTypes.Upn };
                foreach (string claimType in candidateClaims)
                {
                    string value = user.FindFirst(claimType)?.Value;
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        return value;
                    }
                }

                return user.Identity.Name;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(ScimExecutionContextMiddleware)}.{nameof(GetUserIdentifier)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private static string GetSessionIdentifier(ClaimsPrincipal user, HttpContext httpContext)
        {
            Exception caughtException = null;
            var stopwatch = Stopwatch.StartNew();
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(ScimExecutionContextMiddleware)}.{nameof(GetSessionIdentifier)} started",
                    string.Empty));

            try
            {
                // For JWT, RFC 7519 defines the "jti" (JWT ID) claim as unique for every token.
                string sessionId = user?.FindFirst("jti")?.Value;

                if (string.IsNullOrWhiteSpace(sessionId))
                {
                    // Use the ASP.NET Core trace identifier which is unique per request.
                    sessionId = httpContext.TraceIdentifier;
                }

                return sessionId;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    new InformationNotification(
                        $"{nameof(ScimExecutionContextMiddleware)}.{nameof(GetSessionIdentifier)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}