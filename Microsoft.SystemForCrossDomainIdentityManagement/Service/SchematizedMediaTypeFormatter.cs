// Copyright (c) Microsoft Corporation.// Licensed under the MIT license.

namespace Microsoft.SCIM
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Formatting;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Web.Http;
    using System.Diagnostics;

    public sealed class SchematizedMediaTypeFormatter : MediaTypeFormatter
    {
        private static readonly Encoding Encoding = Encoding.UTF8;

        // Static monitor instance so static helpers and the constructor can emit logs
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        private static readonly Lazy<MediaTypeHeaderValue> MediaTypeHeaderJavaWebToken =
            new Lazy<MediaTypeHeaderValue>(
                () =>
                    new MediaTypeHeaderValue(MediaTypes.JavaWebToken));

        private static readonly Lazy<MediaTypeHeaderValue> MediaTypeHeaderJson =
            new Lazy<MediaTypeHeaderValue>(
                () =>
                    new MediaTypeHeaderValue(MediaTypes.Json));

        private static readonly Lazy<MediaTypeHeaderValue> MediaTypeHeaderProtocol =
            new Lazy<MediaTypeHeaderValue>(
                () =>
                    new MediaTypeHeaderValue(MediaTypes.Protocol));

        private static readonly Lazy<MediaTypeHeaderValue> MediaTypeHeaderStream =
            new Lazy<MediaTypeHeaderValue>(
                () =>
                    new MediaTypeHeaderValue(MediaTypes.Stream));

        public SchematizedMediaTypeFormatter(
            IMonitor monitor,
            JsonDeserializingFactory<Schematized> deserializingFactory)
        {
            // Entry logging
            Stopwatch constructorStopwatch = Stopwatch.StartNew();
            Exception constructorException = null;
            StaticMonitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)} constructor started",
                $"monitorNull: {monitor == null}, deserializingFactoryNull: {deserializingFactory == null}"));

            try
            {
                this.Monitor = monitor ?? throw new ArgumentNullException(nameof(monitor));

                this.SupportedMediaTypes.Add(SchematizedMediaTypeFormatter.MediaTypeHeaderJavaWebToken.Value);
                this.SupportedMediaTypes.Add(SchematizedMediaTypeFormatter.MediaTypeHeaderJson.Value);
                this.SupportedMediaTypes.Add(SchematizedMediaTypeFormatter.MediaTypeHeaderProtocol.Value);
                this.SupportedMediaTypes.Add(SchematizedMediaTypeFormatter.MediaTypeHeaderStream.Value);

                this.DeserializingFactory = deserializingFactory ?? throw new ArgumentNullException(nameof(deserializingFactory));
            }
            catch (Exception ex)
            {
                constructorException = ex;
                throw;
            }
            finally
            {
                constructorStopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)} constructor finished",
                    $"duration: {constructorStopwatch.Elapsed.TotalMilliseconds} ms, exception: {(constructorException?.ToString() ?? "none")}"));
            }
        }

        private JsonDeserializingFactory<Schematized> DeserializingFactory
        {
            get;
            set;
        }

        private IMonitor Monitor
        {
            get;
            set;
        }

        private static bool CanProcessType(Type type)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(CanProcessType)} started",
                $"type: {type?.FullName ?? "null"}"));
            try
            {
                Type schematizedType = typeof(Schematized);
                bool result = schematizedType.IsAssignableFrom(type) || type == typeof(string);
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(CanProcessType)} finished",
                    $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.ToString() ?? "none")}"));
            }
        }

        public override bool CanReadType(Type type)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            this.Monitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(CanReadType)} started",
                $"type: {type?.FullName ?? "null"}"));
            try
            {
                if (null == type)
                {
                    throw new ArgumentNullException(nameof(type));
                }

                bool result = SchematizedMediaTypeFormatter.CanProcessType(type);
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();
                this.Monitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(CanReadType)} finished",
                    $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.ToString() ?? "none")}"));
            }
        }

        public override bool CanWriteType(Type type)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            this.Monitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(CanWriteType)} started",
                $"type: {type?.FullName ?? "null"}"));
            try
            {
                if (null == type)
                {
                    throw new ArgumentNullException(nameof(type));
                }

                bool result = SchematizedMediaTypeFormatter.CanProcessType(type);
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();
                this.Monitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(CanWriteType)} finished",
                    $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.ToString() ?? "none")}"));
            }
        }

        private static async Task<string> ReadFromStream(Stream readStream)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(ReadFromStream)}(static) started",
                $"readStreamNull: {readStream == null}"));
            try
            {
                if (null == readStream)
                {
                    throw new ArgumentNullException(nameof(readStream));
                }

                StreamReader reader = null;
                try
                {
                    reader = new StreamReader(readStream, SchematizedMediaTypeFormatter.Encoding);
                    string result = await reader.ReadToEndAsync().ConfigureAwait(false);
                    return result;
                }
                finally
                {
                    if (reader != null)
                    {
                        reader.Close();
                        reader = null;
                    }
                }
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(ReadFromStream)}(static) finished",
                    $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.ToString() ?? "none")}"));
            }
        }

        private async Task<object> ReadFromStream(Type type, Stream readStream, HttpContent content)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            this.Monitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(ReadFromStream)}(instance) started",
                $"type: {type?.FullName ?? "null"}, readStreamNull: {readStream == null}"));
            try
            {
                if (null == type)
                {
                    throw new ArgumentNullException(nameof(type));
                }

                if (null == readStream)
                {
                    throw new ArgumentNullException(nameof(readStream));
                }

                if
                (
                        !typeof(IDictionary<string, object>).IsAssignableFrom(type)
                    && !typeof(Schematized).IsAssignableFrom(type)
                    && typeof(string) != type
                )
                {
                    throw new NotSupportedException(type.FullName);
                }

                string characters = await SchematizedMediaTypeFormatter.ReadFromStream(readStream).ConfigureAwait(false);
                string information = string.Concat(SystemForCrossDomainIdentityManagementServiceResources.InformationRead, characters);
                IInformationNotification notification =
                    InformationNotificationFactory.Instance.CreateNotification(
                        information,
                        null,
                        ServiceNotificationIdentifiers.SchematizedMediaTypeFormatterReadFromStream);
                this.Monitor.Inform(notification);

                if
                (
                        string.Equals(
                            content?.Headers?.ContentType?.MediaType,
                            MediaTypes.JavaWebToken,
                            StringComparison.Ordinal)
                )
                {
                    return characters;
                }

                Dictionary<string, object> json =
                    JsonFactory.Instance.Create(
                        characters,
                        this.DeserializingFactory.AcceptLargeObjects);
                if (typeof(IDictionary<string, object>).IsAssignableFrom(type))
                {
                    return json;
                }

                try
                {
                    Schematized result = this.DeserializingFactory.Create(json);
                    return result;
                }
                catch (ArgumentException)
                {
                    return new HttpResponseException(HttpStatusCode.BadRequest);
                }
                catch (NotSupportedException)
                {
                    return new HttpResponseException(HttpStatusCode.BadRequest);
                }
#pragma warning disable CA1031 // Do not catch general exception types
                catch
                {
                    return new HttpResponseException(HttpStatusCode.BadRequest);
                }
#pragma warning restore CA1031 // Do not catch general exception types
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();
                this.Monitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(ReadFromStream)}(instance) finished",
                    $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.ToString() ?? "none")}"));
            }
        }

        public override async Task<object> ReadFromStreamAsync(
            Type type,
            Stream readStream,
            HttpContent content,
            IFormatterLogger formatterLogger)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            this.Monitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(ReadFromStreamAsync)} started",
                $"type: {type?.FullName ?? "null"}, readStreamNull: {readStream == null}"));
            try
            {
                if (null == type)
                {
                    throw new ArgumentNullException(nameof(type));
                }

                if (null == readStream)
                {
                    throw new ArgumentNullException(nameof(readStream));
                }

                object result = await this.ReadFromStream(type, readStream, content).ConfigureAwait(false);
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();
                this.Monitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(ReadFromStreamAsync)} finished",
                    $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.ToString() ?? "none")}"));
            }
        }

        public override async Task<object> ReadFromStreamAsync(
            Type type,
            Stream readStream,
            HttpContent content,
            IFormatterLogger formatterLogger,
            CancellationToken cancellationToken)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            this.Monitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(ReadFromStreamAsync)}(cancellable) started",
                $"type: {type?.FullName ?? "null"}, readStreamNull: {readStream == null}"));
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                object result = await this.ReadFromStreamAsync(type, readStream, content, formatterLogger).ConfigureAwait(false);
                return result;
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();
                this.Monitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(ReadFromStreamAsync)}(cancellable) finished",
                    $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.ToString() ?? "none")}"));
            }
        }

        private async Task WriteToStream(
            Type type,
            object value,
            Stream writeStream,
            Func<byte[], Task> writeFunction)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            this.Monitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(WriteToStream)} started",
                $"type: {type?.FullName ?? "null"}, valueNull: {value == null}, writeStreamNull: {writeStream == null}"));
            try
            {
                if (null == type)
                {
                    throw new ArgumentNullException(nameof(type));
                }

                if (null == value)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                if (null == writeStream)
                {
                    throw new ArgumentNullException(nameof(writeStream));
                }

                string characters;
                if (typeof(string) == type)
                {
                    characters = (string)value;
                }
                else
                {
                    IDictionary<string, object> json;
                    if (typeof(IDictionary<string, object>).IsAssignableFrom(type))
                    {
                        json = (IDictionary<string, object>)value;
                        characters = JsonFactory.Instance.Create(json, this.DeserializingFactory.AcceptLargeObjects);
                    }
                    else if (typeof(Schematized).IsAssignableFrom(type))
                    {
                        Schematized schematized = (Schematized)value;
                        json = schematized.ToJson();
                        characters = JsonFactory.Instance.Create(json, this.DeserializingFactory.AcceptLargeObjects);
                    }
                    else
                    {
                        throw new NotSupportedException(type.FullName);
                    }
                }
                string information =
                    string.Concat(
                        SystemForCrossDomainIdentityManagementServiceResources.InformationWrote,
                        characters);
                IInformationNotification notification =
                    InformationNotificationFactory.Instance.CreateNotification(
                        information,
                        null,
                        ServiceNotificationIdentifiers.SchematizedMediaTypeFormatterWroteToStream);
                this.Monitor.Inform(notification);
                byte[] bytes = SchematizedMediaTypeFormatter.Encoding.GetBytes(characters);
                await writeFunction(bytes).ConfigureAwait(false);
                writeStream.Flush();
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();
                this.Monitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(WriteToStream)} finished",
                    $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.ToString() ?? "none")}"));
            }
        }

        public override async Task WriteToStreamAsync(
            Type type,
            object value,
            Stream writeStream,
            HttpContent content,
            TransportContext transportContext)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            this.Monitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(WriteToStreamAsync)} started",
                $"type: {type?.FullName ?? "null"}, writeStreamNull: {writeStream == null}"));
            try
            {
                if (null == type)
                {
                    throw new ArgumentNullException(nameof(type));
                }

                if (null == writeStream)
                {
                    throw new ArgumentNullException(nameof(writeStream));
                }

                Func<byte[], Task> writeFunction =
                    new Func<byte[], Task>(
                        async (byte[] buffer) =>
                            await writeStream.WriteAsync(buffer, 0, buffer.Length).ConfigureAwait(false));
                await this.WriteToStream(type, value, writeStream, writeFunction).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();
                this.Monitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(WriteToStreamAsync)} finished",
                    $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.ToString() ?? "none")}"));
            }
        }

        public override async Task WriteToStreamAsync(
            Type type,
            object value,
            Stream writeStream,
            HttpContent content,
            TransportContext transportContext,
            CancellationToken cancellationToken)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            this.Monitor.Inform(new InformationNotification(
                $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(WriteToStreamAsync)}(cancellable) started",
                $"type: {type?.FullName ?? "null"}, writeStreamNull: {writeStream == null}"));
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (null == type)
                {
                    throw new ArgumentNullException(nameof(type));
                }

                if (null == writeStream)
                {
                    throw new ArgumentNullException(nameof(writeStream));
                }

                Func<byte[], Task> writeFunction =
                    new Func<byte[], Task>(
                        async (byte[] buffer) =>
                            await writeStream.WriteAsync(buffer, 0, buffer.Length, cancellationToken).ConfigureAwait(false));
                await this.WriteToStream(type, value, writeStream, writeFunction).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw;
            }
            finally
            {
                stopwatch.Stop();
                this.Monitor.Inform(new InformationNotification(
                    $"{nameof(SchematizedMediaTypeFormatter)}.{nameof(WriteToStreamAsync)}(cancellable) finished",
                    $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.ToString() ?? "none")}"));
            }
        }
    }
}
