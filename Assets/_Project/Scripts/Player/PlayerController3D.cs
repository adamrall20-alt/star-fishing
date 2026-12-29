using UnityEngine;
using UnityEngine.InputSystem;
using StarFishing.Fishing;

namespace StarFishing.Player
{
    /// <summary>
    /// Cozy 3D Animal Crossing-style player movement with WASD / Arrow Keys,
    /// CharacterController collision, fishing ledge detection, and auto-facing water when casting.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController3D : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5.2f;
        [SerializeField] private float turnSpeed = 12f;
        [SerializeField] private float gravity = -18f;

        [Header("References")]
        [SerializeField] private FishingStateMachine fishingStateMachine;
        [SerializeField] private StarAnglerAnimator anglerAnimator;
        [SerializeField] private FishingSpotTrigger[] fishingSpots;

        public bool IsMoving { get; private set; }
        public float NormalizedMoveSpeed { get; private set; }
        public FishingSpotTrigger ActiveFishingSpot { get; private set; }

        private CharacterController _cc;
        private float _verticalVelocity;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
        }

        private void Update()
        {
            UpdateFishingSpotProximity();

            bool isFishingLocked = fishingStateMachine != null && fishingStateMachine.CurrentState != FishingState.Idle;

            if (isFishingLocked)
            {
                IsMoving = false;
                NormalizedMoveSpeed = 0f;
                FaceActiveWater();
                ApplyGravityOnly();
                anglerAnimator?.SetWalkSpeed(0f);
                return;
            }

            Vector2 input = ReadMoveInput();
            Vector3 moveDir = new Vector3(input.x, 0f, input.y);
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
            if (ActiveFishingSpot == null || ActiveFishingSpot.CastFaceTarget == null) return;
            Vector3 dir = ActiveFishingSpot.CastFaceTarget.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
            }
        }

        private void UpdateFishingSpotProximity()
        {
            FishingSpotTrigger found = null;
            if (fishingSpots != null)
            {
                for (int i = 0; i < fishingSpots.Length; i++)
                {
                    if (fishingSpots[i] != null && fishingSpots[i].IsPlayerInRange(transform.position))
                    {
                        found = fishingSpots[i];
                        break;
                    }
                }
            }

            ActiveFishingSpot = found;
            if (fishingStateMachine != null)
            {
                bool canFish = found != null;
                fishingStateMachine.SetCanFish(
                    canFish,
                    found != null ? found.WaterCastMinPoint : null,
                    found != null ? found.WaterCastMaxPoint : null
                );
            }
        }

        private static Vector2 ReadMoveInput()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return Vector2.zero;

            float x = 0f;
            float y = 0f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
            return new Vector2(x, y);
        }
    }
}
