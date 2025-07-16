// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System.Security.Claims;
    using System.Threading;

    /// <summary>
    /// Provides globally-accessible (async-flowing) access to request scoped data that needs to
    /// be available from deep inside the SCIM service layer without forcing it to depend directly
    /// on ASP.NET Core abstractions.  Populated by middleware in the host application.
    /// </summary>
    public static class RequestContext
    {
        private static readonly AsyncLocal<ClaimsPrincipal> _principal = new AsyncLocal<ClaimsPrincipal>();
        private static readonly AsyncLocal<string> _sessionIdentifier = new AsyncLocal<string>();

        /// <summary>
        /// Gets or sets the authenticated principal for the current logical execution context.
        /// </summary>
        public static ClaimsPrincipal Principal
        {
            get => _principal.Value;
            set => _principal.Value = value;
        }

        /// <summary>
        /// Gets or sets a unique identifier that represents the caller's current session. For the
        /// Web host this is typically HttpContext.TraceIdentifier which is unique per request.
        /// </summary>
        public static string SessionIdentifier
        {
            get => _sessionIdentifier.Value;
            set => _sessionIdentifier.Value = value;
        }

        /// <summary>
        /// Clears any stored context.  Should be called when the request has finished processing
        /// to avoid leaking data between requests that reuse the same thread.
        /// </summary>
        public static void Clear()
        {
            _principal.Value = null;
            _sessionIdentifier.Value = null;
        }
    }
}
