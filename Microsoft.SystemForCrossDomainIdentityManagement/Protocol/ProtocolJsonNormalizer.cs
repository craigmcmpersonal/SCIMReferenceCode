//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using System.Diagnostics;

    public sealed class ProtocolJsonNormalizer : JsonNormalizerTemplate
    {
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private IReadOnlyCollection<string> attributeNames;

        public override IReadOnlyCollection<string> AttributeNames
        {
            get
            {
                IReadOnlyCollection<string> result =
                    LazyInitializer.EnsureInitialized<IReadOnlyCollection<string>>(
                        ref this.attributeNames,
                        ProtocolJsonNormalizer.CollectAttributeNames);
                return result;
            }
        }

        private static IReadOnlyCollection<string> CollectAttributeNames()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ProtocolJsonNormalizer)}.{nameof(CollectAttributeNames)} started", string.Empty));
            try
            {
                Type attributeNamesType = typeof(ProtocolAttributeNames);
                IReadOnlyCollection<FieldInfo> members = attributeNamesType.GetFields(BindingFlags.Public | BindingFlags.Static);
                IReadOnlyCollection<string> protocolAttributeNames =
                    members
                    .Select(
                        (FieldInfo item) =>
                            item.GetValue(null))
                    .Cast<string>()
                    .ToArray();
                IReadOnlyCollection<string> result =
                    new JsonNormalizer()
                    .AttributeNames
                    .Union(protocolAttributeNames)
                    .ToArray();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ProtocolJsonNormalizer)}.{nameof(CollectAttributeNames)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}