using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace StarFishing.Fishing
{
    /// <summary>
    /// Cozy procedural 2D animation for the layered Star-Angler + Driftwood Lantern Rod model.
    /// </summary>
    public class StarAnglerAnimator : MonoBehaviour
    {
        [SerializeField] private Transform bodyTransform;
        [SerializeField] private Transform rodPivotTransform;
        [SerializeField] private Light2D lanternLight;

        private Vector3 _baseBodyScale = Vector3.one;
        private Vector3 _baseBodyPos;
        private float _baseRodAngle;
        private float _baseLanternIntensity = 1.4f;

        private FishingState _state = FishingState.Idle;
        private float _charge01;
        private float _stateTimer;
        private bool _reelAligned;

        private void Start()
        {
            if (bodyTransform != null)
            {
                _baseBodyScale = bodyTransform.localScale;
                _baseBodyPos = bodyTransform.localPosition;
            }
            if (rodPivotTransform != null)
            {
                _baseRodAngle = rodPivotTransform.localEulerAngles.z;
            }
            if (lanternLight != null)
            {
                _baseLanternIntensity = lanternLight.intensity;
            }
        }

        public void SetState(FishingState state)
        {
            if (_state != state)
            {
                _state = state;
                _stateTimer = 0f;
            }
        }

        public void SetCharge(float charge01) => _charge01 = Mathf.Clamp01(charge01);
        public void SetReelAligned(bool aligned) => _reelAligned = aligned;

        private void Update()
        {
            float t = Time.time;
            _stateTimer += Time.deltaTime;

            // Warm cozy lantern flicker
            if (lanternLight != null)
            {
                float flicker = Mathf.Sin(t * 5.2f) * 0.08f + Mathf.Sin(t * 11.7f) * 0.04f;
                lanternLight.intensity = _baseLanternIntensity + flicker;
            }

            // Subtle breathing on body
            if (bodyTransform != null)
            {
                float breath = Mathf.Sin(t * 2.4f) * 0.018f;
                float hopY = 0f;
                float leanZ = 0f;

                if (_state == FishingState.BiteAlert)
                {
                    hopY = Mathf.Abs(Mathf.Sin(_stateTimer * 14f)) * 0.14f;
                }
                else if (_state == FishingState.Reeling)
                {
                    leanZ = 4.5f + Mathf.Sin(t * (_reelAligned ? 12f : 18f)) * 2.2f;
                }
                else if (_state == FishingState.CatchResult)
                {
                    hopY = Mathf.Abs(Mathf.Sin(_stateTimer * 7f)) * 0.10f * Mathf.Exp(-_stateTimer * 1.4f);
                }
                else if (_state == FishingState.ChargingCast)
                {
                    leanZ = Mathf.Lerp(0f, 6.5f, _charge01);
                }

                bodyTransform.localScale = new Vector3(
                    _baseBodyScale.x * (1f - breath * 0.5f),
                    _baseBodyScale.y * (1f + breath),
                    _baseBodyScale.z
                );
                bodyTransform.localPosition = _baseBodyPos + new Vector3(0f, hopY, 0f);
                bodyTransform.localRotation = Quaternion.Euler(0f, 0f, leanZ);
            }

            // Rod rotation & cast/reel flex
            if (rodPivotTransform != null)
            {
                float targetAngle = _baseRodAngle + Mathf.Sin(t * 1.8f) * 1.5f;

                switch (_state)
                {
                    case FishingState.ChargingCast:
                        targetAngle = _baseRodAngle + Mathf.Lerp(6f, 26f, _charge01);
                        break;
                    case FishingState.Casting:
                        float castT = Mathf.Clamp01(_stateTimer / 0.25f);
                        targetAngle = _baseRodAngle + Mathf.Lerp(24f, -18f, castT);
                        break;
                    case FishingState.BiteAlert:
                        targetAngle = _baseRodAngle - 10f + Mathf.Sin(_stateTimer * 28f) * 4f;
                        break;
                    case FishingState.Reeling:
                        float pull = _reelAligned ? 10f : 4f;
                        targetAngle = _baseRodAngle + pull + Mathf.Sin(t * 16f) * 3.5f;
                        break;
                    case FishingState.CatchResult:
                        targetAngle = _baseRodAngle + 14f;
                        break;
                }

                float currentZ = rodPivotTransform.localEulerAngles.z;
                float nextZ = Mathf.LerpAngle(currentZ, targetAngle, Time.deltaTime * 10f);
                rodPivotTransform.localRotation = Quaternion.Euler(0f, 0f, nextZ);
            }
        }
    }
}
