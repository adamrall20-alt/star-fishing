using UnityEngine;

namespace StarFishing.Player
{
    public enum FootstepSurface
    {
        Grass,
        Cobblestone,
        WoodPier
    }

    /// <summary>
    /// Plays cozy surface-aware footsteps (Grass, Cobblestone, Wood Pier) while walking.
    /// </summary>
    public class PlayerFootstepAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip grassClip;
        [SerializeField] private AudioClip stoneClip;
        [SerializeField] private AudioClip woodClip;
        [SerializeField] private float stepInterval = 0.36f;
        [SerializeField] private float stepVolume = 0.26f;

        private float _stepTimer;

        private void Awake()
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null)
                {
                    audioSource = gameObject.AddComponent<AudioSource>();
                }
            }
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }

        public void TickFootsteps(bool isMoving, bool isGrounded, Vector3 worldPosition, float dt)
        {
            if (!isMoving || !isGrounded)
            {
                _stepTimer = Mathf.Min(_stepTimer, stepInterval * 0.45f);
                return;
            }

            _stepTimer += dt;
            if (_stepTimer < stepInterval) return;

            _stepTimer = 0f;
            FootstepSurface surface = DetectSurface(worldPosition);
            AudioClip clip = GetClipForSurface(surface);
            if (clip == null || audioSource == null) return;

            audioSource.pitch = Random.Range(0.92f, 1.08f);
            audioSource.PlayOneShot(clip, stepVolume * StarFishing.Core.GameSessionManager.EffectiveSfxVolume);
        }

        public static FootstepSurface DetectSurface(Vector3 worldPosition)
        {
            if (worldPosition.x > 1.35f)
            {
                return FootstepSurface.WoodPier;
            }

            Vector2 plazaDelta = new Vector2(worldPosition.x + 4.0f, worldPosition.z);
            if (plazaDelta.magnitude < 4.6f)
            {
                return FootstepSurface.Cobblestone;
            }

            return FootstepSurface.Grass;
        }

        private AudioClip GetClipForSurface(FootstepSurface surface)
        {
            return surface switch
            {
                FootstepSurface.WoodPier => woodClip != null ? woodClip : grassClip,
                FootstepSurface.Cobblestone => stoneClip != null ? stoneClip : grassClip,
                _ => grassClip
            };
        }
    }
}
