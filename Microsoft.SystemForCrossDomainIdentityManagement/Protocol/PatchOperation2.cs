//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Runtime.Serialization;
    using System.Diagnostics; // For high-precision timing

    [DataContract]
    public sealed class PatchOperation2 : PatchOperation2Base
    {
        private const string Template = "{0}: [{1}]";

        [DataMember(Name = AttributeNames.Value, Order = 2)]
        private List<OperationValue> values;
        private IReadOnlyCollection<OperationValue> valuesWrapper;

        // Static monitor instance so this type can always emit logs, even when DI is unavailable
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public PatchOperation2()
        {
            // BEGIN logging wrapper
            Stopwatch __sw = Stopwatch.StartNew();
            Exception __caught = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(PatchOperation2)} ctor with no parameters.", verbose: false));
            try
            {
                this.OnInitialization();
                this.OnInitialized();
            }
            catch (Exception ex)
            {
                __caught = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                __sw.Stop();
                StaticMonitor.Inform(
                    new InformationNotification($"Exiting {nameof(PatchOperation2)} ctor (no parameters). Duration: {__sw.Elapsed.TotalMilliseconds} ms. Exception: {(__caught?.Message ?? "none")}", verbose: false));
            }
            // END logging wrapper
        }

        public PatchOperation2(OperationName operationName, string pathExpression)
            : base(operationName, pathExpression)
        {
            // BEGIN logging wrapper
            Stopwatch __sw = Stopwatch.StartNew();
            Exception __caught = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(PatchOperation2)} ctor with operationName={operationName}, pathExpression='{pathExpression}'.", verbose: false));
            try
            {
                this.OnInitialization();
                this.OnInitialized();
            }
            catch (Exception ex)
            {
                __caught = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                __sw.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(PatchOperation2)} ctor. Duration: {__sw.Elapsed.TotalMilliseconds} ms. Exception: {(__caught?.Message ?? "none")}", verbose: false));
            }
            // END logging wrapper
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
            // BEGIN logging wrapper
            Stopwatch __sw = Stopwatch.StartNew();
            Exception __caught = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(AddValue)} with value={(value == null ? "null" : value.ToString())}.", verbose: false));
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
                __caught = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                __sw.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(AddValue)}. Duration: {__sw.Elapsed.TotalMilliseconds} ms. Exception: {(__caught?.Message ?? "none")}", verbose: false));
            }
            // END logging wrapper
        }

        public static PatchOperation2 Create(OperationName operationName, string pathExpression, string value)
        {
            // BEGIN logging wrapper
            Stopwatch __sw = Stopwatch.StartNew();
            Exception __caught = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(Create)} with operationName={operationName}, pathExpression='{pathExpression}', value='{value}'.", verbose: false));
            try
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
            catch (Exception ex)
            {
                __caught = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                __sw.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(Create)}. Duration: {__sw.Elapsed.TotalMilliseconds} ms. Exception: {(__caught?.Message ?? "none")}", verbose: false));
            }
            // END logging wrapper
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
            // Single statement method – logging intentionally omitted per instructions
            this.values = new List<OperationValue>();
        }

        private void OnInitialized()
        {
            // BEGIN logging wrapper
            Stopwatch __sw = Stopwatch.StartNew();
            Exception __caught = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(OnInitialized)}.", verbose: false));
            try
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
            catch (Exception ex)
            {
                __caught = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                __sw.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(OnInitialized)}. Duration: {__sw.Elapsed.TotalMilliseconds} ms. Exception: {(__caught?.Message ?? "none")}", verbose: false));
            }
            // END logging wrapper
        }

        public override string ToString()
        {
            // BEGIN logging wrapper
            Stopwatch __sw = Stopwatch.StartNew();
            Exception __caught = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(ToString)}.", verbose: false));
            try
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
            catch (Exception ex)
            {
                __caught = ex;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                __sw.Stop();
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(ToString)}. Duration: {__sw.Elapsed.TotalMilliseconds} ms. Exception: {(__caught?.Message ?? "none")}", verbose: false));
            }
            // END logging wrapper
        }
    }
}