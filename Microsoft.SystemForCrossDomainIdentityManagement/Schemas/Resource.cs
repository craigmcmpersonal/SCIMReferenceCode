//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

using System;
using System.Runtime.Serialization;
using System.Diagnostics; // For Stopwatch
using Microsoft.Extensions.DependencyInjection; // For GetRequiredService
using Microsoft.AspNetCore.Http; // For IHttpContextAccessor
using Microsoft.SCIM; // For IMonitor and factories

namespace Microsoft.SCIM
{
    [DataContract]
    public abstract class Resource : Schematized
    {
        [DataMember(Name = AttributeNames.ExternalIdentifier, IsRequired = false, EmitDefaultValue = false)]
        public string ExternalIdentifier
        {
            get;
            set;
        }

        [DataMember(Name = AttributeNames.Identifier)]
        public string Identifier
        {
            get;
            set;
        }

        public virtual bool TryGetIdentifier(Uri baseIdentifier, out Uri identifier)
        {
            // -------------------------------------------------------------
            // Injected detailed logging at entry/exit of TryGetIdentifier
            // -------------------------------------------------------------
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            IMonitor monitor = null;
            string correlationIdentifier = Guid.NewGuid().ToString();

            // Lazily resolve an IMonitor instance – ignore failures so that
            // logging issues do not affect business logic execution.
            try
            {
                IHttpContextAccessor httpContextAccessor = new HttpContextAccessor();
                monitor = httpContextAccessor.HttpContext?.RequestServices?.GetRequiredService<IMonitor>();
            }
            catch
            {
                monitor = null;
            }

            // Emit entry log if monitor is available
            if (monitor != null)
            {
                monitor.Inform(
                    InformationNotificationFactory.Instance.FormatNotification(
                        "Resource.TryGetIdentifier started – baseIdentifier = {0}",
                        correlationIdentifier,
                        null,
                        baseIdentifier == null ? "null" : baseIdentifier.ToString()));
            }

            bool returnValue = false;
            identifier = null;

            try
            {
                // Original implementation – still trivial but now encapsulated
                identifier = null;
                returnValue = false;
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
                            "Resource.TryGetIdentifier finished – duration {0} ms, return value = {1}, exception = {2}",
                            correlationIdentifier,
                            null,
                            stopwatch.Elapsed.TotalMilliseconds,
                            returnValue,
                            caughtException != null ? caughtException.Message : "none"));
                }
            }

            return returnValue;
        }

        public virtual bool TryGetPathIdentifier(out Uri pathIdentifier)
        {
            pathIdentifier = null;
            return false;
        }
    }
}