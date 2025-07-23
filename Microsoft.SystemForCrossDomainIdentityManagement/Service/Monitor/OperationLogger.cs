// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Linq;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Provides a single, globally-accessible logging helper that enriches log messages
    /// with the current caller's identity, a per-login/session identifier and the full
    /// managed call-stack. Any code in any assembly can invoke <see cref="OperationLogger.Log"/>
    /// to record an operation without having to worry about how to obtain the additional
    /// context information.
    /// </summary>
    public static class OperationLogger
    {
        // An IHttpContextAccessor is required to obtain HttpContext outside of the normal
        // MVC pipeline. We fall back to a private instance so that OperationLogger works
        // even when the host application forgets to call Initialize(IHttpContextAccessor).
        private static IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();

        // Calls are ultimately delegated to whichever IMonitor implementation the host
        // registers. When none is available we fall back to Console.WriteLine so that
        // tracing still happens during unit tests or very early in host start-up.
        private static IMonitor monitor;

        /// <summary>
        /// Allows the hosting application (e.g. Startup.ConfigureServices) to supply the
        /// IHttpContextAccessor instance created by ASP.NET Core's dependency injection
        /// container. Supplying the accessor in this way avoids creating an extra, stand-alone
        /// instance that would not be wired to the runtime HttpContext.
        /// </summary>
        /// <param name="accessor">The accessor that returns the current HttpContext for the executing request.</param>
        public static void Initialize(IHttpContextAccessor accessor)
        {
            if (accessor != null)
            {
                httpContextAccessor = accessor;
            }
        }

        /// <summary>
        /// Allows the hosting application to supply the <see cref="IMonitor"/> implementation that
        /// should ultimately receive log lines. If this method is never called a fallback to
        /// <see cref="Console.WriteLine(string)"/> will be used.
        /// </summary>
        /// <param name="logMonitor">The monitor implementation already configured for the application.</param>
        public static void Initialize(IMonitor logMonitor)
        {
            if (logMonitor != null)
            {
                monitor = logMonitor;
            }
        }

        /// <summary>
        /// Records a log message enriched with identity, session and stack-trace information.
        /// </summary>
        /// <param name="operationDescription">A short description of the operation the caller is performing.</param>
        public static void Log(string operationDescription)
        {
            string userId = "<unknown>";
            string sessionId = "<unknown>";

            HttpContext context = httpContextAccessor?.HttpContext;
            if (context != null && context.User?.Identity?.IsAuthenticated == true)
            {
                // Preferred identifier: Name claim or NameIdentifier claim, else the raw Name property
                userId = context.User.Identity.Name ??
                         context.User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type.EndsWith("/nameidentifier"))?.Value ??
                         "<anonymous>";

                // Session identifier: use the JWT's jti (JWT ID) claim when present; fall back to the
                // framework's per-request TraceIdentifier.
                sessionId = context.User.Claims.FirstOrDefault(c => c.Type == "jti")?.Value ??
                             context.TraceIdentifier ?? Guid.NewGuid().ToString();
            }

            string stackTrace = Environment.StackTrace;
            string logLine = $"User={userId}; Session={sessionId}; Operation={operationDescription}; StackTrace={stackTrace}";

            if (monitor != null)
            {
                monitor.Inform(new InformationNotification(logLine, verbose: true));
            }
            else
            {
                Console.WriteLine(logLine);
            }
        }
    }
}