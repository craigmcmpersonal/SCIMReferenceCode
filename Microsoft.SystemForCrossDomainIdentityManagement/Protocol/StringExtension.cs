//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Diagnostics; // Added for timing
    using Microsoft.Extensions.DependencyInjection; // Added for resolving IMonitor
    using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor

    internal static class StringExtension
    {
        private const string PatternEscapedDoubleQuote = @"\\*" + StringExtension.QuoteDouble;
        private const string PatternEscapedSingleQuote = @"\\*" + StringExtension.QuoteSingle;
        private const string QuoteDouble = "\"";
        private const string QuoteSingle = "'";

        private static readonly Lazy<Regex> ExpressionEscapedDoubleQuote =
            new Lazy<Regex>(
                () =>
                    new Regex(StringExtension.PatternEscapedDoubleQuote, RegexOptions.Compiled | RegexOptions.CultureInvariant));
        private static readonly Lazy<Regex> ExpressionEscapedSingleQuote =
            new Lazy<Regex>(
                () =>
                    new Regex(StringExtension.PatternEscapedSingleQuote, RegexOptions.Compiled | RegexOptions.CultureInvariant));

        public static string Unquote(this string input)
        {
            // -------------------------------------------------------------
            // Detailed logging injected at entry and exit of Unquote
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Attempt to resolve IMonitor lazily so that logging issues do not
            // impact the business logic if resolution fails.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "StringExtension.Unquote started – input={0}",
                        correlationIdentifier,
                        null,
                        string.IsNullOrEmpty(input) ? "<null or empty>" : input));
            }

            string result = null;
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    result = input;
                }
                else
                {
                    int indexQuoteDouble = input.Trim().IndexOf(StringExtension.QuoteDouble, 0, StringComparison.OrdinalIgnoreCase);
                    int indexQuoteSingle = input.Trim().IndexOf(StringExtension.QuoteSingle, 0, StringComparison.OrdinalIgnoreCase);
                    Regex expression;
                    if (0 == indexQuoteDouble)
                    {
                        expression = StringExtension.ExpressionEscapedDoubleQuote.Value;
                    }
                    else if (0 == indexQuoteSingle)
                    {
                        expression = StringExtension.ExpressionEscapedSingleQuote.Value;
                    }
                    else
                    {
                        result = input;
                        expression = null; // set to null to avoid compiler warning
                    }

                    if (result == null) // continue processing only if necessary
                    {
                        MatchCollection matches = expression.Matches(input);
                        if (matches.Count <= 0)
                        {
                            result = input;
                        }
                        else
                        {
                            StringBuilder buffer = new StringBuilder(input);
                            for (int matchIndex = matches.Count - 1; matchIndex >= 0; matchIndex--)
                            {
                                Match match = matches[matchIndex];
                                int index = match.Index;
                                buffer.Remove(index, 1);
                            }
                            result = buffer.ToString();
                        }
                    }
                }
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
                            "StringExtension.Unquote finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }

            return result;
        }
    }
}