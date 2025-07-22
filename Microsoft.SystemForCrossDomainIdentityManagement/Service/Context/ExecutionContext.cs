// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System.Threading;

    /// <summary>
    /// Provides ambient access to security-related context (user identity and session identifier)
    /// for the current asynchronous control flow. The values are populated by middleware running
    /// in the hosting layer (see <c>ScimLoggingContextMiddleware</c> in the WebHostSample project)
    /// and are therefore available to any code that executes afterwards on the same async flow,
    /// no matter how deep in the call stack it is.
    /// </summary>
    public static class ExecutionContext
    {
        private static readonly AsyncLocal<string> userId = new AsyncLocal<string>();
        private static readonly AsyncLocal<string> sessionId = new AsyncLocal<string>();

        /// <summary>
        /// Gets or sets the identifier of the authenticated caller (for example the value of the
        /// <c>sub</c> claim in a JWT token or <see cref="System.Security.Principal.IIdentity.Name"/>)
        /// for the current request.
        /// </summary>
        public static string UserId
        {
            get => userId.Value;
            set => userId.Value = value;
        }

        /// <summary>
        /// Gets or sets the identifier that uniquely represents the current login/session of the
        /// caller. For JWT-based authentication this is typically the value of the <c>jti</c> claim;
        /// if that claim is absent the hosting layer will fall back to
        /// <see cref="Microsoft.AspNetCore.Http.HttpContext.TraceIdentifier"/>.
        /// </summary>
        public static string SessionId
        {
            get => sessionId.Value;
            set => sessionId.Value = value;
        }
    }
}