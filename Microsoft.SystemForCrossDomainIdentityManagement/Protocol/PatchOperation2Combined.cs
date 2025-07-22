//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Globalization;
    using System.Linq;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;

    [DataContract]
    public sealed class PatchOperation2Combined : PatchOperation2Base
    {
        private const string Template = "{0}: [{1}]";

        [DataMember(Name = AttributeNames.Value, Order = 2)]
        private object values;

        // Static monitor instance so this class can emit logs even when it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public PatchOperation2Combined()
        {
            // Constructor is intentionally empty. Per logging guidance we skip instrumentation for methods with no statements.
        }

        public PatchOperation2Combined(OperationName operationName, string pathExpression)
            : base(operationName, pathExpression)
        {
            // The logic is completely in the base constructor – skipping instrumentation to honour the "single statement" guidance.
        }

        public static PatchOperation2Combined Create(OperationName operationName, string pathExpression, string value)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(PatchOperation2Combined)}.{nameof(Create)} started",
                    $"operationName: {operationName}, pathExpression: {pathExpression}, value: {value}"));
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

                PatchOperation2Combined result = new PatchOperation2Combined(operationName, pathExpression);
                result.Value = JsonConvert.SerializeObject(operationValue);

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
                    new InformationNotification(
                        $"{nameof(PatchOperation2Combined)}.{nameof(Create)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public string Value
        {
            get
            {
                if (this.values == null)
                {
                    return null;
                }

                string result = JsonConvert.SerializeObject(this.values);
                return result;
            }

            set
            {
                this.values = value;
            }
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(PatchOperation2Combined)}.{nameof(OnDeserialized)} started",
                    string.Empty));
            try
            {
                if (this.Value == null)
                {
                    if
                    (
                        this?.Path?.AttributePath != null &&
                        this.Path.AttributePath.Contains(AttributeNames.Members, StringComparison.OrdinalIgnoreCase) &&
                        this.Name == SCIM.OperationName.Remove &&
                        this.Path?.SubAttributes?.Count == 1
                    )
                    {
                        this.Value = this.Path.SubAttributes.First().ComparisonValue;
                        IPath path = SCIM.Path.Create(AttributeNames.Members);
                        this.Path = path;
                    }
                }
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
                    new InformationNotification(
                        $"{nameof(PatchOperation2Combined)}.{nameof(OnDeserialized)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override string ToString()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(
                new InformationNotification(
                    $"{nameof(PatchOperation2Combined)}.{nameof(ToString)} started",
                    string.Empty));
            try
            {
                string allValues = string.Join(Environment.NewLine, this.Value);
                string operation = base.ToString();
                string result =
                    string.Format(
                        CultureInfo.InvariantCulture,
                        PatchOperation2Combined.Template,
                        operation,
                        allValues);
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
                    new InformationNotification(
                        $"{nameof(PatchOperation2Combined)}.{nameof(ToString)} finished",
                        $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}