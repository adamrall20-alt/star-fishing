using UnityEngine;
using UnityEngine.InputSystem;
using StarFishing.Fishing;

namespace StarFishing.Player
{
    /// <summary>
    /// Cozy 3D Animal Crossing-style player movement with WASD / Arrow Keys,
    /// CharacterController collision, fish-anywhere shoreline detection, and auto-facing water when casting.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController3D : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5.2f;
        [SerializeField] private float turnSpeed = 12f;
        [SerializeField] private float gravity = -18f;

        [Header("Shoreline Fishing")]
        [SerializeField] private float waterSurfaceY = ShorelineFishingSolver.DefaultWaterSurfaceY;
        [SerializeField] private float waterEdgeReach = ShorelineFishingSolver.DefaultMaxEdgeReach;
        [SerializeField] private float minCastDistance = ShorelineFishingSolver.DefaultMinCastDistance;
        [SerializeField] private float maxCastDistance = ShorelineFishingSolver.DefaultMaxCastDistance;
        [SerializeField] private LayerMask landLayerMask = ~0;

        [Header("References")]
        [SerializeField] private FishingStateMachine fishingStateMachine;
        [SerializeField] private StarAnglerAnimator anglerAnimator;
        [SerializeField] private PlayerInteractionController interactionController;
        [SerializeField] private PlayerFootstepAudio footstepAudio;
        [SerializeField] private CozyFollowCamera3D followCamera;

        public bool ExternalInputLocked { get; set; }
        public bool IsMoving { get; private set; }
        public float NormalizedMoveSpeed { get; private set; }
        public bool CanFishHere { get; private set; }
        public Vector3 ActiveCastDirection { get; private set; } = Vector3.right;

        private CharacterController _cc;
        private float _verticalVelocity;
        private readonly RaycastHit[] _landProbeHits = new RaycastHit[8];

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            if (fishingStateMachine == null)
            {
                fishingStateMachine = FindFirstObjectByType<FishingStateMachine>();
            }
            if (interactionController == null)
            {
                interactionController = GetComponent<PlayerInteractionController>();
            }
            if (footstepAudio == null)
            {
                footstepAudio = GetComponent<PlayerFootstepAudio>();
            }
            if (followCamera == null)
            {
                followCamera = FindFirstObjectByType<CozyFollowCamera3D>();
            }
        }

        private void Update()
        {
            bool isFishingLocked = fishingStateMachine != null && fishingStateMachine.CurrentState != FishingState.Idle;
            bool isInspectLocked = interactionController != null && interactionController.IsInputLocked;

            if (ExternalInputLocked || isFishingLocked || isInspectLocked)
            {
                IsMoving = false;
                NormalizedMoveSpeed = 0f;
                if (isFishingLocked) FaceActiveWater();
                ApplyGravityOnly();
                anglerAnimator?.SetWalkSpeed(0f);
                footstepAudio?.TickFootsteps(false, _cc.isGrounded, transform.position, Time.deltaTime);
                return;
            }

            Vector2 input = ReadMoveInput();
            Vector3 moveDir = new Vector3(input.x, 0f, input.y);
            if (followCamera != null)
            {
                moveDir = Quaternion.Euler(0f, followCamera.CurrentYaw, 0f) * moveDir;
            }
            if (moveDir.sqrMagnitude > 1f)
            {
                moveDir.Normalize();
            }

            IsMoving = moveDir.sqrMagnitude > 0.01f;
            NormalizedMoveSpeed = moveDir.magnitude;

            if (IsMoving)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
            }

            if (_cc.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = moveDir * moveSpeed + Vector3.up * _verticalVelocity;
            _cc.Move(velocity * Time.deltaTime);

            anglerAnimator?.SetWalkSpeed(NormalizedMoveSpeed);
            footstepAudio?.TickFootsteps(IsMoving, _cc.isGrounded, transform.position, Time.deltaTime);

            UpdateShorelineFishing();
        }

        private void ApplyGravityOnly()
        {
            if (_cc.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            _verticalVelocity += gravity * Time.deltaTime;
            _cc.Move(Vector3.up * (_verticalVelocity * Time.deltaTime));
        }

        private void FaceActiveWater()
        {
            Vector3 dir = fishingStateMachine != null ? fishingStateMachine.ActiveCastDirection : ActiveCastDirection;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
            }
        }

        private void UpdateShorelineFishing()
        {
            bool canFish = ShorelineFishingSolver.TryFindWaterCastSpan(
                transform.position,
                transform.forward,
                IsLandAt,
                out WaterCastSolution solution,
                waterSurfaceY,
                waterEdgeReach,
                minCastDistance,
                maxCastDistance);

            CanFishHere = canFish;
            if (canFish)
            {
                ActiveCastDirection = solution.CastDirection;
            }

            if (fishingStateMachine != null)
            {
                fishingStateMachine.SetCanFish(
                    canFish,
                    solution.WaterMinPoint,
                    solution.WaterMaxPoint,
                    solution.CastDirection);
            }
        }

        private bool IsLandAt(Vector3 worldPoint)
        {
            // Cast downward from above island/pier guard walls to just above the water plane.
            const float probeStartY = 4.5f;
            float probeDistance = Mathf.Max(0.5f, probeStartY - (waterSurfaceY + 0.05f));
            Vector3 origin = new Vector3(worldPoint.x, probeStartY, worldPoint.z);

            int hitCount = Physics.RaycastNonAlloc(
                origin,
                Vector3.down,
                _landProbeHits,
                probeDistance,
                landLayerMask,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
            {
                Collider col = _landProbeHits[i].collider;
                if (col == null) continue;
                if (col == _cc || col.transform.IsChildOf(transform)) continue;
                if (col.gameObject.name.StartsWith("Wall_")) continue;
                return true;
            }

            return false;
        }

        private static Vector2 ReadMoveInput()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return Vector2.zero;

            float x = 0f;
            float y = 0f;
            if (kb.aKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed) x += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
            return new Vector2(x, y);
        }
    }
}
