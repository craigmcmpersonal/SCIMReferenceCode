// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System.Security.Claims;
    using System.Threading;

    /// <summary>
    /// Provides ambient access (via <see cref="AsyncLocal{T}"/>) to the
    /// currently authenticated <see cref="ClaimsPrincipal"/> and the logical
    /// session identifier associated with the current request.  These values
    /// are populated by the web-host layer (see LoggingContextMiddleware in
    /// the Microsoft.SCIM.WebHostSample project) and are therefore available
    /// to all code in all projects without needing to be passed explicitly as
    /// parameters.
    /// </summary>
    public static class LoggingContext
    {
        private static readonly AsyncLocal<ClaimsPrincipal> principal = new AsyncLocal<ClaimsPrincipal>();
        private static readonly AsyncLocal<string> sessionId = new AsyncLocal<string>();

        /// <summary>
        /// Gets or sets the <see cref="ClaimsPrincipal"/> on whose behalf the
        /// current code is executing.
        /// </summary>
        public static ClaimsPrincipal CurrentPrincipal
        {
            get => principal.Value;
            set => principal.Value = value;
        }

        /// <summary>
        /// Gets or sets a string that uniquely identifies the current logical
        /// session / request.
        /// </summary>
        public static string CurrentSessionId
        {
            get => sessionId.Value;
            set => sessionId.Value = value;
        }
    }
}
