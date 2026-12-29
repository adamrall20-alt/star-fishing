using UnityEngine;
using StarFishing.Fishing;

namespace StarFishing.Player
{
    /// <summary>
    /// Classic Animal Crossing tilted 3/4 overhead camera (~38 deg pitch) that smoothly follows
    /// the player and gently pans toward the starry water when fishing.
    /// </summary>
    public class CozyFollowCamera3D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private FishingStateMachine fishingStateMachine;

        [Header("Explore Framing")]
        [SerializeField] private Vector3 exploreOffset = new Vector3(-2.0f, 8.2f, -10.5f);
        [SerializeField] private Vector3 exploreLookOffset = new Vector3(0.4f, 1.0f, 0.5f);

        [Header("Fishing Framing")]
        [SerializeField] private Vector3 fishingOffset = new Vector3(-1.2f, 7.0f, -11.2f);
        [SerializeField] private Vector3 fishingLookOffset = new Vector3(3.4f, 0.8f, 0.4f);

        [SerializeField] private float followSmoothness = 5.5f;

        private void LateUpdate()
        {
            if (target == null) return;

            bool isFishing = fishingStateMachine != null && fishingStateMachine.CurrentState != FishingState.Idle;
            Vector3 desiredOffset = isFishing ? fishingOffset : exploreOffset;
            Vector3 desiredLookOffset = isFishing ? fishingLookOffset : exploreLookOffset;

            Vector3 desiredPos = target.position + desiredOffset;
            transform.position = Vector3.Lerp(transform.position, desiredPos, followSmoothness * Time.deltaTime);

            Vector3 lookTarget = target.position + desiredLookOffset;
            Quaternion desiredRot = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, followSmoothness * Time.deltaTime);
        }
    }
}
