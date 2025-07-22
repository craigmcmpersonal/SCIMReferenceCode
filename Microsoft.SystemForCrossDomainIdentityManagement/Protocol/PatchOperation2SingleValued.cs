//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Globalization;
    using System.Runtime.Serialization;
    using System.Diagnostics;

    [DataContract]
    public sealed class PatchOperation2SingleValued : PatchOperation2Base
    {
        private const string Template = "{0}: [{1}]";

        // Static monitor instance so this class can log even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "The serialized value is consumed.")]
        [DataMember(Name = AttributeNames.Value, Order = 2)]
        private string valueValue;

        public PatchOperation2SingleValued()
        {
            IMonitor localMonitor = PatchOperation2SingleValued.StaticMonitor;
            Stopwatch stopwatch = null;
            bool exceptionThrown = false;

            if (localMonitor != null)
            {
                var entryNotification = InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(PatchOperation2SingleValued)} constructor without parameters.");
                localMonitor.Inform(entryNotification);
                stopwatch = Stopwatch.StartNew();
            }

            try
            {
                this.OnInitialization();
            }
            catch (Exception ex)
            {
                exceptionThrown = true;
                if (localMonitor != null)
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            ex,
                            correlationIdentifier: null,
                            identifier: $"{nameof(PatchOperation2SingleValued)}CtorException");
                    localMonitor.Report(notification);
                }
                throw;
            }
            finally
            {
                if (stopwatch != null)
                {
                    stopwatch.Stop();
                    var exitNotification = InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(PatchOperation2SingleValued)} constructor without parameters after {stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionThrown: {exceptionThrown}.");
                    localMonitor.Inform(exitNotification);
                }
            }
        }

        public PatchOperation2SingleValued(OperationName operationName, string pathExpression, string value)
            : base(operationName, pathExpression)
        {
            IMonitor localMonitor = PatchOperation2SingleValued.StaticMonitor;
            Stopwatch stopwatch = null;
            bool exceptionThrown = false;

            if (localMonitor != null)
            {
                var entryNotification = InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(PatchOperation2SingleValued)} constructor with parameters. operationName: {operationName}, pathExpression: {pathExpression}, value: {value}.");
                localMonitor.Inform(entryNotification);
                stopwatch = Stopwatch.StartNew();
            }

            try
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(nameof(value));
                }

                this.valueValue = value;
            }
            catch (Exception ex)
            {
                exceptionThrown = true;
                if (localMonitor != null)
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            ex,
                            correlationIdentifier: null,
                            identifier: $"{nameof(PatchOperation2SingleValued)}CtorWithParamsException");
                    localMonitor.Report(notification);
                }
                throw;
            }
            finally
            {
                if (stopwatch != null)
                {
                    stopwatch.Stop();
                    var exitNotification = InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(PatchOperation2SingleValued)} constructor with parameters after {stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionThrown: {exceptionThrown}.");
                    localMonitor.Inform(exitNotification);
                }
            }
        }

        public string Value
        {
            get
            {
                return this.valueValue;
            }
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            this.OnInitialization();
        }

        private void OnInitialization()
        {
            this.valueValue = string.Empty;
        }

        public override string ToString()
        {
            IMonitor localMonitor = PatchOperation2SingleValued.StaticMonitor;
            Stopwatch stopwatch = null;
            bool exceptionThrown = false;

            if (localMonitor != null)
            {
                var entryNotification = InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(PatchOperation2SingleValued)}.{nameof(ToString)}().");
                localMonitor.Inform(entryNotification);
                stopwatch = Stopwatch.StartNew();
            }

            try
            {
                string operation = base.ToString();
                string result =
                    string.Format(
                        CultureInfo.InvariantCulture,
                        PatchOperation2SingleValued.Template,
                        operation,
                        this.valueValue);
                return result;
            }
            catch (Exception ex)
            {
                exceptionThrown = true;
                if (localMonitor != null)
                {
                    IExceptionNotification notification =
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            ex,
                            correlationIdentifier: null,
                            identifier: $"{nameof(PatchOperation2SingleValued)}ToStringException");
                    localMonitor.Report(notification);
                }
                throw;
            }
            finally
            {
                if (stopwatch != null)
                {
                    stopwatch.Stop();
                    var exitNotification = InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(PatchOperation2SingleValued)}.{nameof(ToString)}() after {stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionThrown: {exceptionThrown}.");
                    localMonitor.Inform(exitNotification);
                }
            }
        }
    }
}
