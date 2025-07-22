//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Diagnostics;
    using System.Runtime.Serialization;

    [DataContract]
    public abstract class Core2GroupBase : GroupBase
    {
        private IDictionary<string, IDictionary<string, object>> customExtension;

        // Static monitor instance so the class can log regardless of how it is instantiated
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        protected Core2GroupBase()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(Core2GroupBase)} constructor started", string.Empty));
            try
            {
                this.AddSchema(SchemaIdentifiers.Core2Group);
                this.Metadata =
                    new Core2Metadata()
                    {
                        ResourceType = Types.Group
                    };
                this.OnInitialization();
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(Core2GroupBase)} constructor finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public virtual IReadOnlyDictionary<string, IDictionary<string, object>> CustomExtension
        {
            get
            {
                return new ReadOnlyDictionary<string, IDictionary<string, object>>(this.customExtension);
            }
        }

        [DataMember(Name = AttributeNames.Metadata)]
        public Core2Metadata Metadata
        {
            get;
            set;
        }

        public virtual void AddCustomAttribute(string key, object value)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(Core2GroupBase)}.{nameof(AddCustomAttribute)} started", $"key: {key}, valueType: {value?.GetType().Name}"));
            try
            {
                if
                (
                        key != null
                    && key.StartsWith(SchemaIdentifiers.PrefixExtension, StringComparison.OrdinalIgnoreCase)
                    && value is Dictionary<string, object> nestedObject
                )
                {
                    this.customExtension.Add(key, nestedObject);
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(Core2GroupBase)}.{nameof(AddCustomAttribute)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            this.OnInitialization();
        }

        private void OnInitialization()
        {
            this.customExtension = new Dictionary<string, IDictionary<string, object>>();
        }

        public override Dictionary<string, object> ToJson()
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(Core2GroupBase)}.{nameof(ToJson)} started", "Converting to JSON expression"));
            try
            {
                Dictionary<string, object> result = base.ToJson();

                foreach (KeyValuePair<string, IDictionary<string, object>> entry in this.CustomExtension)
                {
                    result.Add(entry.Key, entry.Value);
                }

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
                StaticMonitor.Inform(new InformationNotification($"{nameof(Core2GroupBase)}.{nameof(ToJson)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}