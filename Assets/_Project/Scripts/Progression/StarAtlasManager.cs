using System;
using System.Collections.Generic;
using StarFishing.Fishing;

namespace StarFishing.Progression
{
    [Serializable]
    public class AtlasSpeciesEntry
    {
        public string catchId;
        public bool discovered;
        public int timesCaught;
        public float heaviestWeightKg;
        public List<MutationType> discoveredMutations = new List<MutationType>();
    }

    [Serializable]
    public class AtlasSaveData
    {
        public List<AtlasSpeciesEntry> entries = new List<AtlasSpeciesEntry>();
    }

    public struct AtlasRecordResult
    {
        public bool isNewSpecies;
        public bool isNewRecordWeight;
        public bool isNewMutation;
    }

    public class StarAtlasManager
    {
        private readonly Dictionary<string, AtlasSpeciesEntry> _entries = new Dictionary<string, AtlasSpeciesEntry>(StringComparer.Ordinal);
        private readonly List<string> _orderedIds = new List<string>();

        public int TotalSpeciesCount => _orderedIds.Count;

        public int DiscoveredSpeciesCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _orderedIds.Count; i++)
                {
                    if (_entries[_orderedIds[i]].discovered) count++;
                }
                return count;
            }
        }

        public float CompletionPercent => TotalSpeciesCount > 0
            ? (DiscoveredSpeciesCount * 100f) / TotalSpeciesCount
            : 0f;

        public int TotalUniqueMutationsDiscovered
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _orderedIds.Count; i++)
                {
                    count += _entries[_orderedIds[i]].discoveredMutations.Count;
                }
                return count;
            }
        }

        public event Action<string, bool> OnSpeciesRecorded;
        public event Action OnAtlasChanged;

        public StarAtlasManager(IEnumerable<string> registeredSpeciesIds = null)
        {
            if (registeredSpeciesIds != null)
            {
                RegisterSpecies(registeredSpeciesIds);
            }
        }

        public void RegisterSpecies(IEnumerable<string> ids)
        {
            if (ids == null) return;
            foreach (string id in ids)
            {
                if (string.IsNullOrEmpty(id) || _entries.ContainsKey(id)) continue;
                var entry = new AtlasSpeciesEntry
                {
                    catchId = id,
                    discovered = false,
                    timesCaught = 0,
                    heaviestWeightKg = 0f,
                    discoveredMutations = new List<MutationType>()
                };
                _entries[id] = entry;
                _orderedIds.Add(id);
            }
        }

        public AtlasRecordResult RecordCatch(string catchId, float weightKg, MutationType mutation)
        {
            var result = new AtlasRecordResult();
            if (string.IsNullOrEmpty(catchId)) return result;

            if (!_entries.TryGetValue(catchId, out AtlasSpeciesEntry entry))
            {
                entry = new AtlasSpeciesEntry
                {
                    catchId = catchId,
                    discoveredMutations = new List<MutationType>()
                };
                _entries[catchId] = entry;
                _orderedIds.Add(catchId);
            }

            result.isNewSpecies = !entry.discovered;
            entry.discovered = true;
            entry.timesCaught++;

            if (weightKg > entry.heaviestWeightKg)
            {
                entry.heaviestWeightKg = weightKg;
                result.isNewRecordWeight = true;
            }

            if (mutation != MutationType.None && !entry.discoveredMutations.Contains(mutation))
            {
                entry.discoveredMutations.Add(mutation);
                result.isNewMutation = true;
            }

            OnSpeciesRecorded?.Invoke(catchId, result.isNewSpecies);
            OnAtlasChanged?.Invoke();
            return result;
        }

        public bool IsDiscovered(string catchId)
        {
            return !string.IsNullOrEmpty(catchId)
                && _entries.TryGetValue(catchId, out AtlasSpeciesEntry entry)
                && entry.discovered;
        }

        public AtlasSpeciesEntry GetEntry(string catchId)
        {
            if (string.IsNullOrEmpty(catchId)) return null;
            return _entries.TryGetValue(catchId, out AtlasSpeciesEntry entry) ? entry : null;
        }

        public IReadOnlyList<AtlasSpeciesEntry> GetAllEntries()
        {
            var list = new List<AtlasSpeciesEntry>(_orderedIds.Count);
            for (int i = 0; i < _orderedIds.Count; i++)
            {
                list.Add(_entries[_orderedIds[i]]);
            }
            return list;
        }

        public AtlasSaveData CaptureSaveData()
        {
            var data = new AtlasSaveData();
            for (int i = 0; i < _orderedIds.Count; i++)
            {
                AtlasSpeciesEntry src = _entries[_orderedIds[i]];
                if (!src.discovered) continue;

                data.entries.Add(new AtlasSpeciesEntry
                {
                    catchId = src.catchId,
                    discovered = src.discovered,
                    timesCaught = src.timesCaught,
                    heaviestWeightKg = src.heaviestWeightKg,
                    discoveredMutations = new List<MutationType>(src.discoveredMutations)
                });
            }
            return data;
        }

        public void RestoreSaveData(AtlasSaveData data)
        {
            for (int i = 0; i < _orderedIds.Count; i++)
            {
                AtlasSpeciesEntry entry = _entries[_orderedIds[i]];
                entry.discovered = false;
                entry.timesCaught = 0;
                entry.heaviestWeightKg = 0f;
                entry.discoveredMutations.Clear();
            }

            if (data != null && data.entries != null)
            {
                for (int i = 0; i < data.entries.Count; i++)
                {
                    AtlasSpeciesEntry saved = data.entries[i];
                    if (saved == null || string.IsNullOrEmpty(saved.catchId)) continue;

                    if (!_entries.TryGetValue(saved.catchId, out AtlasSpeciesEntry target))
                    {
                        target = new AtlasSpeciesEntry
                        {
                            catchId = saved.catchId,
                            discoveredMutations = new List<MutationType>()
                        };
                        _entries[saved.catchId] = target;
                        _orderedIds.Add(saved.catchId);
                    }

                    target.discovered = saved.discovered;
                    target.timesCaught = Math.Max(0, saved.timesCaught);
                    target.heaviestWeightKg = Math.Max(0f, saved.heaviestWeightKg);
                    target.discoveredMutations.Clear();
                    if (saved.discoveredMutations != null)
                    {
                        for (int m = 0; m < saved.discoveredMutations.Count; m++)
                        {
                            MutationType mut = saved.discoveredMutations[m];
                            if (mut != MutationType.None && !target.discoveredMutations.Contains(mut))
                            {
                                target.discoveredMutations.Add(mut);
                            }
                        }
                    }
                }
            }

            OnAtlasChanged?.Invoke();
        }
    }
}
