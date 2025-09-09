// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System.Threading;

    /// <summary>
    /// Provides access to contextual information, such as the user and session identifiers, that is scoped to the current request.
    /// This implementation uses <see cref="AsyncLocal{T}"/> so that the values flow with the async context, ensuring they are
    /// available to any thread that participates in processing the same logical request.
    /// </summary>
    public static class RequestContext
    {
        private static readonly AsyncLocal<string> _userId = new AsyncLocal<string>();
        private static readonly AsyncLocal<string> _sessionId = new AsyncLocal<string>();

        /// <summary>
        /// Gets or sets the identifier of the user on whose behalf the current request is being processed.
        /// </summary>
        public static string UserId
        {
            get => _userId.Value;
            set => _userId.Value = value;
        }

        /// <summary>
        /// Gets or sets an identifier that uniquely identifies the current session or request.
        /// </summary>
        public static string SessionId
        {
            get => _sessionId.Value;
            set => _sessionId.Value = value;
        }

        /// <summary>
        /// Sets both the <see cref="UserId"/> and <see cref="SessionId"/> values in a single call.
        /// </summary>
        /// <param name="userId">The identifier of the user on whose behalf the request is being processed.</param>
        /// <param name="sessionId">An identifier that uniquely identifies the current session or request.</param>
        public static void Set(string userId, string sessionId)
        {
            _userId.Value = userId;
            _sessionId.Value = sessionId;
        }

        /// <summary>
        /// Clears all contextual information for the current async context.
        /// </summary>
        public static void Clear()
        {
            _userId.Value = null;
            _sessionId.Value = null;
        }
    }
}