using System;
using System.Collections.Generic;
using StarFishing.Core;
using StarFishing.Data;
using StarFishing.Fishing;
using StarFishing.Progression;
using UnityEngine;
using UnityEngine.UI;

namespace StarFishing.UI
{
    public enum PocketTab
    {
        Catches = 0,
        Rods = 1,
        Baits = 2,
        Items = 3
    }

    /// <summary>
    /// Animal Crossing-inspired Pocket (Inventory) cloud panel with 4 tabs,
    /// favorite star toggle, rod/bait equip, and right-hand inspect detail pane.
    /// </summary>
    public class InventoryPanelUI : MonoBehaviour
    {
        [Header("Root & Controls")]
        [SerializeField] private GameObject root;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button catchesTabButton;
        [SerializeField] private Button rodsTabButton;
        [SerializeField] private Button baitsTabButton;
        [SerializeField] private Button itemsTabButton;
        [SerializeField] private Text headerCountText;
        [SerializeField] private Transform gridContainer;
        [SerializeField] private Sprite cardSprite;
        [SerializeField] private Sprite pillSprite;
        [SerializeField] private Sprite starFavSprite;
        [SerializeField] private Sprite starbitsSprite;
        [SerializeField] private Font uiFont;

        [Header("Detail Pane")]
        [SerializeField] private Image detailIconImage;
        [SerializeField] private Text detailTitleText;
        [SerializeField] private Text detailSubtitleText;
        [SerializeField] private Text detailBodyText;
        [SerializeField] private Button detailActionButton;
        [SerializeField] private Text detailActionText;

        private PocketTab _activeTab = PocketTab.Catches;
        private string _selectedKey;
        private Action _pendingDetailAction;

        private static readonly Color InkBrown = new Color(0.29f, 0.21f, 0.18f, 1f);
        private static readonly Color CloudCream = new Color(1.00f, 0.98f, 0.90f, 1f);
        private static readonly Color MintTeal = new Color(0.32f, 0.82f, 0.72f, 1f);
        private static readonly Color StarbitGold = new Color(1.00f, 0.83f, 0.28f, 1f);
        private static readonly Color BerryPink = new Color(1.00f, 0.43f, 0.71f, 1f);

        private void Awake()
        {
            if (catchesTabButton != null) catchesTabButton.onClick.AddListener(() => SwitchTab(PocketTab.Catches));
            if (rodsTabButton != null) rodsTabButton.onClick.AddListener(() => SwitchTab(PocketTab.Rods));
            if (baitsTabButton != null) baitsTabButton.onClick.AddListener(() => SwitchTab(PocketTab.Baits));
            if (itemsTabButton != null) itemsTabButton.onClick.AddListener(() => SwitchTab(PocketTab.Items));
            if (detailActionButton != null) detailActionButton.onClick.AddListener(() => _pendingDetailAction?.Invoke());
        }

