using System;
using StarFishing.Core;
using StarFishing.Data;
using UnityEngine;
using UnityEngine.UI;

namespace StarFishing.UI
{
    /// <summary>
    /// Cream-cloud Quests & World Map panels (M4 overview; full questline & fast travel in M6).
    /// </summary>
    public class QuestsAndMapPanelUI : MonoBehaviour
    {
        [Header("Quests Panel")]
        [SerializeField] private GameObject questsRoot;
        [SerializeField] private Button questsCloseButton;
        [SerializeField] private Transform questsListContainer;

        [Header("World Map Panel")]
        [SerializeField] private GameObject mapRoot;
        [SerializeField] private Button mapCloseButton;
        [SerializeField] private Transform mapListContainer;

        [Header("Shared Style")]
        [SerializeField] private Sprite cardSprite;
        [SerializeField] private Font uiFont;

        private static readonly Color InkBrown = new Color(0.29f, 0.21f, 0.18f, 1f);
        private static readonly Color CloudCream = new Color(1.00f, 0.98f, 0.90f, 1f);
        private static readonly Color MintTeal = new Color(0.32f, 0.82f, 0.72f, 1f);

        public void BindClose(Action onClose)
        {
            if (questsCloseButton != null)
            {
                questsCloseButton.onClick.RemoveAllListeners();
                questsCloseButton.onClick.AddListener(() => onClose?.Invoke());
            }
            if (mapCloseButton != null)
            {
                mapCloseButton.onClick.RemoveAllListeners();
                mapCloseButton.onClick.AddListener(() => onClose?.Invoke());
            }
        }

        public void SetPanelState(MenuPanelType panel)
        {
            if (questsRoot != null)
            {
                bool showQuests = panel == MenuPanelType.Quests;
                questsRoot.SetActive(showQuests);
                if (showQuests) RefreshQuests();
            }

            if (mapRoot != null)
            {
                bool showMap = panel == MenuPanelType.Map;
                mapRoot.SetActive(showMap);
                if (showMap) RefreshMap();
            }
        }

        private void RefreshQuests()
        {
            GameSessionManager session = GameSessionManager.Instance;
            if (session == null || session.ContentDatabase == null || questsListContainer == null) return;

            ClearChildren(questsListContainer);
            var quests = session.ContentDatabase.quests;
            for (int i = 0; i < quests.Count; i++)
            {
                QuestSO q = quests[i];
                if (q == null) continue;
                CreateRowCard(
                    questsListContainer,
                    $"Q{q.questNumber}: {q.title}  ({q.giverNpc})",
                    $"{q.description}   •   Reward: ★ {q.rewardStarbits}",
                    CloudCream);
            }
        }

        private void RefreshMap()
        {
            GameSessionManager session = GameSessionManager.Instance;
            if (session == null || session.ContentDatabase == null || mapListContainer == null) return;

            ClearChildren(mapListContainer);
            var locations = session.ContentDatabase.locations;
            for (int i = 0; i < locations.Count; i++)
            {
                LocationSO loc = locations[i];
                if (loc == null) continue;
                bool isCurrent = string.Equals(loc.id, session.CurrentLocationId, StringComparison.Ordinal);
                string status = isCurrent ? "You are here ★" : (loc.unlockedByDefault ? "Unlocked" : "Locked (Quest)");
                CreateRowCard(
                    mapListContainer,
                    $"{loc.displayName}  —  {status}",
                    loc.description,
                    isCurrent ? MintTeal : CloudCream);
            }
        }

        private void CreateRowCard(Transform parent, string title, string body, Color tint)
        {
            var go = new GameObject("RowCard", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(820f, 84f);
            var img = go.GetComponent<Image>();
            img.sprite = cardSprite;
            img.type = Image.Type.Sliced;
            img.color = tint;

            Font f = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            CreateText(go.transform, f, title, 20, FontStyle.Bold, new Vector2(0f, 16f), new Vector2(760f, 30f));
            CreateText(go.transform, f, body, 15, FontStyle.Normal, new Vector2(0f, -16f), new Vector2(760f, 28f));
        }

        private static void CreateText(Transform parent, Font font, string text, int size, FontStyle style, Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            var t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleLeft;
            t.color = InkBrown;
        }

        private static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Destroy(parent.GetChild(i).gameObject);
            }
        }
    }
}
