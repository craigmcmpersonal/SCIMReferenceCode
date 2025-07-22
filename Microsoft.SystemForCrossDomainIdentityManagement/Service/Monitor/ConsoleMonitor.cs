// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Globalization;
    using System.Threading;

    /// <summary>
    /// Default <see cref="IMonitor"/> implementation that writes log messages to the console.
    /// 
    /// The implementation has been extended so that every log entry automatically includes:
    ///   • The authenticated caller's identifier (<see cref="ExecutionContext.UserId"/>).
    ///   • A unique identifier for the current session / request (<see cref="ExecutionContext.SessionId"/>).
    ///   • The current stack trace so that the origin of the log entry can be determined.
    /// 
    /// IMPORTANT:  No caller changes are required apart from continuing to create the usual
    /// Notification objects and passing them to <see cref="IMonitor.Inform"/>,
    /// <see cref="IMonitor.Warn(Notification{string})"/>, <see cref="IMonitor.Warn(Notification{Exception})"/>,
    /// or <see cref="IMonitor.Report"/>.  The additional context is injected automatically.
    /// </summary>
    public sealed class ConsoleMonitor : IMonitor
    {
        private const string PrefixTemplate = "{0}{1}<{2}> [user:{3}] [session:{4}]";

        private static readonly Lazy<string> CorrelationIdentifierDefault =
            new Lazy<string>(() => Guid.Empty.ToString());

        #region Helper methods
        private static string ComposePrefix<TPayload>(INotification<TPayload> notification)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            string effectiveCorrelationIdentifier =
                string.IsNullOrWhiteSpace(notification.CorrelationIdentifier)
                    ? ConsoleMonitor.CorrelationIdentifierDefault.Value
                    : notification.CorrelationIdentifier;

            string effectiveMessageIdentifier =
                notification.Identifier.HasValue
                    ? string.Format(CultureInfo.InvariantCulture, SystemForCrossDomainIdentityManagementServiceResources.MonitorCorrelationIdentifierPrefixTemplate, notification.Identifier)
                    : string.Empty;

            string userId = string.IsNullOrWhiteSpace(ExecutionContext.UserId) ? "anonymous" : ExecutionContext.UserId;
            string sessionId = string.IsNullOrWhiteSpace(ExecutionContext.SessionId) ? "n/a" : ExecutionContext.SessionId;

            string result = string.Format(
                CultureInfo.InvariantCulture,
                ConsoleMonitor.PrefixTemplate,
                effectiveMessageIdentifier,
                effectiveCorrelationIdentifier,
                Thread.CurrentThread.ManagedThreadId,
                userId,
                sessionId);

            return result;
        }

        /// <summary>
        /// Writes a log entry consisting of the given <paramref name="messageTemplate"/> formatted
        /// with <paramref name="messageArgs"/>, prefixed with <paramref name="prefix"/>, and
        /// suffixed with the current stack trace.
        /// </summary>
        private static void WriteWithContext(string prefix, string messageTemplate, params object[] messageArgs)
        {
            // Add the prefix as the first format argument expected by all MonitorOutput* templates.
            object[] completeArgs = new object[1 + (messageArgs?.Length ?? 0)];
            completeArgs[0] = prefix;
            if (messageArgs != null && messageArgs.Length > 0)
            {
                Array.Copy(messageArgs, 0, completeArgs, 1, messageArgs.Length);
            }

            string body = string.Format(CultureInfo.InvariantCulture, messageTemplate, completeArgs);

            string output = string.Format(
                CultureInfo.InvariantCulture,
                "{0}\nStackTrace:\n{1}\n",
                body,
                Environment.StackTrace);

            Console.WriteLine(output);
        }
        #endregion

        #region IMonitor implementation
        public void Inform(IInformationNotification notification)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            WriteWithContext(
                ComposePrefix(notification),
                SystemForCrossDomainIdentityManagementServiceResources.MonitorOutputInformationTemplate,
                notification.Message,
                notification.Verbose);
        }

        public void Report(IExceptionNotification notification)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            WriteWithContext(
                ComposePrefix(notification),
                SystemForCrossDomainIdentityManagementServiceResources.MonitorOutputExceptionTemplate,
                notification.Message,
                notification.Critical);
        }

        public void Warn(Notification<Exception> notification)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            WriteWithContext(
                ComposePrefix(notification),
                SystemForCrossDomainIdentityManagementServiceResources.MonitorOutputTemplate,
                notification.Message);
        }

        public void Warn(Notification<string> notification)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            WriteWithContext(
                ComposePrefix(notification),
                SystemForCrossDomainIdentityManagementServiceResources.MonitorOutputTemplate,
                notification.Message);
        }
        #endregion
    }
}
