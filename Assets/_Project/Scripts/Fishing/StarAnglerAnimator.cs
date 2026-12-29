using UnityEngine;

namespace StarFishing.Fishing
{
    /// <summary>
    /// Cozy 3D Animal Crossing-style procedural animation for the sculpted Star-Angler chibi
    /// and Driftwood Lantern Rod: walking waddle, squash-and-stretch hops, head tilt,
    /// fluttering knit scarf tail, articulated limbs, rod arc flex, and warm lantern flicker.
    /// </summary>
    public class StarAnglerAnimator : MonoBehaviour
    {
        [SerializeField] private Transform bodyTransform;
        [SerializeField] private Transform headTransform;
        [SerializeField] private Transform scarfTailTransform;
        [SerializeField] private Transform leftLegTransform;
        [SerializeField] private Transform rightLegTransform;
        [SerializeField] private Transform leftArmTransform;
        [SerializeField] private Transform rightArmTransform;
        [SerializeField] private Transform rodPivotTransform;
        [SerializeField] private Light lanternLight;

        private Vector3 _baseBodyScale = Vector3.one;
        private Vector3 _baseBodyPos;
        private Vector3 _baseRodEuler;
        private Quaternion _baseHeadRot = Quaternion.identity;
        private Quaternion _baseScarfRot = Quaternion.identity;
        private float _baseLanternIntensity = 3.2f;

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
            if (headTransform != null)
            {
                _baseHeadRot = headTransform.localRotation;
            }
            if (scarfTailTransform != null)
            {
                _baseScarfRot = scarfTailTransform.localRotation;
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

            // Warm cozy lantern flicker
            if (lanternLight != null)
            {
                float flicker = Mathf.Sin(t * 5.2f) * 0.18f + Mathf.Sin(t * 11.7f) * 0.08f;
                lanternLight.intensity = _baseLanternIntensity + flicker;
            }

            // Walking waddle cycle
            if (_walkSpeed01 > 0.05f && _state == FishingState.Idle)
            {
                _walkCycle += dt * 11.8f * _walkSpeed01;
            }
            else
            {
                _walkCycle = Mathf.Lerp(_walkCycle, Mathf.Round(_walkCycle / Mathf.PI) * Mathf.PI, dt * 8f);
            }

            float swing = Mathf.Sin(_walkCycle) * 30f * _walkSpeed01;
            if (leftLegTransform != null) leftLegTransform.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (rightLegTransform != null) rightLegTransform.localRotation = Quaternion.Euler(-swing, 0f, 0f);

            // Expressive arms
            float leftArmPitch = -swing * 0.72f;
            float rightArmPitch = swing * 0.32f - 28f;
            if (_state == FishingState.ChargingCast)
            {
                rightArmPitch = Mathf.Lerp(-28f, -58f, _charge01);
                leftArmPitch = Mathf.Lerp(0f, -24f, _charge01);
            }
            else if (_state == FishingState.Casting)
            {
                float castT = Mathf.Clamp01(_stateTimer / 0.24f);
                rightArmPitch = Mathf.Lerp(-55f, 12f, castT);
            }
            else if (_state == FishingState.Reeling)
            {
                rightArmPitch = -36f + Mathf.Sin(t * 14f) * 6f;
                leftArmPitch = -32f + Mathf.Cos(t * 14f) * 10f;
            }
            else if (_state == FishingState.CatchResult)
            {
                leftArmPitch = -115f + Mathf.Sin(t * 8f) * 8f;
                rightArmPitch = -55f;
            }

            if (leftArmTransform != null)
            {
                leftArmTransform.localRotation = Quaternion.Slerp(
                    leftArmTransform.localRotation,
                    Quaternion.Euler(leftArmPitch, 0f, 12f),
                    dt * 12f);
            }
            if (rightArmTransform != null)
            {
                rightArmTransform.localRotation = Quaternion.Slerp(
                    rightArmTransform.localRotation,
                    Quaternion.Euler(rightArmPitch, 0f, -10f),
                    dt * 12f);
            }

            // Cute expressive head bob & tilt
            if (headTransform != null)
            {
                float headTiltZ = Mathf.Sin(t * 1.4f) * 3.5f - Mathf.Sin(_walkCycle) * 4.5f * _walkSpeed01;
                float headPitch = Mathf.Sin(t * 2.1f) * 2.0f;
                if (_state == FishingState.BiteAlert) headPitch = -10f;
                else if (_state == FishingState.CatchResult) headPitch = -14f + Mathf.Sin(t * 6f) * 3f;
                else if (_state == FishingState.WaitingForBite) headPitch = 6f + Mathf.Sin(t * 1.2f) * 2.5f;

                Quaternion targetHead = _baseHeadRot * Quaternion.Euler(headPitch, 0f, headTiltZ);
                headTransform.localRotation = Quaternion.Slerp(headTransform.localRotation, targetHead, dt * 8f);
            }

            // Cozy fluttering knit scarf tail in the twilight breeze!
            if (scarfTailTransform != null)
            {
                float breeze = Mathf.Sin(t * 3.2f) * 7.5f + Mathf.Sin(t * 5.8f) * 3.0f;
                float walkLift = _walkSpeed01 * 18f + Mathf.Abs(Mathf.Sin(_walkCycle)) * 6f * _walkSpeed01;
                scarfTailTransform.localRotation = _baseScarfRot * Quaternion.Euler(walkLift + breeze * 0.6f, 0f, breeze);
            }

            // Body breathing, squash-and-stretch walk hop, and fishing lean
            if (bodyTransform != null)
            {
                float breath = Mathf.Sin(t * 2.4f) * 0.022f;
                float hop01 = Mathf.Abs(Mathf.Sin(_walkCycle)) * _walkSpeed01;
                float hopY = hop01 * 0.10f;
                float waddleZ = Mathf.Sin(_walkCycle) * 5.0f * _walkSpeed01;
                float leanX = _walkSpeed01 * 4.5f;
                float squash = (hop01 - 0.5f) * 0.05f * _walkSpeed01;

                if (_state == FishingState.BiteAlert)
                {
                    hopY = Mathf.Abs(Mathf.Sin(_stateTimer * 16f)) * 0.18f;
                    squash = hopY * 0.35f;
                }
                else if (_state == FishingState.Reeling)
                {
                    leanX = -10f + Mathf.Sin(t * (_reelAligned ? 12f : 18f)) * 3.5f;
                }
                else if (_state == FishingState.CatchResult)
                {
                    hopY = Mathf.Abs(Mathf.Sin(_stateTimer * 7f)) * 0.18f * Mathf.Exp(-_stateTimer * 1.3f);
                    squash = hopY * 0.35f;
                }
                else if (_state == FishingState.ChargingCast)
                {
                    leanX = Mathf.Lerp(0f, -12f, _charge01);
                }

                bodyTransform.localScale = new Vector3(
                    _baseBodyScale.x * (1f - breath * 0.4f - squash * 0.5f),
                    _baseBodyScale.y * (1f + breath + squash),
                    _baseBodyScale.z * (1f - breath * 0.4f - squash * 0.5f)
                );
                bodyTransform.localPosition = _baseBodyPos + new Vector3(0f, hopY, 0f);
                bodyTransform.localRotation = Quaternion.Euler(leanX, 0f, waddleZ);
            }

            // 3D Driftwood Lantern Rod flex
            if (rodPivotTransform != null)
            {
                float targetPitch = _baseRodEuler.x + Mathf.Sin(t * 1.8f) * 2.0f;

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
