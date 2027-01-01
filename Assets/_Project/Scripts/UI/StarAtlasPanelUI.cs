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
    /// <summary>
    /// Star Atlas Panel: 4 location tabs, 24 catch slots (silhouetted ??? until caught),
    /// best weight, catch count, and discovered mutation badges.
    /// </summary>
    public class StarAtlasPanelUI : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Button closeButton;
        [SerializeField] private Text completionText;
        [SerializeField] private Button pierTabButton;
        [SerializeField] private Button cliffsTabButton;
        [SerializeField] private Button lakeTabButton;
        [SerializeField] private Button observatoryTabButton;
        [SerializeField] private Transform gridContainer;
        [SerializeField] private Sprite cardSprite;
        [SerializeField] private Sprite fallbackStarSprite;
        [SerializeField] private Font uiFont;

        private LocationId _activeLocation = LocationId.StarlightPier;

        private static readonly Color InkBrown = new Color(0.29f, 0.21f, 0.18f, 1f);
        private static readonly Color CloudCream = new Color(1.00f, 0.98f, 0.90f, 1f);
        private static readonly Color DeepIndigo = new Color(0.17f, 0.20f, 0.40f, 1f);
        private static readonly Color StarbitGold = new Color(1.00f, 0.83f, 0.28f, 1f);

        private void Awake()
        {
            if (pierTabButton != null) pierTabButton.onClick.AddListener(() => SwitchLocation(LocationId.StarlightPier));
            if (cliffsTabButton != null) cliffsTabButton.onClick.AddListener(() => SwitchLocation(LocationId.CottonCandyCliffs));
            if (lakeTabButton != null) lakeTabButton.onClick.AddListener(() => SwitchLocation(LocationId.PrismLake));
            if (observatoryTabButton != null) observatoryTabButton.onClick.AddListener(() => SwitchLocation(LocationId.FloatingObservatory));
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

        public void SwitchLocation(LocationId location)
        {
            _activeLocation = location;
            Refresh();
        }

        public void Refresh()
        {
            if (root == null || !root.activeSelf) return;
            GameSessionManager session = GameSessionManager.Instance;
            if (session == null || session.ContentDatabase == null || gridContainer == null) return;

            StarAtlasManager atlas = session.Atlas;
            if (completionText != null)
            {
                completionText.text = $"Discovered: {atlas.DiscoveredSpeciesCount} / {atlas.TotalSpeciesCount} ({atlas.CompletionPercent:0}%)";
            }

            UpdateTabHighlights();
            ClearGrid();

            List<StarCatchSO> catches = session.ContentDatabase.GetCatchesForLocation(_activeLocation);
            for (int i = 0; i < catches.Count; i++)
            {
                StarCatchSO def = catches[i];
                if (def == null) continue;
                AtlasSpeciesEntry entry = atlas.GetEntry(def.id);
                bool discovered = entry != null && entry.discovered;

                CreateAtlasCard(def, entry, discovered);
            }
        }

        private void CreateAtlasCard(StarCatchSO def, AtlasSpeciesEntry entry, bool discovered)
        {
            var go = new GameObject("AtlasCard", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(gridContainer, false);
            var bg = go.GetComponent<Image>();
            bg.sprite = cardSprite;
            bg.type = Image.Type.Sliced;
            bg.color = discovered ? CloudCream : new Color(0.88f, 0.85f, 0.94f, 1f);

            var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(go.transform, false);
            var irt = iconGo.GetComponent<RectTransform>();
            irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0.65f);
            irt.sizeDelta = new Vector2(68f, 68f);
            var img = iconGo.GetComponent<Image>();
            img.sprite = def.illustration != null ? def.illustration : fallbackStarSprite;
            img.preserveAspect = true;
            img.color = discovered ? Color.white : new Color(0.17f, 0.20f, 0.40f, 0.85f);

            Font f = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            string title = discovered ? def.displayName : "???";
            string sub = discovered
                ? $"Best: {entry.heaviestWeightKg:0.00} kg • Caught: {entry.timesCaught}"
                : (def.hasPreferredWeather ? $"Hint: {def.rarity} • {def.preferredWeather}" : $"Hint: {def.rarity}");

            CreateLabel(go.transform, f, title, 17, FontStyle.Bold, InkBrown, new Vector2(0f, -22f), new Vector2(200f, 26f));
            CreateLabel(go.transform, f, sub, 12, FontStyle.Normal, discovered ? InkBrown : DeepIndigo, new Vector2(0f, -46f), new Vector2(200f, 22f));

            if (discovered && entry.discoveredMutations != null && entry.discoveredMutations.Count > 0)
            {
                string muts = string.Empty;
                for (int m = 0; m < entry.discoveredMutations.Count; m++)
                {
                    if (m > 0) muts += ", ";
                    muts += MutationRoller.GetDisplayName(entry.discoveredMutations[m]);
                }
                CreateLabel(go.transform, f, $"Mutations: {muts}", 11, FontStyle.Bold, new Color(0.55f, 0.25f, 0.55f, 1f),
                    new Vector2(0f, -66f), new Vector2(200f, 20f));
            }
        }

        private static void CreateLabel(Transform parent, Font font, string text, int size, FontStyle style, Color color, Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            var t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
        }

        private void UpdateTabHighlights()
        {
            SetTabColor(pierTabButton, _activeLocation == LocationId.StarlightPier);
            SetTabColor(cliffsTabButton, _activeLocation == LocationId.CottonCandyCliffs);
            SetTabColor(lakeTabButton, _activeLocation == LocationId.PrismLake);
            SetTabColor(observatoryTabButton, _activeLocation == LocationId.FloatingObservatory);
        }

        private static void SetTabColor(Button btn, bool active)
        {
            if (btn == null) return;
            var img = btn.GetComponent<Image>();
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
