using System;
using System.Collections.Generic;
using StarFishing.Core;
using StarFishing.Fishing;

namespace StarFishing.Progression
{
    public class InventoryManager
    {
        private readonly string _starterRodId;
        private readonly int _maxCatchCapacity;
        private readonly List<string> _ownedRodIds = new List<string>();
        private readonly List<BaitStack> _baits = new List<BaitStack>();
        private readonly List<InventoryCatchItem> _catches = new List<InventoryCatchItem>();
        private readonly string[] _starJarSlots = new string[GameConstants.MaxStarJarDisplaySlots];

        public int Starbits { get; private set; }
        public string EquippedRodId { get; private set; }
        public string EquippedBaitId { get; private set; }
        public int MaxCatchCapacity => _maxCatchCapacity;
        public int CatchCount => _catches.Count;
        public IReadOnlyList<InventoryCatchItem> Catches => _catches;
        public IReadOnlyList<string> OwnedRodIds => _ownedRodIds;
        public IReadOnlyList<BaitStack> Baits => _baits;
        public IReadOnlyList<string> StarJarInstanceIds => _starJarSlots;

        public event Action<int> OnStarbitsChanged;
        public event Action<InventoryCatchItem> OnCatchAdded;
        public event Action<InventoryCatchItem> OnCatchRemoved;
        public event Action OnInventoryChanged;

        public InventoryManager(
            string starterRodId = "driftwood_lantern",
            int startingStarbits = 0,
            int maxCatchCapacity = 100)
        {
            _starterRodId = string.IsNullOrEmpty(starterRodId) ? "driftwood_lantern" : starterRodId;
            _maxCatchCapacity = Math.Max(1, maxCatchCapacity);
            Starbits = Math.Max(0, startingStarbits);
            _ownedRodIds.Add(_starterRodId);
            EquippedRodId = _starterRodId;
            EquippedBaitId = string.Empty;
        }

        public void AddStarbits(int amount)
        {
            if (amount <= 0) return;
            Starbits += amount;
            OnStarbitsChanged?.Invoke(Starbits);
            OnInventoryChanged?.Invoke();
        }

