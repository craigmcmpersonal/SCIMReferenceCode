//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using Microsoft.IdentityModel.Tokens;
    using System.Diagnostics;

    // Implements https://tools.ietf.org/html/draft-ietf-secevent-token
    public class EventToken : IEventToken
    {
        public const string HeaderKeyAlgorithm = "alg";
        public const string JwtAlgorithmNone = "none";

        private static readonly Lazy<JwtHeader> HeaderDefault =
            new Lazy<JwtHeader>(
                () =>
                    EventToken.ComposeDefaultHeader());

        private static readonly Lazy<SecurityTokenHandler> TokenSerializer =
            new Lazy<SecurityTokenHandler>(
                    () =>
                        new JwtSecurityTokenHandler());

        // Add monitoring infrastructure
        private readonly IMonitor monitor = new ConsoleMonitor();

        private EventToken(string issuer, JwtHeader header)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(EventToken)} private ctor. Parameters: issuer={issuer}, headerAlgorithm={header?.Alg}."));
            Exception capturedException = null;
            try
            {
                if (string.IsNullOrWhiteSpace(issuer))
                {
                    throw new ArgumentNullException(nameof(issuer));
                }

                this.Issuer = issuer;
                this.Header = header ?? throw new ArgumentNullException(nameof(header));

                this.Identifier = Guid.NewGuid().ToString();
                this.IssuedAt = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(EventToken)} private ctor. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        public EventToken(string issuer, JwtHeader header, IDictionary<string, object> events)
            : this(issuer, header)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(EventToken)} ctor(issuer, header, events). Parameters: issuer={issuer}, headerAlgorithm={header?.Alg}."));
            Exception capturedException = null;
            try
            {
                this.Events = events ?? throw new ArgumentNullException(nameof(events));
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(EventToken)} ctor(issuer, header, events). Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        public EventToken(string issuer, Dictionary<string, object> events)
            : this(issuer, EventToken.HeaderDefault.Value, events)
        {
            // Constructor body delegates entirely to chained constructor.
            // A single statement so per instructions no additional logging needed here.
        }

        public EventToken(string serialized)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(EventToken)} ctor(serialized). Parameters: serializedLength={serialized?.Length}."));
            Exception capturedException = null;
            try
            {
                if (string.IsNullOrWhiteSpace(serialized))
                {
                    throw new ArgumentNullException(nameof(serialized));
                }

                JwtSecurityToken token = new JwtSecurityToken(serialized);
                this.Header = token.Header;

                this.ParseIdentifier(token.Payload);
                this.ParseIssuer(token.Payload);
                this.ParseAudience(token.Payload);
                this.ParseIssuedAt(token.Payload);
                this.ParseNotBefore(token.Payload);
                this.ParseSubject(token.Payload);
                this.ParseExpiration(token.Payload);
                this.ParseEvents(token.Payload);
                this.ParseTransaction(token.Payload);
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(EventToken)} ctor(serialized). Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        public IReadOnlyCollection<string> Audience
        {
            get;
            set;
        }

        public IDictionary<string, object> Events
        {
            get;
            private set;
        }

        public DateTime? Expiration
        {
            get;
            set;
        }

        public JwtHeader Header
        {
            get;
            private set;
        }

        public string Identifier
        {
            get;
            private set;
        }

        public DateTime IssuedAt
        {
            get;
            private set;
        }

        public string Issuer
        {
            get;
            private set;
        }

        public DateTime? NotBefore
        {
            get;
            private set;
        }

        public string Subject
        {
            get;
            set;
        }

        public string Transaction
        {
            get;
            set;
        }

        private static JwtHeader ComposeDefaultHeader()
        {
            var monitor = new ConsoleMonitor();
            var stopwatch = Stopwatch.StartNew();
            monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ComposeDefaultHeader)}."));
            Exception capturedException = null;
            try
            {
                JwtHeader result = new JwtHeader();
                result.Add(EventToken.HeaderKeyAlgorithm, EventToken.JwtAlgorithmNone);
                return result;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ComposeDefaultHeader)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        private void ParseAudience(JwtPayload payload)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ParseAudience)}."));
            Exception capturedException = null;
            try
            {
                if (null == payload)
                {
                    throw new ArgumentNullException(nameof(payload));
                }

                if (!payload.TryGetValue(EventTokenClaimTypes.Audience, out object value) || null == value)
                {
                    return;
                }

                object[] values = value as object[];
                if (null == values)
                {
                    string exceptionMessage =
                    string.Format(
                        CultureInfo.InvariantCulture,
                        SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenInvalidClaimValueTemplate,
                        EventTokenClaimTypes.Audience,
                        value);
                    throw new ArgumentException(exceptionMessage);
                }

                IReadOnlyCollection<string> audience =
                    values
                    .OfType<string>()
                    .ToArray();
                if (audience.Count != values.Length)
                {
                    string exceptionMessage =
                    string.Format(
                        CultureInfo.InvariantCulture,
                        SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenInvalidClaimValueTemplate,
                        EventTokenClaimTypes.Audience,
                        value);
                    throw new ArgumentException(exceptionMessage);
                }

                this.Audience = audience;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ParseAudience)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        private void ParseEvents(JwtPayload payload)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ParseEvents)}."));
            Exception capturedException = null;
            try
            {
                if (null == payload)
                {
                    throw new ArgumentNullException(nameof(payload));
                }

                if (!payload.TryGetValue(EventTokenClaimTypes.Events, out object value) || null == value)
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenMissingClaimTemplate,
                            EventTokenClaimTypes.Events);
                    throw new ArgumentException(exceptionMessage);
                }

                IDictionary<string, object> events = value as Dictionary<string, object>;
                if (null == events)
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenInvalidClaimValueTemplate,
                            EventTokenClaimTypes.Events,
                            value);
                    throw new ArgumentException(exceptionMessage);
                }
                this.Events = events;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ParseEvents)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        private void ParseExpiration(JwtPayload payload)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ParseExpiration)}."));
            Exception capturedException = null;
            try
            {
                if (null == payload)
                {
                    throw new ArgumentNullException(nameof(payload));
                }

                if (!payload.TryGetValue(EventTokenClaimTypes.Expiration, out object value) || null == value)
                {
                    return;
                }

                string serializedValue = value.ToString();
                if (!long.TryParse(serializedValue, out long expiration))
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenInvalidClaimValueTemplate,
                            EventTokenClaimTypes.Expiration,
                            value);
                    throw new ArgumentException(exceptionMessage);
                }

                this.Expiration = new UnixTime(expiration).ToUniversalTime();
                if (this.Expiration > DateTime.UtcNow)
                {
                    throw new SecurityTokenExpiredException(SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenExpired);
                }
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ParseExpiration)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        private void ParseIdentifier(JwtPayload payload)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ParseIdentifier)}."));
            Exception capturedException = null;
            try
            {
                if (null == payload)
                {
                    throw new ArgumentNullException(nameof(payload));
                }

                if (!payload.TryGetValue(EventTokenClaimTypes.Identifier, out object value) || null == value)
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenMissingClaimTemplate,
                            EventTokenClaimTypes.Identifier);
                    throw new ArgumentException(exceptionMessage);
                }

                string identifier = value as string;
                if (string.IsNullOrWhiteSpace(identifier))
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenInvalidClaimValueTemplate,
                            EventTokenClaimTypes.Identifier,
                            value);
                    throw new ArgumentException(exceptionMessage);
                }
                this.Identifier = identifier;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ParseIdentifier)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        private void ParseIssuedAt(JwtPayload payload)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ParseIssuedAt)}."));
            Exception capturedException = null;
            try
            {
                if (null == payload)
                {
                    throw new ArgumentNullException(nameof(payload));
                }

                if (!payload.TryGetValue(EventTokenClaimTypes.IssuedAt, out object value) || null == value)
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenMissingClaimTemplate,
                            EventTokenClaimTypes.IssuedAt);
                    throw new ArgumentException(exceptionMessage);
                }

                string serializedValue = value.ToString();
                if (!long.TryParse(serializedValue, out long issuedAt))
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenMissingClaimTemplate,
                            EventTokenClaimTypes.IssuedAt);
                    throw new ArgumentException(exceptionMessage);
                }
                this.IssuedAt = new UnixTime(issuedAt).ToUniversalTime();
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ParseIssuedAt)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        private void ParseIssuer(JwtPayload payload)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ParseIssuer)}."));
            Exception capturedException = null;
            try
            {
                if (null == payload)
                {
                    throw new ArgumentNullException(nameof(payload));
                }

                if (!payload.TryGetValue(EventTokenClaimTypes.Issuer, out object value) || null == value)
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenMissingClaimTemplate,
                            EventTokenClaimTypes.Issuer);
                    throw new ArgumentException(exceptionMessage);
                }

                string issuer = value as string;
                if (string.IsNullOrWhiteSpace(issuer))
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenInvalidClaimValueTemplate,
                            EventTokenClaimTypes.Issuer,
                            value);
                    throw new ArgumentException(exceptionMessage);
                }
                this.Issuer = issuer;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ParseIssuer)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        private void ParseNotBefore(JwtPayload payload)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ParseNotBefore)}."));
            Exception capturedException = null;
            try
            {
                if (null == payload)
                {
                    throw new ArgumentNullException(nameof(payload));
                }

                if (!payload.TryGetValue(EventTokenClaimTypes.NotBefore, out object value) || null == value)
                {
                    return;
                }

                string serializedValue = value.ToString();
                if (!long.TryParse(serializedValue, out long notBefore))
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenInvalidClaimValueTemplate,
                            EventTokenClaimTypes.NotBefore,
                            value);
                    throw new ArgumentException(exceptionMessage);
                }

                this.NotBefore = new UnixTime(notBefore).ToUniversalTime();
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ParseNotBefore)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        private void ParseSubject(JwtPayload payload)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ParseSubject)}."));
            Exception capturedException = null;
            try
            {
                if (null == payload)
                {
                    throw new ArgumentNullException(nameof(payload));
                }

                if (!payload.TryGetValue(EventTokenClaimTypes.Subject, out object value) || null == value)
                {
                    return;
                }

                string subject = value as string;
                if (null == subject)
                {
                    string exceptionMessage =
                        string.Format(
                            CultureInfo.InvariantCulture,
                            SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenInvalidClaimValueTemplate,
                            EventTokenClaimTypes.Subject,
                            value);
                    throw new ArgumentException(exceptionMessage);
                }

                this.Subject = subject;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ParseSubject)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        private void ParseTransaction(JwtPayload payload)
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ParseTransaction)}."));
            Exception capturedException = null;
            try
            {
                if (null == payload)
                {
                    throw new ArgumentNullException(nameof(payload));
                }

                if (!payload.TryGetValue(EventTokenClaimTypes.Transaction, out object value) || null == value)
                {
                    return;
                }

                string transaction = value as string;
                if (null == transaction)
                {
                    string exceptionMessage =
                    string.Format(
                        CultureInfo.InvariantCulture,
                        SystemForCrossDomainIdentityManagementSchemasResources.ExceptionEventTokenInvalidClaimValueTemplate,
                        EventTokenClaimTypes.Transaction,
                        value);
                    throw new ArgumentException(exceptionMessage);
                }

                this.Transaction = transaction;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ParseTransaction)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }

        public override string ToString()
        {
            var stopwatch = Stopwatch.StartNew();
            this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Entering {nameof(ToString)}."));
            Exception capturedException = null;
            try
            {
                JwtPayload payload = new JwtPayload();

                payload.Add(EventTokenClaimTypes.Identifier, this.Identifier);

                payload.Add(EventTokenClaimTypes.Issuer, this.Issuer);

                if (this.Audience != null && this.Audience.Any())
                {
                    string[] audience = this.Audience.ToArray();
                    payload.Add(EventTokenClaimTypes.Audience, audience);
                }

                long issuedAt = new UnixTime(this.IssuedAt).EpochTimestamp;
                payload.Add(EventTokenClaimTypes.IssuedAt, issuedAt);

                if (this.NotBefore.HasValue)
                {
                    long notBefore = new UnixTime(this.NotBefore.Value).EpochTimestamp;
                    payload.Add(EventTokenClaimTypes.NotBefore, notBefore);
                }

                if (!string.IsNullOrWhiteSpace(this.Subject))
                {
                    payload.Add(EventTokenClaimTypes.Subject, this.Subject);
                }

                if (this.Expiration.HasValue)
                {
                    long expiration = new UnixTime(this.Expiration.Value).EpochTimestamp;
                    payload.Add(EventTokenClaimTypes.Expiration, expiration);
                }

                payload.Add(EventTokenClaimTypes.Events, this.Events);

                if (!string.IsNullOrWhiteSpace(this.Transaction))
                {
                    payload.Add(EventTokenClaimTypes.Transaction, this.Transaction);
                }

                SecurityToken token = new JwtSecurityToken(this.Header, payload);
                string result = EventToken.TokenSerializer.Value.WriteToken(token);
                return result;
            }
            catch (Exception ex)
            {
                capturedException = ex;
                this.monitor.Report(ExceptionNotificationFactory.Instance.CreateNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                string exceptionMessage = capturedException == null ? "None" : capturedException.Message;
                this.monitor.Inform(InformationNotificationFactory.Instance.CreateNotification($"Exiting {nameof(ToString)}. Duration: {stopwatch.Elapsed}. Exception: {exceptionMessage}."));
            }
        }
    }
}