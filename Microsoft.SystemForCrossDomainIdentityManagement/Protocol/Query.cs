//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Globalization;
    using System.Linq;
    using System.Web;
    using System.Diagnostics;

    public sealed class Query : IQuery
    {
        private const string AttributeNameSeparator = ",";

        public IReadOnlyCollection<IFilter> AlternateFilters
        {
            get;
            set;
        }

        public IReadOnlyCollection<string> ExcludedAttributePaths
        {
            get;
            set;
        }

        public IPaginationParameters PaginationParameters
        {
            get;
            set;
        }

        public string Path
        {
            get;
            set;
        }

        public IReadOnlyCollection<string> RequestedAttributePaths
        {
            get;
            set;
        }

        public string Compose()
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(Compose)}."));
            Exception __exception = null;
            try
            {
                string result = this.ToString();
                return result;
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
                string __message = $"Finished execution of {nameof(Compose)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        private static Filter Clone(IFilter filter, Dictionary<string, string> placeHolders)
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(Clone)} with parameters filter.AttributePath={filter?.AttributePath}."));
            Exception __exception = null;
            try
            {
                string placeHolder = Guid.NewGuid().ToString();
                placeHolders.Add(placeHolder, filter.ComparisonValueEncoded);
                Filter result = new Filter(filter.AttributePath, filter.FilterOperator, placeHolder);
                if (filter.AdditionalFilter != null)
                {
                    result.AdditionalFilter = Query.Clone(filter.AdditionalFilter, placeHolders);
                }
                return result;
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
                string __message = $"Finished execution of {nameof(Clone)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }

        public override string ToString()
        {
            var __monitor = new ConsoleMonitor();
            var __stopwatch = Stopwatch.StartNew();
            __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Begin execution of {nameof(ToString)}."));
            Exception __exception = null;
            try
            {
                NameValueCollection parameters = HttpUtility.ParseQueryString(string.Empty);

                if (true == this.RequestedAttributePaths?.Any())
                {
                    IReadOnlyCollection<string> encodedPaths = this.RequestedAttributePaths.Encode();
                    string requestedAttributes =
                        string.Join(Query.AttributeNameSeparator, encodedPaths);
                    parameters.Add(QueryKeys.Attributes, requestedAttributes);
                }

                if (true == this.ExcludedAttributePaths?.Any())
                {
                    IReadOnlyCollection<string> encodedPaths = this.ExcludedAttributePaths.Encode();
                    string excludedAttributes =
                        string.Join(Query.AttributeNameSeparator, encodedPaths);
                    parameters.Add(QueryKeys.ExcludedAttributes, excludedAttributes);
                }

                Dictionary<string, string> placeHolders;
                if (true == this.AlternateFilters?.Any())
                {
                    placeHolders = new Dictionary<string, string>(this.AlternateFilters.Count);
                    IReadOnlyCollection<IFilter> clones =
                        this.AlternateFilters
                        .Select(
                            (IFilter item) =>
                                Query.Clone(item, placeHolders))
                        .ToArray();
                    string filters = Filter.ToString(clones);
                    NameValueCollection filterParameters = HttpUtility.ParseQueryString(filters);
                    foreach (string key in filterParameters.AllKeys)
                    {
                        parameters.Add(key, filterParameters[key]);
                    }
                }
                else
                {
                    placeHolders = new Dictionary<string, string>();
                }

                if (this.PaginationParameters != null)
                {
                    if (this.PaginationParameters.StartIndex.HasValue)
                    {
                        string startIndex =
                            this
                            .PaginationParameters
                            .StartIndex
                            .Value
                            .ToString(CultureInfo.InvariantCulture);
                        parameters.Add(QueryKeys.StartIndex, startIndex);
                    }

                    if (this.PaginationParameters.Count.HasValue)
                    {
                        string count =
                            this
                            .PaginationParameters
                            .Count
                            .Value
                            .ToString(CultureInfo.InvariantCulture);
                        parameters.Add(QueryKeys.Count, count);
                    }
                }

                string result = parameters.ToString();
                foreach (KeyValuePair<string, string> placeholder in placeHolders)
                {
                    result = result.Replace(placeholder.Key, placeholder.Value, StringComparison.InvariantCulture);
                }
                return result;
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
                string __message = $"Finished execution of {nameof(ToString)} in {__stopwatch.Elapsed.TotalMilliseconds} ms. ExceptionOccurred={(__exception != null)}";
                if (__exception != null)
                {
                    __message += $", Exception: {__exception.Message}";
                }
                __monitor.Inform(InformationNotificationFactory.Instance.CreateNotification(__message));
            }
        }
    }
}