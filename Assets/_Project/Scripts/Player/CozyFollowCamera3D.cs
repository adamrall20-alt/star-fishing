using UnityEngine;
using UnityEngine.InputSystem;
using StarFishing.Fishing;

namespace StarFishing.Player
{
    /// <summary>
    /// Classic Animal Crossing tilted 3/4 overhead camera (~38 deg pitch) that smoothly follows
    /// the player and gently pans/looks toward the active water cast direction when fishing.
    /// </summary>
    public class CozyFollowCamera3D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private FishingStateMachine fishingStateMachine;

        [Header("Explore Framing")]
        [SerializeField] private Vector3 exploreOffset = new Vector3(-1.8f, 8.8f, -11.2f);
        [SerializeField] private Vector3 exploreLookOffset = new Vector3(0.2f, 1.0f, 0.8f);

        [Header("Fishing Framing")]
        [SerializeField] private float fishingLookAheadDistance = 3.4f;
        [SerializeField] private float fishingCameraShift = 1.4f;
        [SerializeField] private float fishingHeightDelta = -0.9f;
        [SerializeField] private float fishingBackPullZ = -0.7f;
        [SerializeField] private float fishingLookHeight = 0.8f;

        [Header("Camera Orbit")]
        [SerializeField] private float yawRotateSpeed = 88f;
        [SerializeField] private float yawSmoothness = 10f;
        [SerializeField] private PlayerInteractionController interactionController;

        [SerializeField] private float followSmoothness = 5.5f;

        public float CurrentYaw => _currentYaw;

        private float _targetYaw;
        private float _currentYaw;

        private void LateUpdate()
        {
            if (target == null) return;

            bool inputLocked = interactionController != null && interactionController.IsInputLocked;
            if (!inputLocked && Keyboard.current != null)
            {
                float yawInput = 0f;
                if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.qKey.isPressed) yawInput -= 1f;
                if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.eKey.isPressed) yawInput += 1f;
                _targetYaw += yawInput * yawRotateSpeed * Time.deltaTime;
            }
            _currentYaw = Mathf.LerpAngle(_currentYaw, _targetYaw, yawSmoothness * Time.deltaTime);
            Quaternion yawRot = Quaternion.Euler(0f, _currentYaw, 0f);

            bool isFishing = fishingStateMachine != null && fishingStateMachine.CurrentState != FishingState.Idle;
            Vector3 desiredOffset = yawRot * exploreOffset;
            Vector3 desiredLookOffset = yawRot * exploreLookOffset;

            if (isFishing)
            {
                Vector3 castDir = fishingStateMachine.ActiveCastDirection;
                castDir.y = 0f;
                castDir = castDir.sqrMagnitude > 0.0001f ? castDir.normalized : Vector3.right;

                desiredOffset = yawRot * exploreOffset + new Vector3(
                    castDir.x * fishingCameraShift,
                    fishingHeightDelta,
                    castDir.z * fishingCameraShift + fishingBackPullZ);

                desiredLookOffset = new Vector3(
                    castDir.x * fishingLookAheadDistance,
                    fishingLookHeight,
                    castDir.z * fishingLookAheadDistance);
            }

            Vector3 desiredPos = target.position + desiredOffset;
            transform.position = Vector3.Lerp(transform.position, desiredPos, followSmoothness * Time.deltaTime);

            Vector3 lookTarget = target.position + desiredLookOffset;
            Quaternion desiredRot = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, followSmoothness * Time.deltaTime);
        }
    }
}