        public void BindClose(Action onClose)
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(() => onClose?.Invoke());
            }
        }

        public void SetVisible(bool visible)
        {
            if (root != null) root.SetActive(visible);
            if (visible) Refresh();
        }

        public void SwitchTab(PocketTab tab)
        {
            _activeTab = tab;
            _selectedKey = null;
            Refresh();
        }

        public void Refresh()
        {
            if (root == null || !root.activeSelf) return;
            GameSessionManager session = GameSessionManager.Instance;
            if (session == null || gridContainer == null) return;

            ClearGrid();
            UpdateTabHighlights();

            InventoryManager inv = session.Inventory;
            ContentDatabaseSO db = session.ContentDatabase;

            switch (_activeTab)
            {
                case PocketTab.Catches:
                    if (headerCountText != null) headerCountText.text = $"Catches: {inv.CatchCount} / {inv.MaxCatchCapacity}";
                    PopulateCatches(inv, db);
                    break;
                case PocketTab.Rods:
                    if (headerCountText != null) headerCountText.text = $"Rods Owned: {inv.OwnedRodIds.Count} / {(db != null ? db.rods.Count : 4)}";
                    PopulateRods(inv, db);
                    break;
                case PocketTab.Baits:
                    if (headerCountText != null) headerCountText.text = $"Bait Types: {inv.Baits.Count}";
                    PopulateBaits(inv, db);
                    break;
                case PocketTab.Items:
                    if (headerCountText != null) headerCountText.text = "Pocket Essentials";
                    PopulateItems(inv);
                    break;
            }
        }

        private void PopulateCatches(InventoryManager inv, ContentDatabaseSO db)
        {
            IReadOnlyList<InventoryCatchItem> catches = inv.Catches;
            if (catches.Count == 0)
            {
                ShowEmptyDetail("No Catches Yet", "Cast your starline at the pier or pond to fill your pocket!");
                return;
            }

            InventoryCatchItem selected = null;
            for (int i = 0; i < catches.Count; i++)
            {
                InventoryCatchItem item = catches[i];
                if (selected == null || string.Equals(item.instanceId, _selectedKey, StringComparison.Ordinal))
                {
                    selected = item;
                }

                StarCatchSO def = db != null ? db.GetCatch(item.catchId) : null;
                Sprite icon = def != null ? def.illustration : null;
                string sub = $"{item.weightKg:0.00} kg • ★ {item.valueStarbits}";
                CreateSlotCard(
                    item.displayName,
                    sub,
                    icon,
                    item.isFavorite ? BerryPink : CloudCream,
                    item.isFavorite,
                    () =>
                    {
                        _selectedKey = item.instanceId;
                        Refresh();
                    });
            }

            if (selected != null)
            {
                StarCatchSO def = db != null ? db.GetCatch(selected.catchId) : null;
                string mutLabel = selected.mutation != MutationType.None
                    ? $" • {MutationRoller.GetDisplayName(selected.mutation)}"
                    : string.Empty;
                SetDetail(
                    def != null ? def.illustration : null,
                    selected.displayName,
                    $"{selected.rarity}{mutLabel} • {selected.weightKg:0.00} kg • ★ {selected.valueStarbits}",
                    def != null && !string.IsNullOrEmpty(def.flavorText)
                        ? def.flavorText
                        : "A luminous celestial catch from Starlight Island.",
                    selected.isFavorite ? "Unfavorite ★" : "Favorite ★",
                    () =>
                    {
                        inv.ToggleFavorite(selected.instanceId);
                        Refresh();
                    });
            }
        }

        private void PopulateRods(InventoryManager inv, ContentDatabaseSO db)
        {
            if (db == null || db.rods.Count == 0)
            {
                ShowEmptyDetail("No Rods", "Visit Momo's Lantern Shop for new rods.");
                return;
            }

            RodSO selected = null;
            for (int i = 0; i < db.rods.Count; i++)
            {
                RodSO rod = db.rods[i];
                if (rod == null) continue;
                bool owned = inv.OwnsRod(rod.id);
                bool equipped = string.Equals(inv.EquippedRodId, rod.id, StringComparison.Ordinal);
                if (selected == null || string.Equals(rod.id, _selectedKey, StringComparison.Ordinal))
                {
                    selected = rod;
                }

                string sub = equipped ? "EQUIPPED" : (owned ? "Owned" : $"Locked (★ {rod.priceStarbits})");
                CreateSlotCard(
                    rod.displayName,
                    sub,
                    rod.icon,
                    equipped ? MintTeal : CloudCream,
                    equipped,
                    () =>
                    {
                        _selectedKey = rod.id;
                        Refresh();
                    });
            }

            if (selected != null)
            {
                bool owned = inv.OwnsRod(selected.id);
                bool equipped = string.Equals(inv.EquippedRodId, selected.id, StringComparison.Ordinal);
                string actionLabel = equipped ? "Equipped" : (owned ? "Equip Rod" : "Locked");
                SetDetail(
                    selected.icon,
                    selected.displayName,
                    $"Luck +{selected.luckBonus * 100f:0}% • Zone +{selected.lanternZoneWidthBonus * 100f:0}%",
                    selected.description,
                    actionLabel,
                    owned && !equipped
                        ? () =>
                        {
                            inv.TryEquipRod(selected.id);
                            Refresh();
                        }
                        : null);
            }
        }

        private void PopulateBaits(InventoryManager inv, ContentDatabaseSO db)
        {
            if (inv.Baits.Count == 0)
            {
                ShowEmptyDetail("No Bait", "Pick up Star-Bait at Momo's Lantern Shop!");
                return;
            }

            BaitStack selected = null;
            for (int i = 0; i < inv.Baits.Count; i++)
            {
                BaitStack stack = inv.Baits[i];
                if (selected == null || string.Equals(stack.baitId, _selectedKey, StringComparison.Ordinal))
                {
                    selected = stack;
                }

                BaitSO def = db != null ? db.GetBait(stack.baitId) : null;
                bool equipped = string.Equals(inv.EquippedBaitId, stack.baitId, StringComparison.Ordinal);
                CreateSlotCard(
                    def != null ? def.displayName : stack.baitId,
                    $"×{stack.quantity}" + (equipped ? " • EQUIPPED" : string.Empty),
                    def != null ? def.icon : null,
                    equipped ? MintTeal : CloudCream,
                    equipped,
                    () =>
                    {
                        _selectedKey = stack.baitId;
                        Refresh();
                    });
            }

            if (selected != null)
            {
                BaitSO def = db != null ? db.GetBait(selected.baitId) : null;
                bool equipped = string.Equals(inv.EquippedBaitId, selected.baitId, StringComparison.Ordinal);
                SetDetail(
                    def != null ? def.icon : null,
                    def != null ? def.displayName : selected.baitId,
                    $"Quantity: ×{selected.quantity}",
                    def != null ? def.description : "Cozy star-bait.",
                    equipped ? "Unequip Bait" : "Equip Bait",
                    () =>
                    {
                        inv.TryEquipBait(equipped ? string.Empty : selected.baitId);
                        Refresh();
                    });
            }
        }

        private void PopulateItems(InventoryManager inv)
        {
            CreateSlotCard("Starbit Pouch", $"★ {inv.Starbits}", starbitsSprite, StarbitGold, false, () =>
            {
                SetDetail(starbitsSprite, "Starbit Pouch", $"Balance: ★ {inv.Starbits}",
                    "Earned by catching and selling Star-Catches to Pip at Pip's Observatory.", null, null);
            });

            int jarsUsed = 0;
            for (int i = 0; i < inv.StarJarInstanceIds.Count; i++)
            {
                if (!string.IsNullOrEmpty(inv.StarJarInstanceIds[i])) jarsUsed++;
            }
            SetDetail(starbitsSprite, "Starbit Pouch", $"Balance: ★ {inv.Starbits}",
                $"Star-Jars Displayed: {jarsUsed} / {GameConstants.MaxStarJarDisplaySlots}", null, null);
        }

        private void CreateSlotCard(string title, string subtitle, Sprite icon, Color tint, bool showStar, Action onClick)
        {
            var go = new GameObject("PocketSlot", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(gridContainer, false);
            var img = go.GetComponent<Image>();
            img.sprite = cardSprite;
            img.type = Image.Type.Sliced;
            img.color = tint;

            var btn = go.GetComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());

            if (icon != null)
            {
                var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(go.transform, false);
                var irt = iconGo.GetComponent<RectTransform>();
                irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0.67f);
                irt.sizeDelta = new Vector2(58f, 58f);
                var iimg = iconGo.GetComponent<Image>();
                iimg.sprite = icon;
                iimg.preserveAspect = true;
            }

            if (showStar && starFavSprite != null)
            {
                var favGo = new GameObject("FavBadge", typeof(RectTransform), typeof(Image));
                favGo.transform.SetParent(go.transform, false);
                var frt = favGo.GetComponent<RectTransform>();
                frt.anchorMin = frt.anchorMax = new Vector2(1f, 1f);
                frt.anchoredPosition = new Vector2(-18f, -18f);
                frt.sizeDelta = new Vector2(22f, 22f);
                favGo.GetComponent<Image>().sprite = starFavSprite;
            }

            CreateSlotText("Title", go.transform, title, 13, FontStyle.Bold, new Vector2(0f, -20f), new Vector2(120f, 22f));
            CreateSlotText("Sub", go.transform, subtitle, 11, FontStyle.Normal, new Vector2(0f, -40f), new Vector2(120f, 20f));
        }

        private void CreateSlotText(string name, Transform parent, string text, int size, FontStyle style, Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            var t = go.GetComponent<Text>();
            t.font = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.text = text;
            t.fontSize = size;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 9;
            t.resizeTextMaxSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = InkBrown;
        }

        private void SetDetail(Sprite icon, string title, string sub, string body, string actionLabel, Action action)
        {
            if (detailIconImage != null)
            {
                detailIconImage.sprite = icon;
                detailIconImage.enabled = icon != null;
                detailIconImage.preserveAspect = true;
            }
            if (detailTitleText != null) detailTitleText.text = title;
            if (detailSubtitleText != null) detailSubtitleText.text = sub;
            if (detailBodyText != null) detailBodyText.text = body;

            _pendingDetailAction = action;
            if (detailActionButton != null)
            {
                detailActionButton.gameObject.SetActive(!string.IsNullOrEmpty(actionLabel));
                detailActionButton.interactable = action != null;
            }
            if (detailActionText != null && !string.IsNullOrEmpty(actionLabel))
            {
                detailActionText.text = actionLabel;
            }
        }

        private void ShowEmptyDetail(string title, string body)
        {
            SetDetail(null, title, string.Empty, body, null, null);
        }

        private void UpdateTabHighlights()
        {
            SetTabColor(catchesTabButton, _activeTab == PocketTab.Catches);
            SetTabColor(rodsTabButton, _activeTab == PocketTab.Rods);
            SetTabColor(baitsTabButton, _activeTab == PocketTab.Baits);
            SetTabColor(itemsTabButton, _activeTab == PocketTab.Items);
        }

        private static void SetTabColor(Button btn, bool active)
        {
            if (btn == null) return;
            Image img = btn.GetComponent<Image>();
            if (img != null) img.color = active ? StarbitGold : CloudCream;
        }

        private void ClearGrid()
        {
            for (int i = gridContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(gridContainer.GetChild(i).gameObject);
            }
        }
    }
}
