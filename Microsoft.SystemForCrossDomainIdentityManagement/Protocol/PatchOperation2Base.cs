//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Globalization;
    using System.Runtime.Serialization;
    using System.Diagnostics; // For high-resolution timing

    [DataContract]
    public abstract class PatchOperation2Base : IPatchOperation2Base
    {
        private const string Template = "{0} {1}";

        private OperationName name;
        private string operationName;

        private IPath path;
        [DataMember(Name = ProtocolAttributeNames.Path, Order = 1)]
        private string pathExpression;

        // Static monitor instance so this class can log even when created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected PatchOperation2Base()
        {
        }

        protected PatchOperation2Base(OperationName operationName, string pathExpression)
        {
            // Begin logging for constructor execution
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"{nameof(PatchOperation2Base)} constructor started. Parameters: operationName={operationName}, pathExpression={pathExpression}",
                    correlationIdentifier: null,
                    identifier: null));

            try
            {
                if (string.IsNullOrWhiteSpace(pathExpression))
                {
                    throw new ArgumentNullException(nameof(pathExpression));
                }

                this.Name = operationName;
                this.Path = Microsoft.SCIM.Path.Create(pathExpression);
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
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"{nameof(PatchOperation2Base)} constructor finished. Duration: {stopwatch.Elapsed}. Exception: {(caughtException == null ? "none" : caughtException.Message)}",
                        correlationIdentifier: null,
                        identifier: null));
            }
        }

        public OperationName Name
        {
            get
            {
                return this.name;
            }

            set
            {
                this.name = value;
                this.operationName = Enum.GetName(typeof(OperationName), value);
            }
        }

        // It's the value of 'op' parameter within the json of request body.
        [DataMember(Name = ProtocolAttributeNames.Patch2Operation, Order = 0)]
        public string OperationName
        {
            get
            {
                return this.operationName;
            }

            set
            {
                if (!Enum.TryParse(value, true, out this.name))
                {
                    throw new NotSupportedException();
                }

                this.operationName = value;
            }
        }

        public IPath Path
        {
            get
            {
                if (null == this.path && !string.IsNullOrWhiteSpace(this.pathExpression))
                {
                    this.path = Microsoft.SCIM.Path.Create(this.pathExpression);
                }

                return this.path;
            }

            set
            {
                this.pathExpression = value?.ToString();
                this.path = value;
            }
        }

        public override string ToString()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"{nameof(PatchOperation2Base)}.{nameof(ToString)} started.",
                    correlationIdentifier: null,
                    identifier: null));

            try
            {
                string result =
                    string.Format(
                        CultureInfo.InvariantCulture,
                        PatchOperation2Base.Template,
                        this.operationName,
                        this.pathExpression);
                return result;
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
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"{nameof(PatchOperation2Base)}.{nameof(ToString)} finished. Duration: {stopwatch.Elapsed}. Exception: {(caughtException == null ? "none" : caughtException.Message)}",
                        correlationIdentifier: null,
                        identifier: null));
            }
        }
    }
}
