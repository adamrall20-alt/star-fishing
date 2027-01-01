using System.Collections.Generic;
using UnityEngine;

namespace StarFishing.World
{
    public enum InteractableKind
    {
        Sign,
        Plaque,
        BuildingNpc,
        QuestBoard,
        StarJarCase
    }

    /// <summary>
    /// Marks a 3D town landmark, sign, plaque, or showcase that the Star-Angler can inspect with [E].
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public partial class WorldInteractable : MonoBehaviour
    {
        private static readonly List<WorldInteractable> ActiveInteractables = new List<WorldInteractable>();
        public static IReadOnlyList<WorldInteractable> All => ActiveInteractables;

        [SerializeField] private string interactableId;
        [SerializeField] private InteractableKind kind = InteractableKind.Sign;
        [SerializeField] private string promptKey = "E";
        [SerializeField] private string promptActionText = "Read Sign";
        [SerializeField] private string signTitle;
        [SerializeField] private string signSubTitle;
        [TextArea(2, 6)]
        [SerializeField] private string inspectionBody;
        [SerializeField] private float interactionRadius = 2.6f;
        [SerializeField] private Transform promptAnchor;

        public string InteractableId => interactableId;
        public InteractableKind Kind => kind;
        public string PromptKey => promptKey;
        public string PromptActionText => promptActionText;
        public string SignTitle => signTitle;
        public string SignSubTitle => signSubTitle;
        public string InspectionBody => inspectionBody;
        public float InteractionRadius => interactionRadius;

        private void OnEnable()
        {
            if (!ActiveInteractables.Contains(this))
            {
                ActiveInteractables.Add(this);
            }
        }

        private void OnDisable()
        {
            ActiveInteractables.Remove(this);
        }

        public Vector3 GetPromptWorldPosition()
        {
            if (promptAnchor != null)
            {
                return promptAnchor.position;
            }
            return transform.position + Vector3.up * 1.8f;
        }
    }
}
