// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Diagnostics; // Added for precise timing
    using Microsoft.Extensions.DependencyInjection; // For resolving IMonitor
    using Microsoft.AspNetCore.Http; // For IHttpContextAccessor

    internal class UniformResourceIdentifier : IUniformResourceIdentifier
    {
        private const string AlternatePathTemplate = UniformResourceIdentifier.RegularExpressionOperatorOr + "{0}";

        private const string ArgumentNameIdentifier = "identifier";
        private const string ArgumentNameQuery = "query";

        private const string ExpressionGroupNameIdentifier = "identifier";
        private const string ExpressionGroupNameType = "type";

        private const string RegularExpressionOperatorOr = "|";

        // (?<type>(Groups|Users{0}))/?(?<identifier>[^\?]*)
        // wherein {0} will be replaced with, for example, |MyExtendedTypePath
        private const string RetrievalPatternTemplate =
            @"(?<" +
            UniformResourceIdentifier.ExpressionGroupNameType +
            @">(" +
            ProtocolConstants.PathGroups +
            UniformResourceIdentifier.RegularExpressionOperatorOr +
            ProtocolConstants.PathUsers +
            @"{0}))/?(?<" +
            UniformResourceIdentifier.ExpressionGroupNameIdentifier +
            @">[^\?]*)";

        private UniformResourceIdentifier(IResourceIdentifier identifier, IResourceQuery query)
        {
            this.Identifier = identifier ?? throw new ArgumentNullException(UniformResourceIdentifier.ArgumentNameIdentifier);
            this.Query = query ?? throw new ArgumentNullException(UniformResourceIdentifier.ArgumentNameQuery);
            this.IsQuery = null == this.Identifier || string.IsNullOrWhiteSpace(this.Identifier.Identifier);
        }

        public IResourceIdentifier Identifier
        {
            get;
            private set;
        }

        public bool IsQuery
        {
            get;
            private set;
        }

        public IResourceQuery Query
        {
            get;
            private set;
        }

        public static bool TryParse(
            Uri identifier,
            IReadOnlyCollection<IExtension> extensions,
            out IUniformResourceIdentifier parsedIdentifier)
        {
            // -----------------------------------------------------------------
            // Detailed logging injected at entry/exit of TryParse
            // -----------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Resolve IMonitor lazily to avoid constructor changes or circular deps
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            // Emit entry log with key parameters
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "UniformResourceIdentifier.TryParse started – identifier: {0}",
                        correlationIdentifier,
                        null,
                        identifier == null ? "<null>" : identifier.AbsoluteUri));
            }

            bool result = false;

            try
            {
                parsedIdentifier = null;

                if (null == identifier)
                {
                    throw new ArgumentNullException(UniformResourceIdentifier.ArgumentNameIdentifier);
                }

                IReadOnlyCollection<IExtension> effectiveExtensions =
                    extensions ?? Array.Empty<IExtension>();

                IResourceQuery query = new ResourceQuery(identifier);

                IReadOnlyCollection<string> alternatePathCollection =
                    effectiveExtensions
                    .Select(
                        (IExtension item) =>
                            string.Format(CultureInfo.InvariantCulture, UniformResourceIdentifier.AlternatePathTemplate, item.Path))
                    .ToArray();
                string alternatePaths = string.Join(string.Empty, alternatePathCollection);

                string retrievalPattern =
                    string.Format(CultureInfo.InvariantCulture, UniformResourceIdentifier.RetrievalPatternTemplate, alternatePaths);
                Regex retrievalExpression = new Regex(retrievalPattern, RegexOptions.IgnoreCase);
                Match expressionMatch = retrievalExpression.Match(identifier.AbsoluteUri);
                if (!expressionMatch.Success)
                {
                    result = false;
                    return result;
                }

                string type = expressionMatch.Groups[UniformResourceIdentifier.ExpressionGroupNameType].Value;
                if (string.IsNullOrWhiteSpace(type))
                {
                    result = false;
                    return result;
                }

                string schemaIdentifier;
                switch (type)
                {
                    case ProtocolConstants.PathGroups:
                        schemaIdentifier = SchemaIdentifiers.Core2Group;
                        break;
                    case ProtocolConstants.PathUsers:
                        schemaIdentifier = SchemaIdentifiers.Core2EnterpriseUser;
                        break;
                    default:
                        if (null == extensions)
                        {
                            result = false;
                            return result;
                        }

                        schemaIdentifier =
                            effectiveExtensions
                            .Where(
                                (IExtension item) =>
                                    string.Equals(item.Path, type, StringComparison.OrdinalIgnoreCase))
                            .Select(
                                (IExtension item) =>
                                    item.SchemaIdentifier)
                            .SingleOrDefault();
                        if (string.IsNullOrWhiteSpace(schemaIdentifier))
                        {
                            result = false;
                            return result;
                        }
                        break;
                }

                IResourceIdentifier resourceIdentifier = new ResourceIdentifier();
                resourceIdentifier.SchemaIdentifier = schemaIdentifier;

                string resourceIdentifierValue = expressionMatch.Groups[UniformResourceIdentifier.ExpressionGroupNameIdentifier].Value;
                if (!string.IsNullOrWhiteSpace(resourceIdentifierValue))
                {
                    string unescapedIdentifier = Uri.UnescapeDataString(resourceIdentifierValue);
                    resourceIdentifier.Identifier = unescapedIdentifier;
                }

                parsedIdentifier = new UniformResourceIdentifier(resourceIdentifier, query);
                result = true;
                return result;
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
                            "UniformResourceIdentifier.TryParse finished – duration {0} ms, exception: {1}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }
        }
    }
}