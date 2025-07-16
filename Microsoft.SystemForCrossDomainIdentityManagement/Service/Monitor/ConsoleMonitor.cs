// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Diagnostics;
    using System.Globalization;
    using System.Threading;

    /// <summary>
    /// Default implementation of <see cref="IMonitor"/> that writes log messages to <see cref="Console"/>.
    /// 
    /// The implementation has been enhanced so that every log entry includes:
    ///     1. The identity of the caller (RequestContext.Principal.Identity.Name or "anonymous")
    ///     2. A session / request identifier (RequestContext.SessionIdentifier or Guid.Empty)
    ///     3. The current managed thread id
    ///     4. A caller supplied correlation id (when available)
    ///     5. A condensed stack trace so that the origin of the log message can be identified quickly.
    /// </summary>
    public sealed class ConsoleMonitor : IMonitor
    {
        private const string PrefixTemplate = "{0}{1}<{2}>"; // messageId?@correlationId<managedThreadId>
        private const string ExtendedPrefixTemplate = "{0} | user:'{1}' | session:'{2}'";

        private static readonly Lazy<string> CorrelationIdentifierDefault =
            new Lazy<string>(() => Guid.Empty.ToString());

        private static string ComposePrefix<TPayload>(INotification<TPayload> notification)
        {
            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            string effectiveCorrelationIdentifier =
                string.IsNullOrWhiteSpace(notification.CorrelationIdentifier) ?
                    ConsoleMonitor.CorrelationIdentifierDefault.Value : notification.CorrelationIdentifier;

            string effectiveMessageIdentifier =
                notification.Identifier.HasValue ?
                    string.Empty : string.Format(CultureInfo.InvariantCulture, SystemForCrossDomainIdentityManagementServiceResources.MonitorCorrelationIdentifierPrefixTemplate, notification.Identifier);

            string basicPrefix =
                string.Format(
                    CultureInfo.InvariantCulture,
                    ConsoleMonitor.PrefixTemplate,
                    effectiveMessageIdentifier,
                    effectiveCorrelationIdentifier,
                    Thread.CurrentThread.ManagedThreadId);

            // Augment with user + session info which are pulled from RequestContext (populated by middleware in host).
            string user = RequestContext.Principal?.Identity?.Name ?? "anonymous";
            string session = RequestContext.SessionIdentifier ?? string.Empty;

            string result = string.Format(CultureInfo.InvariantCulture, ExtendedPrefixTemplate, basicPrefix, user, session);
            return result;
        }

        private static string GetStackTrace()
        {
            // Skip 2 frames so that the stack trace starts with the caller of the monitor rather than the monitor itself.
            var trace = new StackTrace(skipFrames: 2, fNeedFileInfo: true);
            return trace.ToString();
        }

        private static void WriteLine(string format, params object[] args)
        {
            Console.WriteLine(format, args);
            // Write the stack trace as a separate line so it remains readable.
            Console.WriteLine(GetStackTrace());
        }

        public void Inform(IInformationNotification notification)
        {
            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            string prefix = ComposePrefix<string>(notification);
            WriteLine(
                SystemForCrossDomainIdentityManagementServiceResources.MonitorOutputInformationTemplate,
                prefix,
                notification.Message,
                notification.Verbose);
        }

        public void Report(IExceptionNotification notification)
        {
            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            string prefix = ComposePrefix<Exception>(notification);
            WriteLine(
                SystemForCrossDomainIdentityManagementServiceResources.MonitorOutputExceptionTemplate,
                prefix,
                notification.Message,
                notification.Critical);
        }

        public void Warn(Notification<Exception> notification)
        {
            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            string prefix = ComposePrefix<Exception>(notification);
            WriteLine(
                SystemForCrossDomainIdentityManagementServiceResources.MonitorOutputTemplate,
                prefix,
                notification.Message);
        }

        public void Warn(Notification<string> notification)
        {
            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            string prefix = ComposePrefix<string>(notification);
            WriteLine(
                SystemForCrossDomainIdentityManagementServiceResources.MonitorOutputTemplate,
                prefix,
                notification.Message);
        }
    }
}
