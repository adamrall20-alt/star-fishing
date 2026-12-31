using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StarFishing.Fishing
{
    /// <summary>
    /// Core M1 Fishing State Machine:
    /// Idle -> ChargingCast -> Casting -> WaitingForBite -> BiteAlert (Auto-Hook) -> Reeling -> CatchResult.
    /// </summary>
    public class FishingStateMachine : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private FishingLineRenderer lineRenderer;
        [SerializeField] private StarAnglerAnimator anglerAnimator;
        [SerializeField] private SimpleFishingAudio fishingAudio;
        [SerializeField] private Transform waterCastMinPoint;
        [SerializeField] private Transform waterCastMaxPoint;

        [Header("Cast Settings")]
        [SerializeField] private float chargeSpeed = 1.15f;
        [SerializeField] private float perfectZoneMin = 0.74f;
        [SerializeField] private float perfectZoneMax = 0.88f;
        [SerializeField] private float perfectCastLuckBonus = 0.15f;
        [SerializeField] private float castFlightDuration = 0.55f;

        [Header("Wait & Auto-Hook Settings")]
        [SerializeField] private float minBiteWaitSeconds = 1.5f;
        [SerializeField] private float maxBiteWaitSeconds = 3.0f;
        [SerializeField] private float autoHookBitePopSeconds = 0.62f;

        [Header("Reeling Minigame Settings")]
        [SerializeField] private float lanternZoneHalfWidth = 0.135f;
        [SerializeField] private float lanternPushAccel = 3.6f;
        [SerializeField] private float lanternDriftAccel = 2.65f;
        [SerializeField] private float lanternMaxSpeed = 1.25f;
        [SerializeField] private float progressGainPerSecond = 0.27f;
        [SerializeField] private float progressDrainPerSecond = 0.13f;
        [SerializeField] private float initialProgress = 0.28f;

        [Header("M1 Prototype Catch Pool")]
        [SerializeField] private List<CatchDefinition> catchPool = new List<CatchDefinition>();

        public FishingState CurrentState { get; private set; } = FishingState.Idle;
        public bool ExternalInputLocked { get; set; }
        public bool CanFish { get; private set; } = true;
        public Vector3 ActiveCastDirection { get; private set; } = Vector3.right;
        public Vector3 ActiveWaterMinPoint => _hasDynamicCastSpan
            ? _dynamicWaterCastMin
            : (waterCastMinPoint != null ? waterCastMinPoint.position : new Vector3(13.5f, 0.05f, 0f));
        public Vector3 ActiveWaterMaxPoint => _hasDynamicCastSpan
            ? _dynamicWaterCastMax
            : (waterCastMaxPoint != null ? waterCastMaxPoint.position : new Vector3(19.5f, 0.05f, 0f));
        public float CastCharge01 { get; private set; }
        public float PerfectZoneMin => perfectZoneMin;
        public float PerfectZoneMax => perfectZoneMax;
        public bool WasPerfectCast { get; private set; }

        public float LanternZoneCenter { get; private set; } = 0.5f;
        public float LanternZoneHalfWidth => lanternZoneHalfWidth;
        public float CatchStarPosition => _fishAI.Position;
        public bool IsCatchTelegraphingDash => _fishAI.IsTelegraphingDash;
        public float CatchProgress01 { get; private set; }
        public bool IsLanternAligned { get; private set; }
        public CatchDefinition ActiveHookedCatch { get; private set; }

        public event Action<FishingState> OnStateChanged;
        public event Action<bool> OnCanFishChanged;
        public event Action<bool> OnCastReleased;
        public event Action<CaughtStarInstance> OnCatchSucceeded;
        public event Action<string> OnCatchEscaped;

        private readonly LootTableResolver _lootResolver = new LootTableResolver();
        private readonly MutationRoller _mutationRoller = new MutationRoller();
        private readonly FishAIController _fishAI = new FishAIController();

        private float _chargeDirection = 1f;
        private float _stateTimer;
        private float _targetWaitDuration;
        private float _lanternVelocity;
        private int _consecutiveCommons;
        private FishAIPattern? _debugForcedPattern;
        private bool _hasDynamicCastSpan;
        private Vector3 _dynamicWaterCastMin;
        private Vector3 _dynamicWaterCastMax;

        private void Start()
        {
            TransitionTo(FishingState.Idle);
        }

        private void Update()
        {
            CheckDebugPatternHotkeys();
            _stateTimer += Time.deltaTime;

            bool actionDown = IsActionPressedThisFrame();
            bool actionHeld = IsActionHeld();
            bool actionUp = IsActionReleasedThisFrame();

            switch (CurrentState)
            {
                case FishingState.Idle:
                    if (CanFish && !ExternalInputLocked && actionDown)
                    {
                        CastCharge01 = 0f;
                        _chargeDirection = 1f;
                        WasPerfectCast = false;
                        fishingAudio?.PlayChargeStart();
                        TransitionTo(FishingState.ChargingCast);
                    }
                    break;

                case FishingState.ChargingCast:
                    UpdateChargingCast(actionHeld, actionUp);
                    break;

                case FishingState.Casting:
                    if (_stateTimer >= castFlightDuration)
                    {
                        fishingAudio?.PlayPlop();
                        _targetWaitDuration = UnityEngine.Random.Range(minBiteWaitSeconds, maxBiteWaitSeconds);
                        TransitionTo(FishingState.WaitingForBite);
                    }
                    break;

                case FishingState.WaitingForBite:
                    if (_stateTimer >= _targetWaitDuration)
                    {
                        PrepareHookedCatch();
                        fishingAudio?.PlayBiteChime();
                        TransitionTo(FishingState.BiteAlert);
                    }
                    break;

                case FishingState.BiteAlert:
                    // Auto-hook after brief celebratory '!' pop so bites are never missed
                    if (_stateTimer >= autoHookBitePopSeconds)
                    {
                        BeginReeling();
                    }
                    break;

                case FishingState.Reeling:
                    UpdateReeling(actionHeld);
                    break;

                case FishingState.CatchResult:
                    if (_stateTimer >= 0.45f && actionDown)
                    {
                        TransitionTo(FishingState.Idle);
                    }
                    break;
            }
        }

        public void SetCanFish(bool canFish, Vector3 castMinPoint, Vector3 castMaxPoint, Vector3 castDirection)
        {
            if (canFish)
            {
                _hasDynamicCastSpan = true;
                _dynamicWaterCastMin = castMinPoint;
                _dynamicWaterCastMax = castMaxPoint;

                Vector3 flatDir = new Vector3(castDirection.x, 0f, castDirection.z);
                if (flatDir.sqrMagnitude > 0.0001f)
                {
                    ActiveCastDirection = flatDir.normalized;
                }
            }

            if (CanFish != canFish)
            {
                CanFish = canFish;
                OnCanFishChanged?.Invoke(CanFish);
            }
        }

        public void SetCanFish(bool canFish, Transform spotMinPoint, Transform spotMaxPoint)
        {
            if (spotMinPoint != null) waterCastMinPoint = spotMinPoint;
            if (spotMaxPoint != null) waterCastMaxPoint = spotMaxPoint;
            _hasDynamicCastSpan = false;

            if (spotMinPoint != null && spotMaxPoint != null)
            {
                Vector3 dir = spotMaxPoint.position - spotMinPoint.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.0001f)
                {
                    ActiveCastDirection = dir.normalized;
                }
            }

            if (CanFish != canFish)
            {
                CanFish = canFish;
                OnCanFishChanged?.Invoke(CanFish);
            }
        }

        public void DismissCatchResult()
        {
            if (CurrentState == FishingState.CatchResult)
            {
                TransitionTo(FishingState.Idle);
            }
        }

        private void UpdateChargingCast(bool actionHeld, bool actionUp)
        {
            if (actionHeld && !actionUp)
            {
                CastCharge01 += _chargeDirection * chargeSpeed * Time.deltaTime;
                if (CastCharge01 >= 1f)
                {
                    CastCharge01 = 1f;
                    _chargeDirection = -1f;
                }
                else if (CastCharge01 <= 0f)
                {
                    CastCharge01 = 0f;
                    _chargeDirection = 1f;
                }
                anglerAnimator?.SetCharge(CastCharge01);
            }
            else
            {
                WasPerfectCast = CastCharge01 >= perfectZoneMin && CastCharge01 <= perfectZoneMax;
                OnCastReleased?.Invoke(WasPerfectCast);
                fishingAudio?.PlayCastWhoosh(WasPerfectCast);

                Vector3 targetPos = ComputeWaterLandingPosition(CastCharge01);
                lineRenderer?.BeginCast(targetPos, castFlightDuration);
                TransitionTo(FishingState.Casting);
            }
        }

        private void PrepareHookedCatch()
        {
            if (catchPool == null || catchPool.Count == 0)
            {
                ActiveHookedCatch = new CatchDefinition
                {
                    id = "twinkle_minnow",
                    displayName = "Twinkle Minnow",
                    rarity = StarRarity.Common,
                    aiPattern = FishAIPattern.LazyDrifter,
                    minWeightKg = 0.25f,
                    maxWeightKg = 1.2f,
                    baseValueStarbits = 25,
                    spawnWeight = 50f,
                    difficulty = 0.9f
                };
                return;
            }

            if (_debugForcedPattern.HasValue)
            {
                foreach (CatchDefinition c in catchPool)
                {
                    if (c.aiPattern == _debugForcedPattern.Value)
                    {
                        ActiveHookedCatch = c;
                        _debugForcedPattern = null;
                        return;
                    }
                }
                _debugForcedPattern = null;
            }

            LootRollContext ctx = new LootRollContext
            {
                luckBonus = WasPerfectCast ? perfectCastLuckBonus : 0f,
                rareAndMythicWeatherMultiplier = 1f,
                consecutiveCommons = _consecutiveCommons
            };
            ActiveHookedCatch = _lootResolver.ResolveCatch(catchPool, ctx);
        }

        private void BeginReeling()
        {
            LanternZoneCenter = 0.5f;
            _lanternVelocity = 0f;
            CatchProgress01 = initialProgress;
            IsLanternAligned = true;

            FishAIPattern pattern = ActiveHookedCatch != null ? ActiveHookedCatch.aiPattern : FishAIPattern.LazyDrifter;
            float diff = ActiveHookedCatch != null ? ActiveHookedCatch.difficulty : 1.0f;
            _fishAI.Reset(pattern, diff, 0.5f);

            TransitionTo(FishingState.Reeling);
        }

        private void UpdateReeling(bool actionHeld)
        {
            float dt = Time.deltaTime;

            // Player-controlled Lantern Zone (Horizontal Fisch-style: hold pushes right, release drifts left)
            float accel = actionHeld ? lanternPushAccel : -lanternDriftAccel;
            _lanternVelocity = Mathf.Clamp(_lanternVelocity + accel * dt, -lanternMaxSpeed, lanternMaxSpeed);
            LanternZoneCenter += _lanternVelocity * dt;

            float minCenter = lanternZoneHalfWidth;
            float maxCenter = 1f - lanternZoneHalfWidth;
            if (LanternZoneCenter < minCenter)
            {
                LanternZoneCenter = minCenter;
                _lanternVelocity = Mathf.Max(0f, -_lanternVelocity * 0.25f);
            }
            else if (LanternZoneCenter > maxCenter)
            {
                LanternZoneCenter = maxCenter;
                _lanternVelocity = Mathf.Min(0f, -_lanternVelocity * 0.25f);
            }

            // Step hooked Star-Catch AI
            float fishPos = _fishAI.Step(dt);

            // Check overlap
            IsLanternAligned = Mathf.Abs(fishPos - LanternZoneCenter) <= lanternZoneHalfWidth;
            anglerAnimator?.SetReelAligned(IsLanternAligned);

            if (IsLanternAligned)
            {
                CatchProgress01 = Mathf.Clamp01(CatchProgress01 + progressGainPerSecond * dt);
                fishingAudio?.TryPlayReelTick(CatchProgress01, true);
            }
            else
            {
                CatchProgress01 = Mathf.Clamp01(CatchProgress01 - progressDrainPerSecond * dt);
            }

            if (CatchProgress01 >= 1f)
            {
                CompleteCatch();
            }
            else if (CatchProgress01 <= 0f)
            {
                fishingAudio?.PlayEscape();
                OnCatchEscaped?.Invoke("It slipped back into the stars...");
                TransitionTo(FishingState.Idle);
            }
        }

        private void CompleteCatch()
        {
            CatchDefinition def = ActiveHookedCatch;
            if (def.rarity == StarRarity.Common)
            {
                _consecutiveCommons++;
            }
            else
            {
                _consecutiveCommons = 0;
            }

            float luck = WasPerfectCast ? perfectCastLuckBonus : 0f;
            float weightKg = _lootResolver.RollWeightKg(def, luck);
            MutationType mutation = _mutationRoller.RollMutation(new MutationRollContext
            {
                baseMutationChance = MutationRoller.DefaultBaseMutationChance,
                bonusChance = WasPerfectCast ? 0.10f : 0f
            });
            int starbits = MutationRoller.CalculateStarbitValue(def, weightKg, mutation);

            CaughtStarInstance result = new CaughtStarInstance
            {
                definition = def,
                weightKg = weightKg,
                mutation = mutation,
                valueStarbits = starbits,
                wasPerfectCast = WasPerfectCast
            };

            fishingAudio?.PlayCatchFanfare(def.rarity);
            TransitionTo(FishingState.CatchResult);
            OnCatchSucceeded?.Invoke(result);
        }

        private Vector3 ComputeWaterLandingPosition(float charge01)
        {
            Vector3 minP = ActiveWaterMinPoint;
            Vector3 maxP = ActiveWaterMaxPoint;
            Vector3 pos = Vector3.Lerp(minP, maxP, Mathf.Clamp01(charge01));

            Vector3 castDir = maxP - minP;
            castDir.y = 0f;
            if (castDir.sqrMagnitude > 0.0001f)
            {
                castDir.Normalize();
                Vector3 lateral = new Vector3(-castDir.z, 0f, castDir.x);
                pos += lateral * UnityEngine.Random.Range(-0.65f, 0.65f);
            }

            pos.y = minP.y;
            return pos;
        }

        private void TransitionTo(FishingState next)
        {
            CurrentState = next;
            _stateTimer = 0f;
            anglerAnimator?.SetState(next);
            lineRenderer?.SetState(next);
            OnStateChanged?.Invoke(next);
        }

        private void CheckDebugPatternHotkeys()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;
            if (kb.digit1Key.wasPressedThisFrame) _debugForcedPattern = FishAIPattern.LazyDrifter;
            else if (kb.digit2Key.wasPressedThisFrame) _debugForcedPattern = FishAIPattern.ZigZagDart;
            else if (kb.digit3Key.wasPressedThisFrame) _debugForcedPattern = FishAIPattern.GravityPulse;
            else if (kb.digit4Key.wasPressedThisFrame) _debugForcedPattern = FishAIPattern.ShootingStarDash;
        }

        private static bool IsActionPressedThisFrame()
        {
            bool kb = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
            bool mouse = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            return kb || mouse;
        }

        private static bool IsActionHeld()
        {
            bool kb = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
            bool mouse = Mouse.current != null && Mouse.current.leftButton.isPressed;
            return kb || mouse;
        }

        private static bool IsActionReleasedThisFrame()
        {
            bool kb = Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame;
            bool mouse = Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame;
            return kb || mouse;
        }
    }
}
