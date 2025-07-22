//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Globalization;
    using System.Diagnostics; // Added for detailed duration measurement

    public sealed class ResourceIdentifier : IResourceIdentifier
    {
        // Static monitor instance so this class can emit logs even when not created via DI
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public ResourceIdentifier()
        {
            // Emit entry log and initialise stopwatch for duration measurement
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ResourceIdentifier)} parameterless constructor started", string.Empty));
            try
            {
                // Original constructor body was empty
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ResourceIdentifier)} parameterless constructor finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public ResourceIdentifier(string schemaIdentifier, string resourceIdentifier)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(ResourceIdentifier)} constructor started", $"schemaIdentifier: {schemaIdentifier}, resourceIdentifier: {resourceIdentifier}"));
            try
            {
                if (string.IsNullOrWhiteSpace(schemaIdentifier))
                {
                    throw new ArgumentNullException(nameof(schemaIdentifier));
                }

                if (string.IsNullOrWhiteSpace(resourceIdentifier))
                {
                    throw new ArgumentNullException(nameof(resourceIdentifier));
                }

                this.SchemaIdentifier = schemaIdentifier;
                this.Identifier = resourceIdentifier;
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(ResourceIdentifier)} constructor finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public string Identifier
        {
            get;
            set;
        }

        public string SchemaIdentifier
        {
            get;
            set;
        }

        public override bool Equals(object obj)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(Equals)}", $"obj: {obj}"));
            try
            {
                if (obj == null)
                {
                    return false;
                }

                IResourceIdentifier otherIdentifier = obj as IResourceIdentifier;
                if (null == otherIdentifier)
                {
                    return false;
                }

                if (!string.Equals(this.SchemaIdentifier, otherIdentifier.SchemaIdentifier, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (!string.Equals(this.Identifier, otherIdentifier.Identifier, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                return true;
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
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(Equals)}", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override int GetHashCode()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(GetHashCode)}", string.Empty));
            try
            {
                int identifierCode = string.IsNullOrWhiteSpace(this.Identifier) ? 0 : this.Identifier.GetHashCode(StringComparison.InvariantCulture);
                int schemaIdentifierCode = string.IsNullOrWhiteSpace(this.SchemaIdentifier) ? 0 : this.SchemaIdentifier.GetHashCode(StringComparison.InvariantCulture);
                int result = identifierCode ^ schemaIdentifierCode;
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
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(GetHashCode)}", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        public override string ToString()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"Entering {nameof(ToString)}", string.Empty));
            try
            {
                string result =
                    string.Format(
                        CultureInfo.InvariantCulture,
                        SystemForCrossDomainIdentityManagementProtocolResources.ResourceIdentifierTemplate,
                        this.SchemaIdentifier,
                        this.Identifier);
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
                StaticMonitor.Inform(new InformationNotification($"Exiting {nameof(ToString)}", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}