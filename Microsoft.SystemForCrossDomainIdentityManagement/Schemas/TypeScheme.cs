//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Diagnostics;

    [DataContract]
    public sealed class TypeScheme : Resource
    {
        private List<AttributeScheme> attributes;
        private IReadOnlyCollection<AttributeScheme> attributesWrapper;

        private object thisLock;

        public TypeScheme()
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(TypeScheme)} constructor."));
            Exception __exception = null;
            try
            {
                this.OnInitialization();
                this.OnInitialized();
                this.AddSchema(SchemaIdentifiers.Core2Schema);
                this.Metadata =
                    new Core2Metadata()
                    {
                        ResourceType = Types.Schema
                    };
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(TypeScheme)} constructor in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        [DataMember(Name = AttributeNames.Attributes, Order = 0)]
        public IReadOnlyCollection<AttributeScheme> Attributes => this.attributesWrapper;

        [DataMember(Name = AttributeNames.Name)]
        public string Name
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.Description)]
        public string Description
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.Metadata)]
        public Core2Metadata Metadata
        {
            get;
            set;
        }

        public void AddAttribute(AttributeScheme attribute)
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(AddAttribute)} with parameter attribute.Name={attribute?.Name}."));
            Exception __exception = null;
            try
            {
                if (null == attribute)
                {
                    throw new ArgumentNullException(nameof(attribute));
                }

                Func<bool> containsFunction =
                    new Func<bool>(
                            () =>
                                this
                                .attributes
                                .Any(
                                    (AttributeScheme item) =>
                                        string.Equals(item.Name, attribute.Name, StringComparison.OrdinalIgnoreCase)));


                if (!containsFunction())
                {
                    lock (this.thisLock)
                    {
                        if (!containsFunction())
                        {
                            this.attributes.Add(attribute);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(AddAttribute)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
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
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(OnInitialization)}."));
            Exception __exception = null;
            try
            {
                this.thisLock = new object();
                this.attributes = new List<AttributeScheme>();
            }
            catch (Exception ex)
            {
                __exception = ex;
                __monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                __stopwatch.Stop();
                string __message = $"Finished execution of {nameof(OnInitialization)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        private void OnInitialized()
        {
            this.attributesWrapper = this.attributes.AsReadOnly();
        }  
    }
}