        public bool TrySpendStarbits(int amount)
        {
            if (amount <= 0 || Starbits < amount) return false;
            Starbits -= amount;
            OnStarbitsChanged?.Invoke(Starbits);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool TryAddCatch(InventoryCatchItem item)
        {
            if (item == null || _catches.Count >= _maxCatchCapacity)
            {
                return false;
            }

            if (string.IsNullOrEmpty(item.instanceId))
            {
                item.instanceId = Guid.NewGuid().ToString("N");
            }
            if (item.caughtAtUnixSeconds <= 0)
            {
                item.caughtAtUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            }

            _catches.Add(item);
            OnCatchAdded?.Invoke(item);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public InventoryCatchItem AddCaughtInstance(CaughtStarInstance caught)
        {
            if (caught == null || caught.definition == null || _catches.Count >= _maxCatchCapacity)
            {
                return null;
            }

            var item = new InventoryCatchItem
            {
                instanceId = Guid.NewGuid().ToString("N"),
                catchId = caught.definition.id,
                displayName = caught.definition.displayName,
                rarity = caught.definition.rarity,
                weightKg = caught.weightKg,
                mutation = caught.mutation,
                valueStarbits = caught.valueStarbits,
                isFavorite = false,
                caughtAtUnixSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };

            return TryAddCatch(item) ? item : null;
        }

        public InventoryCatchItem GetCatch(string instanceId)
        {
            if (string.IsNullOrEmpty(instanceId)) return null;
            for (int i = 0; i < _catches.Count; i++)
            {
                if (string.Equals(_catches[i].instanceId, instanceId, StringComparison.Ordinal))
                {
                    return _catches[i];
                }
            }
            return null;
        }

        public bool ToggleFavorite(string instanceId)
        {
            InventoryCatchItem item = GetCatch(instanceId);
            if (item == null) return false;
            item.isFavorite = !item.isFavorite;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool SetFavorite(string instanceId, bool isFavorite)
        {
            InventoryCatchItem item = GetCatch(instanceId);
            if (item == null) return false;
            if (item.isFavorite == isFavorite) return true;
            item.isFavorite = isFavorite;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool TrySellCatch(string instanceId, out int earnedStarbits, bool allowFavorite = false)
        {
            earnedStarbits = 0;
            int index = FindCatchIndex(instanceId);
            if (index < 0) return false;

            InventoryCatchItem item = _catches[index];
            if (item.isFavorite && !allowFavorite) return false;

            earnedStarbits = Math.Max(0, item.valueStarbits);
            _catches.RemoveAt(index);
            ClearStarJarReferences(instanceId);

            if (earnedStarbits > 0)
            {
                Starbits += earnedStarbits;
                OnStarbitsChanged?.Invoke(Starbits);
            }

            OnCatchRemoved?.Invoke(item);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public int SellAllNonFavorites(out int soldCount)
        {
            soldCount = 0;
            int totalEarned = 0;

            for (int i = _catches.Count - 1; i >= 0; i--)
            {
                InventoryCatchItem item = _catches[i];
                if (item.isFavorite) continue;

                totalEarned += Math.Max(0, item.valueStarbits);
                soldCount++;
                _catches.RemoveAt(i);
                ClearStarJarReferences(item.instanceId);
                OnCatchRemoved?.Invoke(item);
            }

            if (soldCount > 0)
            {
                if (totalEarned > 0)
                {
                    Starbits += totalEarned;
                    OnStarbitsChanged?.Invoke(Starbits);
                }
                OnInventoryChanged?.Invoke();
            }

            return totalEarned;
        }

        public bool RemoveCatch(string instanceId)
        {
            int index = FindCatchIndex(instanceId);
            if (index < 0) return false;

            InventoryCatchItem item = _catches[index];
            _catches.RemoveAt(index);
            ClearStarJarReferences(instanceId);
            OnCatchRemoved?.Invoke(item);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool TrySetStarJarSlot(int slotIndex, string catchInstanceId)
        {
            if (slotIndex < 0 || slotIndex >= _starJarSlots.Length) return false;
            if (string.IsNullOrEmpty(catchInstanceId) || GetCatch(catchInstanceId) == null) return false;

            _starJarSlots[slotIndex] = catchInstanceId;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool ClearStarJarSlot(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= _starJarSlots.Length) return false;
            if (string.IsNullOrEmpty(_starJarSlots[slotIndex])) return false;
            _starJarSlots[slotIndex] = string.Empty;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public void AddBait(string baitId, int quantity)
        {
            if (string.IsNullOrEmpty(baitId) || quantity <= 0) return;

            BaitStack existing = FindBaitStack(baitId);
            if (existing != null)
            {
                existing.quantity += quantity;
            }
            else
            {
                _baits.Add(new BaitStack { baitId = baitId, quantity = quantity });
            }

            OnInventoryChanged?.Invoke();
        }

        public int GetBaitCount(string baitId)
        {
            if (string.IsNullOrEmpty(baitId)) return 0;
            BaitStack stack = FindBaitStack(baitId);
            return stack != null ? stack.quantity : 0;
        }

        public bool TryConsumeBait(string baitId, int quantity = 1)
        {
            if (string.IsNullOrEmpty(baitId) || quantity <= 0) return false;
            BaitStack stack = FindBaitStack(baitId);
            if (stack == null || stack.quantity < quantity) return false;

            stack.quantity -= quantity;
            if (stack.quantity <= 0)
            {
                _baits.Remove(stack);
                if (string.Equals(EquippedBaitId, baitId, StringComparison.Ordinal))
                {
                    EquippedBaitId = string.Empty;
                }
            }

            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool TryEquipBait(string baitId)
        {
            if (string.IsNullOrEmpty(baitId))
            {
                if (!string.IsNullOrEmpty(EquippedBaitId))
                {
                    EquippedBaitId = string.Empty;
                    OnInventoryChanged?.Invoke();
                }
                return true;
            }

            if (GetBaitCount(baitId) <= 0) return false;
            EquippedBaitId = baitId;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool OwnsRod(string rodId)
        {
            if (string.IsNullOrEmpty(rodId)) return false;
            for (int i = 0; i < _ownedRodIds.Count; i++)
            {
                if (string.Equals(_ownedRodIds[i], rodId, StringComparison.Ordinal)) return true;
            }
            return false;
        }

        public bool UnlockRod(string rodId)
        {
            if (string.IsNullOrEmpty(rodId) || OwnsRod(rodId)) return false;
            _ownedRodIds.Add(rodId);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool TryPurchaseRod(string rodId, int priceStarbits)
        {
            if (string.IsNullOrEmpty(rodId) || priceStarbits < 0 || OwnsRod(rodId)) return false;
            if (Starbits < priceStarbits) return false;

            if (priceStarbits > 0)
            {
                Starbits -= priceStarbits;
                OnStarbitsChanged?.Invoke(Starbits);
            }

            _ownedRodIds.Add(rodId);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool TryEquipRod(string rodId)
        {
            if (!OwnsRod(rodId)) return false;
            EquippedRodId = rodId;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public InventorySaveData CaptureSaveData()
        {
            var data = new InventorySaveData
            {
                starbits = Starbits,
                equippedRodId = EquippedRodId,
                equippedBaitId = EquippedBaitId,
                ownedRodIds = new List<string>(_ownedRodIds),
                baits = new List<BaitStack>(_baits.Count),
                catches = new List<InventoryCatchItem>(_catches.Count),
                starJarInstanceIds = new List<string>(_starJarSlots)
            };

            for (int i = 0; i < _baits.Count; i++)
            {
                data.baits.Add(new BaitStack
                {
                    baitId = _baits[i].baitId,
                    quantity = _baits[i].quantity
                });
            }

            for (int i = 0; i < _catches.Count; i++)
            {
                InventoryCatchItem src = _catches[i];
                data.catches.Add(new InventoryCatchItem
                {
                    instanceId = src.instanceId,
                    catchId = src.catchId,
                    displayName = src.displayName,
                    rarity = src.rarity,
                    weightKg = src.weightKg,
                    mutation = src.mutation,
                    valueStarbits = src.valueStarbits,
                    isFavorite = src.isFavorite,
                    caughtAtUnixSeconds = src.caughtAtUnixSeconds
                });
            }

            return data;
        }

        public void RestoreSaveData(InventorySaveData data)
        {
            _ownedRodIds.Clear();
            _baits.Clear();
            _catches.Clear();
            Array.Clear(_starJarSlots, 0, _starJarSlots.Length);

            if (data == null)
            {
                Starbits = 0;
                _ownedRodIds.Add(_starterRodId);
                EquippedRodId = _starterRodId;
                EquippedBaitId = string.Empty;
                return;
            }

            Starbits = Math.Max(0, data.starbits);

            if (data.ownedRodIds != null)
            {
                for (int i = 0; i < data.ownedRodIds.Count; i++)
                {
                    string rodId = data.ownedRodIds[i];
                    if (!string.IsNullOrEmpty(rodId) && !OwnsRod(rodId))
                    {
                        _ownedRodIds.Add(rodId);
                    }
                }
            }
            if (_ownedRodIds.Count == 0)
            {
                _ownedRodIds.Add(_starterRodId);
            }

            EquippedRodId = !string.IsNullOrEmpty(data.equippedRodId) && OwnsRod(data.equippedRodId)
                ? data.equippedRodId
                : _ownedRodIds[0];

            if (data.baits != null)
            {
                for (int i = 0; i < data.baits.Count; i++)
                {
                    BaitStack b = data.baits[i];
                    if (b != null && !string.IsNullOrEmpty(b.baitId) && b.quantity > 0)
                    {
                        _baits.Add(new BaitStack { baitId = b.baitId, quantity = b.quantity });
                    }
                }
            }

            EquippedBaitId = !string.IsNullOrEmpty(data.equippedBaitId) && GetBaitCount(data.equippedBaitId) > 0
                ? data.equippedBaitId
                : string.Empty;

            if (data.catches != null)
            {
                for (int i = 0; i < data.catches.Count && _catches.Count < _maxCatchCapacity; i++)
                {
                    InventoryCatchItem c = data.catches[i];
                    if (c == null || string.IsNullOrEmpty(c.catchId)) continue;
                    _catches.Add(new InventoryCatchItem
                    {
                        instanceId = string.IsNullOrEmpty(c.instanceId) ? Guid.NewGuid().ToString("N") : c.instanceId,
                        catchId = c.catchId,
                        displayName = c.displayName,
                        rarity = c.rarity,
                        weightKg = c.weightKg,
                        mutation = c.mutation,
                        valueStarbits = c.valueStarbits,
                        isFavorite = c.isFavorite,
                        caughtAtUnixSeconds = c.caughtAtUnixSeconds
                    });
                }
            }

            if (data.starJarInstanceIds != null)
            {
                int count = Math.Min(_starJarSlots.Length, data.starJarInstanceIds.Count);
                for (int i = 0; i < count; i++)
                {
                    string id = data.starJarInstanceIds[i];
                    _starJarSlots[i] = !string.IsNullOrEmpty(id) && GetCatch(id) != null ? id : string.Empty;
                }
            }

            OnStarbitsChanged?.Invoke(Starbits);
            OnInventoryChanged?.Invoke();
        }

        private int FindCatchIndex(string instanceId)
        {
            if (string.IsNullOrEmpty(instanceId)) return -1;
            for (int i = 0; i < _catches.Count; i++)
            {
                if (string.Equals(_catches[i].instanceId, instanceId, StringComparison.Ordinal))
                {
                    return i;
                }
            }
            return -1;
        }

        private BaitStack FindBaitStack(string baitId)
        {
            for (int i = 0; i < _baits.Count; i++)
            {
                if (string.Equals(_baits[i].baitId, baitId, StringComparison.Ordinal))
                {
                    return _baits[i];
                }
            }
            return null;
        }

        private void ClearStarJarReferences(string instanceId)
        {
            for (int i = 0; i < _starJarSlots.Length; i++)
            {
                if (string.Equals(_starJarSlots[i], instanceId, StringComparison.Ordinal))
                {
                    _starJarSlots[i] = string.Empty;
                }
            }
        }
    }
}
