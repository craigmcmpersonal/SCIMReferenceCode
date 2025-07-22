// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Diagnostics;

    internal class UniformResourceIdentifier : IUniformResourceIdentifier
    {
        // Static monitor instance that can be reused across method calls
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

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
            // Start high-resolution timer as early as possible
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;

            try
            {
                // Entry log with parameter values
                StaticMonitor.Inform(
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Entering {nameof(UniformResourceIdentifier)} constructor with identifier={{identifier?.Identifier ?? "null"}}, queryType={{query?.GetType().Name ?? "null"}}"));

                // Original constructor logic
                this.Identifier = identifier ?? throw new ArgumentNullException(UniformResourceIdentifier.ArgumentNameIdentifier);
                this.Query = query ?? throw new ArgumentNullException(UniformResourceIdentifier.ArgumentNameQuery);
                this.IsQuery = null == this.Identifier || string.IsNullOrWhiteSpace(this.Identifier.Identifier);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                // Emit exception log
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                // Exit log – emitted regardless of success or failure
                stopwatch.Stop();
                StaticMonitor.Inform(
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(UniformResourceIdentifier)} constructor (duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException == null ? "none" : caughtException.Message)})"));
            }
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
            // Prepare logging constructs
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            bool methodResult = false;

            StaticMonitor.Inform(
                InformationNotificationFactory.Instance.CreateNotification(
                    $"Entering {nameof(UniformResourceIdentifier)}.{nameof(TryParse)} with identifier={{identifier}}, extensionsCount={{extensions?.Count ?? 0}}"));

            parsedIdentifier = null;

            try
            {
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
                    methodResult = false;
                    return methodResult;
                }

                string type = expressionMatch.Groups[UniformResourceIdentifier.ExpressionGroupNameType].Value;
                if (string.IsNullOrWhiteSpace(type))
                {
                    methodResult = false;
                    return methodResult;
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
                            methodResult = false;
                            return methodResult;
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
                            methodResult = false;
                            return methodResult;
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
                methodResult = true;
                return methodResult;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                // Emit exception log
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(
                    InformationNotificationFactory.Instance.CreateNotification(
                        $"Exiting {nameof(UniformResourceIdentifier)}.{nameof(TryParse)} (duration: {stopwatch.Elapsed.TotalMilliseconds} ms, success: {methodResult}, exception: {(caughtException == null ? "none" : caughtException.Message)})"));
            }
        }
    }
}