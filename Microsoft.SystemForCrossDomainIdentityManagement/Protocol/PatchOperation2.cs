//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Runtime.Serialization;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    [DataContract]
    public sealed class PatchOperation2 : PatchOperation2Base
    {
        private const string Template = "{0}: [{1}]";

        [DataMember(Name = AttributeNames.Value, Order = 2)]
        private List<OperationValue> values;
        private IReadOnlyCollection<OperationValue> valuesWrapper;

        public PatchOperation2()
        {
            this.OnInitialization();
            this.OnInitialized();
        }

        public PatchOperation2(OperationName operationName, string pathExpression)
            : base(operationName, pathExpression)
        {
            this.OnInitialization();
            this.OnInitialized();
        }

        public IReadOnlyCollection<OperationValue> Value
        {
            get
            {
                return this.valuesWrapper;
            }
        }

        public void AddValue(OperationValue value)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of AddValue
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve an IMonitor instance lazily. Any failure is ignored so
            // that logging infrastructure issues don't affect business logic.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            // Emit entry log if monitor is available
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "PatchOperation2.AddValue started – input value = {0}",
                        correlationIdentifier,
                        null,
                        value == null ? "null" : value.ToString()));
            }

            try
            {
                if (null == value)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                this.values.Add(value);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                if (monitor != null)
                {
                    monitor.Report(
                        ExceptionNotificationFactory.Instance.CreateNotification(
                            ex,
                            correlationIdentifier,
                            null));
                }
                throw;
            }
            finally
            {
                stopwatch.Stop();
                if (monitor != null)
                {
                    monitor.Inform(
                        InformationNotificationFactory.Instance.FormatNotification(
                            "PatchOperation2.AddValue finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }

        public static PatchOperation2 Create(OperationName operationName, string pathExpression, string value)
        {
            if (string.IsNullOrWhiteSpace(pathExpression))
            {
                throw new ArgumentNullException(nameof(pathExpression));
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentNullException(nameof(value));
            }

            OperationValue operationValue = new OperationValue();
            operationValue.Value = value;

            PatchOperation2 result = new PatchOperation2(operationName, pathExpression);
            result.AddValue(operationValue);

            return result;
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            this.OnInitialized();
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            this.OnInitialization();
        }

        private void OnInitialization()
        {
            this.values = new List<OperationValue>();
        }

        private void OnInitialized()
        {
            switch (this.values)
            {
                case List<OperationValue> valueList:
                    this.valuesWrapper = valueList.AsReadOnly();
                    break;
                default:
                    throw new NotSupportedException(SystemForCrossDomainIdentityManagementProtocolResources.ExceptionInvalidValue);
            }
        }

        public override string ToString()
        {
            string allValues = string.Join(Environment.NewLine, this.Value);
            string operation = base.ToString();
            string result =
                string.Format(
                    CultureInfo.InvariantCulture,
                    PatchOperation2.Template,
                    operation,
                    allValues);
            return result;
        }
    }
}