using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using StarFishing.Fishing;
using StarFishing.World;

namespace StarFishing.Player
{
    /// <summary>
    /// Detects nearby WorldInteractables, handles [E] inspection open/close, and locks
    /// movement/fishing while reading a sign, plaque, or NPC notice.
    /// </summary>
    public class PlayerInteractionController : MonoBehaviour
    {
        [SerializeField] private FishingStateMachine fishingStateMachine;
        [SerializeField] private StarAnglerAnimator anglerAnimator;

        public bool ExternalInputLocked { get; set; }
        public WorldInteractable ActiveTarget { get; private set; }
        public bool IsInspecting { get; private set; }
        public WorldInteractable InspectingTarget { get; private set; }
        public bool IsInputLocked => IsInspecting || _closeCooldown > 0f;

        public event Action<WorldInteractable> OnTargetChanged;
        public event Action<WorldInteractable> OnInspectionOpened;
        public event Action OnInspectionClosed;

        private readonly List<InteractableCandidate> _candidates = new List<InteractableCandidate>(16);
        private float _inspectOpenTimer;
        private float _closeCooldown;

        private void Awake()
        {
            if (fishingStateMachine == null)
            {
                fishingStateMachine = FindFirstObjectByType<FishingStateMachine>();
            }
            if (anglerAnimator == null)
            {
                anglerAnimator = GetComponent<StarAnglerAnimator>();
            }
        }

        private void Update()
        {
            if (_closeCooldown > 0f)
            {
                _closeCooldown = Mathf.Max(0f, _closeCooldown - Time.deltaTime);
                if (_closeCooldown <= 0f && !IsInspecting && fishingStateMachine != null)
                {
                    fishingStateMachine.ExternalInputLocked = false;
                }
            }

            if (IsInspecting)
            {
                _inspectOpenTimer += Time.deltaTime;
                if (_inspectOpenTimer >= 0.15f && IsClosePressedThisFrame())
                {
                    CloseInspection();
                }
                return;
            }

            bool isFishing = fishingStateMachine != null && fishingStateMachine.CurrentState != FishingState.Idle;
            if (ExternalInputLocked || isFishing)
            {
                SetActiveTarget(null);
                return;
            }

            IReadOnlyList<WorldInteractable> all = WorldInteractable.All;
            _candidates.Clear();
            for (int i = 0; i < all.Count; i++)
            {
                WorldInteractable item = all[i];
                bool active = item != null && item.isActiveAndEnabled;
                _candidates.Add(active
                    ? new InteractableCandidate(item.transform.position, item.InteractionRadius, true)
                    : new InteractableCandidate(Vector3.zero, 0f, false));
            }

            int bestIdx = InteractionTargetSelector.SelectBestIndex(transform.position, transform.forward, _candidates);
            SetActiveTarget(bestIdx >= 0 ? all[bestIdx] : null);

            if (ActiveTarget != null && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            {
                OpenInspection(ActiveTarget);
            }
        }

        public void OpenInspection(WorldInteractable target)
        {
            if (target == null) return;

            IsInspecting = true;
            InspectingTarget = target;
            _inspectOpenTimer = 0f;
            if (fishingStateMachine != null)
            {
                fishingStateMachine.ExternalInputLocked = true;
            }
            anglerAnimator?.PlayInteractEmote();
            OnInspectionOpened?.Invoke(target);
        }

        public void CloseInspection()
        {
            if (!IsInspecting) return;

            IsInspecting = false;
            InspectingTarget = null;
            _closeCooldown = 0.15f;
            OnInspectionClosed?.Invoke();
        }

        private void SetActiveTarget(WorldInteractable next)
        {
            if (ActiveTarget == next) return;
            ActiveTarget = next;
            OnTargetChanged?.Invoke(ActiveTarget);
        }

        private static bool IsClosePressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return false;
            return kb.fKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame;
        }
    }
}
