using UnityEngine;

namespace StarFishing.Fishing
{
    public class SimpleFishingAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip chargeClip;
        [SerializeField] private AudioClip castWhooshClip;
        [SerializeField] private AudioClip plopClip;
        [SerializeField] private AudioClip biteChimeClip;
        [SerializeField] private AudioClip reelTickClip;
        [SerializeField] private AudioClip escapeClip;
        [SerializeField] private AudioClip catchCommonClip;
        [SerializeField] private AudioClip catchRareClip;
        [SerializeField] private AudioClip catchMythicClip;

        private float _nextTickTime;

        private void Awake()
        {
            if (sfxSource == null)
            {
                sfxSource = GetComponent<AudioSource>();
                if (sfxSource == null)
                {
                    sfxSource = gameObject.AddComponent<AudioSource>();
                }
            }
            sfxSource.playOnAwake = false;
        }

        public void PlayChargeStart() => PlayClip(chargeClip, 0.45f, 1.0f);
        public void PlayCastWhoosh(bool perfect) => PlayClip(castWhooshClip, 0.70f, perfect ? 1.15f : 1.0f);
        public void PlayPlop() => PlayClip(plopClip, 0.75f, Random.Range(0.95f, 1.05f));
        public void PlayBiteChime() => PlayClip(biteChimeClip, 0.85f, 1.0f);
        public void PlayEscape() => PlayClip(escapeClip, 0.70f, 1.0f);

        public void TryPlayReelTick(float progress01, bool isAligned)
        {
            if (!isAligned || reelTickClip == null) return;
            if (Time.time < _nextTickTime) return;

            _nextTickTime = Time.time + 0.14f;
            float pitch = Mathf.Lerp(0.88f, 1.42f, Mathf.Clamp01(progress01));
            PlayClip(reelTickClip, 0.35f, pitch);
        }

        public void PlayCatchFanfare(StarRarity rarity)
        {
            switch (rarity)
            {
                case StarRarity.Mythic:
                    PlayClip(catchMythicClip, 0.85f, 1.0f);
                    break;
                case StarRarity.Rare:
                    PlayClip(catchRareClip, 0.80f, 1.0f);
                    break;
                case StarRarity.Uncommon:
                    PlayClip(catchRareClip != null ? catchRareClip : catchCommonClip, 0.72f, 1.08f);
                    break;
                default:
                    PlayClip(catchCommonClip, 0.75f, 1.0f);
                    break;
            }
        }

        private void PlayClip(AudioClip clip, float volume, float pitch)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(clip, volume * StarFishing.Core.GameSessionManager.EffectiveSfxVolume);
        }
    }
}
