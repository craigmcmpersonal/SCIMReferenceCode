//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Linq;
    using System.Diagnostics;

    [DataContract]
    public sealed class AttributeScheme
    {
        private AttributeDataType dataType;
        private string dataTypeValue;
        private Mutability mutability;
        private string mutabilityValue;
        private Returned returned;
        private string returnedValue;
        private Uniqueness uniqueness;
        private string uniquenessValue;
        private List<AttributeScheme> subAttributes;
        private IReadOnlyCollection<AttributeScheme> subAttributesWrapper;
        private List<string> canonicalValues;
        private IReadOnlyCollection<string> canonicalValuesWrapper;

        private List<string> referenceTypes;
        private IReadOnlyCollection<string> referenceTypesWrapper;

        private object thisLock;

        public AttributeScheme()
        {
            // BEGIN GENERATED LOGGING
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification("Begin execution of AttributeScheme default constructor."));
            try
            {
                // Original constructor body intentionally left empty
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
                string __message = $"Finished execution of AttributeScheme default constructor in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
            // END GENERATED LOGGING
        }

        public AttributeScheme(string name, AttributeDataType type, bool plural)
        {
            // BEGIN GENERATED LOGGING
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of AttributeScheme(name={name}, type={type}, plural={plural}) constructor."));
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ArgumentNullException(nameof(name));
                }

                this.OnInitialization();
                this.OnInitialized();
                this.Name = name;
                this.DataType = type;
                this.Plural = plural;
                this.Mutability = Mutability.readWrite;
                this.Returned = Returned.@default;
                this.Uniqueness = Uniqueness.none;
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
                string __message = $"Finished execution of AttributeScheme(name={name}, type={type}, plural={plural}) constructor in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
            // END GENERATED LOGGING
        }

        [DataMember(Name = AttributeNames.CaseExact)]
        public bool CaseExact
        {
            get;
            set;
        }

        public AttributeDataType DataType
        {
            get
            {
                return this.dataType;
            }

            set
            {
                this.dataTypeValue = Enum.GetName(typeof(AttributeDataType), value);
                this.dataType = value;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Called upon serialization")]
        [DataMember(Name = AttributeNames.Type)]
#pragma warning disable IDE0051 // Remove unused private members
        private string DataTypeValue
#pragma warning restore IDE0051 // Remove unused private members
        {
            get
            {
                return this.dataTypeValue;
            }

            set
            {
                this.dataType = (AttributeDataType)Enum.Parse(typeof(AttributeDataType), value);
                this.dataTypeValue = value;
            }
        }

        [DataMember(Name = AttributeNames.Description)]
        public string Description
        {
            get;
            set;
        }

        public Mutability Mutability
        {
            get
            {
                return this.mutability;
            }

            set
            {
                this.mutabilityValue = Enum.GetName(typeof(Mutability), value);
                this.mutability = value;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Called upon serialization")]
        [DataMember(Name = AttributeNames.Mutability)]
#pragma warning disable IDE0051 // Remove unused private members
        private string MutabilityValue
#pragma warning restore IDE0051 // Remove unused private members
        {
            get
            {
                return this.mutabilityValue;
            }

            set
            {
                this.mutability = (Mutability)Enum.Parse(typeof(Mutability), value);
                this.mutabilityValue = value;
            }
        }

        [DataMember(Name = AttributeNames.Name)]
        public string Name
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.Plural)]
        public bool Plural
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.Required)]
        public bool Required
        {
            get;
            set;
        }

        public Returned Returned
        {
            get
            {
                return this.returned;
            }

            set
            {
                this.returnedValue = Enum.GetName(typeof(Returned), value);
                this.returned = value;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Called upon serialization")]
        [DataMember(Name = AttributeNames.Returned)]
#pragma warning disable IDE0051 // Remove unused private members
        private string ReturnedValue
#pragma warning restore IDE0051 // Remove unused private members
        {
            get
            {
                return this.returnedValue;
            }

            set
            {
                this.returned = (Returned)Enum.Parse(typeof(Returned), value);
                this.returnedValue = value;
            }
        }

        public Uniqueness Uniqueness
        {
            get
            {
                return this.uniqueness;
            }

            set
            {
                this.uniquenessValue = Enum.GetName(typeof(Uniqueness), value);
                this.uniqueness = value;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Called upon serialization")]
        [DataMember(Name = AttributeNames.Uniqueness)]
#pragma warning disable IDE0051 // Remove unused private members
        private string UniquenessValue
#pragma warning restore IDE0051 // Remove unused private members
        {
            get
            {
                return this.uniquenessValue;
            }

            set
            {
                this.uniqueness = (Uniqueness)Enum.Parse(typeof(Uniqueness), value);
                this.uniquenessValue = value;
            }
        }

        [DataMember(Name = AttributeNames.SubAttributes)]
        public IReadOnlyCollection<AttributeScheme> SubAttributes => this.subAttributesWrapper.Count == 0 ? null : this.subAttributesWrapper;
        
        [DataMember(Name = AttributeNames.CanonicalValues)]
        public IReadOnlyCollection<string> CanonicalValues => this.canonicalValuesWrapper.Count == 0 ? null : this.canonicalValuesWrapper;
       
        [DataMember(Name = AttributeNames.ReferenceTypes)]
        public IReadOnlyCollection<string> ReferenceTypes => this.referenceTypesWrapper.Count == 0 ? null : this.referenceTypesWrapper;
        
        public void AddSubAttribute(AttributeScheme subAttribute)
        {
            // BEGIN GENERATED LOGGING
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            string __params = $"subAttribute.Name={(subAttribute == null ? "null" : subAttribute.Name)}";
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of AddSubAttribute with {__params}."));
            try
            {
                Func<bool> containsFunction =
                    new Func<bool>(
                            () =>
                                this
                                .subAttributes
                                .Any(
                                    (AttributeScheme item) =>
                                        string.Equals(item.Name, subAttribute.Name, StringComparison.OrdinalIgnoreCase)));
                AddItemFunction(subAttribute, subAttributes, containsFunction);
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
                string __message = $"Finished execution of AddSubAttribute in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
            // END GENERATED LOGGING
        }
        public void AddCanonicalValues(string canonicalValue)
        {
            // BEGIN GENERATED LOGGING
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            string __params = $"canonicalValue={canonicalValue}";
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of AddCanonicalValues with {__params}."));
            try
            {
                Func<bool> containsFunction =
                    new Func<bool>(
                            () =>
                                this
                                .canonicalValues
                                .Any(
                                    (string item) =>
                                        string.Equals(item, canonicalValue, StringComparison.OrdinalIgnoreCase)));
                AddItemFunction(canonicalValue, canonicalValues, containsFunction);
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
                string __message = $"Finished execution of AddCanonicalValues in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
            // END GENERATED LOGGING
        }
        public void AddReferenceTypes(string referenceType)
        {
            // BEGIN GENERATED LOGGING
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            string __params = $"referenceType={referenceType}";
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of AddReferenceTypes with {__params}."));
            try
            {
                Func<bool> containsFunction =
                    new Func<bool>(
                            () =>
                                this
                                .referenceTypes
                                .Any(
                                    (string item) =>
                                        string.Equals(item, referenceType, StringComparison.OrdinalIgnoreCase)));
                AddItemFunction(referenceType, referenceTypes, containsFunction);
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
                string __message = $"Finished execution of AddReferenceTypes in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
            // END GENERATED LOGGING
        }
        private void OnInitialization()
        {
            // BEGIN GENERATED LOGGING
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification("Begin execution of OnInitialization."));
            try
            {
                this.thisLock = new object();
                this.subAttributes = new List<AttributeScheme>();
                this.canonicalValues = new List<string>();
                this.referenceTypes = new List<string>();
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
                string __message = $"Finished execution of OnInitialization in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
            // END GENERATED LOGGING
        }

        private void OnInitialized()
        {
            // BEGIN GENERATED LOGGING
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification("Begin execution of OnInitialized."));
            try
            {
                this.subAttributesWrapper = this.subAttributes.AsReadOnly();
                this.canonicalValuesWrapper = this.canonicalValues.AsReadOnly();
                this.referenceTypesWrapper = this.referenceTypes.AsReadOnly();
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
                string __message = $"Finished execution of OnInitialized in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
            // END GENERATED LOGGING
        }
        private void AddItemFunction<T>(T item, List<T> itemCollection, Func<bool> containsFunction)
        {
            // BEGIN GENERATED LOGGING
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            Exception __exception = null;
            string __params = $"item={(item == null ? "null" : item.ToString())}";
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of AddItemFunction with {__params}."));
            try
            {
                if (null == item)
                {

                    throw new ArgumentNullException(nameof(item));
                }
                if (!containsFunction())
                {
                    lock (this.thisLock)
                    {
                        if (!containsFunction())
                        {
                            itemCollection.Add(item);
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
                string __message = $"Finished execution of AddItemFunction in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
            // END GENERATED LOGGING
        }
    }
}