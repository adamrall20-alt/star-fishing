using UnityEngine;

namespace StarFishing.Player
{
    /// <summary>
    /// Marks a walkable fishing ledge (e.g., Starlight Pier Tip) where the player can cast into the starry water.
    /// </summary>
    public class FishingSpotTrigger : MonoBehaviour
    {
        [SerializeField] private string spotName = "Starlight Pier Tip";
        [SerializeField] private Transform castFaceTarget;
        [SerializeField] private Transform waterCastMinPoint;
        [SerializeField] private Transform waterCastMaxPoint;
        [SerializeField] private float interactionRadius = 2.6f;

        public string SpotName => spotName;
        public Transform CastFaceTarget => castFaceTarget;
        public Transform WaterCastMinPoint => waterCastMinPoint;
        public Transform WaterCastMaxPoint => waterCastMaxPoint;
        public float InteractionRadius => interactionRadius;

        public bool IsPlayerInRange(Vector3 playerPos)
        {
            Vector2 a = new Vector2(transform.position.x, transform.position.z);
            Vector2 b = new Vector2(playerPos.x, playerPos.z);
            return Vector2.Distance(a, b) <= interactionRadius;
        }
    }
}
