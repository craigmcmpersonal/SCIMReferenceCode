//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.SCIM
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

    public abstract class PatchRequest2DeserializingFactory<TPatchRequest, TOperation> :
        ProtocolJsonDeserializingFactory<TPatchRequest>,
        ISchematizedJsonDeserializingFactory<TPatchRequest>
        where TOperation : PatchOperation2Base
        where TPatchRequest : PatchRequest2Base<TOperation>
    {
        // Static monitor instance so this factory can emit logs even though it is created manually (outside DI)
        private static readonly IMonitor StaticMonitor = new ConsoleMonitor();

        public override TPatchRequest Create(IReadOnlyDictionary<string, object> json)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(PatchRequest2DeserializingFactory<TPatchRequest, TOperation>)}.{nameof(Create)} started", $"jsonCount: {json?.Count}"));            
            try
            {
                Dictionary<string, object> normalized =
                    this.Normalize(json)
                    .ToDictionary(
                        (KeyValuePair<string, object> item) => item.Key,
                        (KeyValuePair<string, object> item) => item.Value);
                if (normalized.TryGetValue(ProtocolAttributeNames.Operations, out object operations))
                {
                    normalized.Remove(ProtocolAttributeNames.Operations);
                }
                TPatchRequest result = base.Create(normalized);
                if (operations != null)
                {
                    IReadOnlyCollection<PatchOperation2Base> patchOperations =
                        PatchRequest2DeserializingFactory<TPatchRequest, TOperation>.Deserialize(operations);
                    foreach (PatchOperation2Base patchOperation in patchOperations)
                    {
                        result.AddOperation(patchOperation as TOperation);
                    }
                }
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(PatchRequest2DeserializingFactory<TPatchRequest, TOperation>)}.{nameof(Create)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private static bool TryDeserialize(Dictionary<string, object> json, out PatchOperation2Base operation)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(PatchRequest2DeserializingFactory<TPatchRequest, TOperation>)}.{nameof(TryDeserialize)} started", $"jsonCount: {json?.Count}"));
            try
            {
                operation = null;
                if (null == json)
                {
                    throw new ArgumentNullException(nameof(json));
                }

                if (!json.TryGetValue(AttributeNames.Value, out object value))
                {
                    return false;
                }

                switch (value)
                {
                    case string scalar:
                        operation = new PatchOperation2SingleValuedJsonDeserializingFactory().Create(json);
                        return true;
                    case ArrayList _:
                    case object _:
                        operation = new PatchOperation2JsonDeserializingFactory().Create(json);
                        return true;
                    default:
                        string unsupported = value.GetType().FullName;
                        throw new NotSupportedException(unsupported);
                }
            }
            catch (Exception ex)
            {
                caughtException = ex;
                // Ensure operation is assigned to avoid compiler error in catch scope
                operation = null;
                StaticMonitor.Report(new ExceptionNotification(ex));
                throw;
            }
            finally
            {
                stopwatch.Stop();
                StaticMonitor.Inform(new InformationNotification($"{nameof(PatchRequest2DeserializingFactory<TPatchRequest, TOperation>)}.{nameof(TryDeserialize)} finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private static IReadOnlyCollection<PatchOperation2Base> Deserialize(ArrayList operations)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(PatchRequest2DeserializingFactory<TPatchRequest, TOperation>)}.{nameof(Deserialize)} ({nameof(ArrayList)}) started", $"operationsCount: {operations?.Count}"));
            try
            {
                if (null == operations)
                {
                    throw new ArgumentNullException(nameof(operations));
                }

                List<PatchOperation2Base> result = new List<PatchOperation2Base>(operations.Count);
                foreach (Dictionary<string, object> json in operations)
                {
                    if
                    (
                        PatchRequest2DeserializingFactory<TPatchRequest, TOperation>.TryDeserialize(
                            json,
                            out PatchOperation2Base patchOperation)
                    )
                    {
                        result.Add(patchOperation);
                    }
                }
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(PatchRequest2DeserializingFactory<TPatchRequest, TOperation>)}.{nameof(Deserialize)} ({nameof(ArrayList)}) finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private static IReadOnlyCollection<PatchOperation2Base> Deserialize(object[] operations)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(PatchRequest2DeserializingFactory<TPatchRequest, TOperation>)}.{nameof(Deserialize)} (object[]) started", $"operationsLength: {operations?.Length}"));
            try
            {
                if (null == operations)
                {
                    throw new ArgumentNullException(nameof(operations));
                }

                List<PatchOperation2Base> result = new List<PatchOperation2Base>(operations.Length);
                foreach (Dictionary<string, object> json in operations)
                {
                    if
                    (
                        PatchRequest2DeserializingFactory<TPatchRequest, TOperation>.TryDeserialize(
                            json,
                            out PatchOperation2Base patchOperation)
                    )
                    {
                        result.Add(patchOperation);
                    }
                }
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(PatchRequest2DeserializingFactory<TPatchRequest, TOperation>)}.{nameof(Deserialize)} (object[]) finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }

        private static IReadOnlyCollection<PatchOperation2Base> Deserialize(object operations)
        {
            var stopwatch = Stopwatch.StartNew();
            Exception caughtException = null;
            StaticMonitor.Inform(new InformationNotification($"{nameof(PatchRequest2DeserializingFactory<TPatchRequest, TOperation>)}.{nameof(Deserialize)} (object) started", $"operationsType: {operations?.GetType().FullName}"));
            try
            {
                IReadOnlyCollection<PatchOperation2Base> result;
                switch (operations)
                {
                    case ArrayList list:
                        result = PatchRequest2DeserializingFactory<TPatchRequest, TOperation>.Deserialize(list);
                        return result;
                    case object[] array:
                        result = PatchRequest2DeserializingFactory<TPatchRequest, TOperation>.Deserialize(array);
                        return result;
                    default:
                        string unsupported = operations.GetType().FullName;
                        throw new NotSupportedException(unsupported);
                }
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
                StaticMonitor.Inform(new InformationNotification($"{nameof(PatchRequest2DeserializingFactory<TPatchRequest, TOperation>)}.{nameof(Deserialize)} (object) finished", $"duration: {stopwatch.Elapsed.TotalMilliseconds} ms, exception: {(caughtException?.Message ?? "none")}"));
            }
        }
    }
}