using UnityEngine;

namespace StarFishing.Fishing
{
    /// <summary>
    /// Cozy 3D procedural animation for the Animal Crossing-style Star-Angler chibi character
    /// and 3D Driftwood Lantern Rod (walking waddle, limb swing, breathing, cast/reel flex, lantern flicker).
    /// </summary>
    public class StarAnglerAnimator : MonoBehaviour
    {
        [SerializeField] private Transform bodyTransform;
        [SerializeField] private Transform leftLegTransform;
        [SerializeField] private Transform rightLegTransform;
        [SerializeField] private Transform leftArmTransform;
        [SerializeField] private Transform rightArmTransform;
        [SerializeField] private Transform rodPivotTransform;
        [SerializeField] private Light lanternLight;

        private Vector3 _baseBodyScale = Vector3.one;
        private Vector3 _baseBodyPos;
        private Vector3 _baseRodEuler;
        private float _baseLanternIntensity = 2.6f;

        private FishingState _state = FishingState.Idle;
        private float _charge01;
        private float _walkSpeed01;
        private float _stateTimer;
        private float _walkCycle;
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
                _baseRodEuler = rodPivotTransform.localEulerAngles;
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
        public void SetWalkSpeed(float speed01) => _walkSpeed01 = Mathf.Clamp01(speed01);

        private void Update()
        {
            float t = Time.time;
            float dt = Time.deltaTime;
            _stateTimer += dt;

            // Warm lantern light flicker
            if (lanternLight != null)
            {
                float flicker = Mathf.Sin(t * 5.2f) * 0.14f + Mathf.Sin(t * 11.7f) * 0.06f;
                lanternLight.intensity = _baseLanternIntensity + flicker;
            }

            // Walking waddle + leg/arm swing
            if (_walkSpeed01 > 0.05f && _state == FishingState.Idle)
            {
                _walkCycle += dt * 11.5f * _walkSpeed01;
            }
            else
            {
                _walkCycle = Mathf.Lerp(_walkCycle, Mathf.Round(_walkCycle / Mathf.PI) * Mathf.PI, dt * 8f);
            }

            float swing = Mathf.Sin(_walkCycle) * 28f * _walkSpeed01;
            if (leftLegTransform != null) leftLegTransform.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (rightLegTransform != null) rightLegTransform.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (leftArmTransform != null) leftArmTransform.localRotation = Quaternion.Euler(-swing * 0.7f, 0f, 12f);
            if (rightArmTransform != null) rightArmTransform.localRotation = Quaternion.Euler(swing * 0.35f - 28f, 0f, -10f);

            // Body breathing, walk hop, and fishing lean
            if (bodyTransform != null)
            {
                float breath = Mathf.Sin(t * 2.4f) * 0.02f;
                float hopY = Mathf.Abs(Mathf.Sin(_walkCycle)) * 0.09f * _walkSpeed01;
                float waddleZ = Mathf.Sin(_walkCycle) * 4.5f * _walkSpeed01;
                float leanX = 0f;

                if (_state == FishingState.BiteAlert)
                {
                    hopY = Mathf.Abs(Mathf.Sin(_stateTimer * 16f)) * 0.18f;
                }
                else if (_state == FishingState.Reeling)
                {
                    leanX = -10f + Mathf.Sin(t * (_reelAligned ? 12f : 18f)) * 3.5f;
                }
                else if (_state == FishingState.CatchResult)
                {
                    hopY = Mathf.Abs(Mathf.Sin(_stateTimer * 7f)) * 0.16f * Mathf.Exp(-_stateTimer * 1.4f);
                }
                else if (_state == FishingState.ChargingCast)
                {
                    leanX = Mathf.Lerp(0f, -12f, _charge01);
                }

                bodyTransform.localScale = new Vector3(
                    _baseBodyScale.x * (1f - breath * 0.4f),
                    _baseBodyScale.y * (1f + breath),
                    _baseBodyScale.z * (1f - breath * 0.4f)
                );
                bodyTransform.localPosition = _baseBodyPos + new Vector3(0f, hopY, 0f);
                bodyTransform.localRotation = Quaternion.Euler(leanX, 0f, waddleZ);
            }

            // 3D Rod pitch flex (positive X tilts forward toward water, negative X pulls back)
            if (rodPivotTransform != null)
            {
                float targetPitch = _baseRodEuler.x + Mathf.Sin(t * 1.8f) * 1.8f;

                switch (_state)
                {
                    case FishingState.ChargingCast:
                        targetPitch = _baseRodEuler.x - Mathf.Lerp(10f, 38f, _charge01);
                        break;
                    case FishingState.Casting:
                        float castT = Mathf.Clamp01(_stateTimer / 0.25f);
                        targetPitch = _baseRodEuler.x + Mathf.Lerp(-32f, 22f, castT);
                        break;
                    case FishingState.BiteAlert:
                        targetPitch = _baseRodEuler.x + 14f + Mathf.Sin(_stateTimer * 28f) * 5f;
                        break;
                    case FishingState.Reeling:
                        float pull = _reelAligned ? -14f : -6f;
                        targetPitch = _baseRodEuler.x + pull + Mathf.Sin(t * 16f) * 4.0f;
                        break;
                    case FishingState.CatchResult:
                        targetPitch = _baseRodEuler.x - 22f;
                        break;
                }

                Quaternion targetRot = Quaternion.Euler(targetPitch, _baseRodEuler.y, _baseRodEuler.z);
                rodPivotTransform.localRotation = Quaternion.Slerp(rodPivotTransform.localRotation, targetRot, dt * 10f);
            }
        }
    }
}
