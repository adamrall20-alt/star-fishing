using System;

namespace StarFishing.Fishing
{
    /// <summary>
    /// Pure C# simulation of the 4 Star-Catch reeling AI movement patterns in normalized [0..1] bar space.
    /// </summary>
    public class FishAIController
    {
        public float Position { get; private set; } = 0.5f;
        public float Velocity { get; private set; }
        public bool IsTelegraphingDash { get; private set; }
        public FishAIPattern Pattern { get; private set; } = FishAIPattern.LazyDrifter;

        private readonly Random _rng;
        private float _difficulty = 1.0f;
        private float _elapsed;
        private float _targetPos = 0.5f;
        private float _stateTimer;
        private int _phaseIndex; // Used for ZigZag pause/dart & ShootingStar idle/telegraph/dash

        public FishAIController(int? seed = null)
        {
            _rng = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public void Reset(FishAIPattern pattern, float difficulty = 1.0f, float startPosition = 0.5f)
        {
            Pattern = pattern;
            _difficulty = Math.Max(0.3f, difficulty);
            Position = Clamp01(startPosition);
            Velocity = 0f;
            IsTelegraphingDash = false;
            _elapsed = 0f;
            _targetPos = Position;
            _stateTimer = 0.35f;
            _phaseIndex = 0;
        }

        public float Step(float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return Position;
            }

            _elapsed += deltaTime;
            float prev = Position;

            switch (Pattern)
            {
                case FishAIPattern.LazyDrifter:
                    StepLazyDrifter(deltaTime);
                    break;
                case FishAIPattern.ZigZagDart:
                    StepZigZagDart(deltaTime);
                    break;
                case FishAIPattern.GravityPulse:
                    StepGravityPulse(deltaTime);
                    break;
                case FishAIPattern.ShootingStarDash:
                    StepShootingStarDash(deltaTime);
                    break;
            }

            Position = Clamp(Position, 0.06f, 0.94f);
            Velocity = (Position - prev) / deltaTime;
            return Position;
        }

        private void StepLazyDrifter(float dt)
        {
            IsTelegraphingDash = false;
            // Smooth overlapping sine waves for cozy, predictable drifting
            float speed = 0.85f * _difficulty;
            float desired = 0.5f
                + 0.28f * (float)Math.Sin(_elapsed * speed * 1.4f)
                + 0.12f * (float)Math.Sin(_elapsed * speed * 0.65f + 1.1f);
            Position = MoveTowards(Position, desired, 0.42f * _difficulty * dt);
        }

        private void StepZigZagDart(float dt)
        {
            IsTelegraphingDash = false;
            _stateTimer -= dt;
            if (_stateTimer <= 0f)
            {
                if (_phaseIndex == 0)
                {
                    // Pick a playful hop away from current position
                    float dir = Position < 0.5f ? 1f : -1f;
                    if (_rng.NextDouble() < 0.35) dir = -dir;
                    float dist = 0.18f + (float)_rng.NextDouble() * 0.24f;
                    _targetPos = Clamp(Position + dir * dist, 0.10f, 0.90f);
                    _stateTimer = 0.45f / Math.Min(1.4f, _difficulty);
                    _phaseIndex = 1;
                }
                else
                {
                    // Brief pause so the player can catch up
                    _stateTimer = 0.38f + (float)_rng.NextDouble() * 0.25f;
                    _phaseIndex = 0;
                }
            }

            float moveSpeed = _phaseIndex == 1 ? 0.95f * _difficulty : 0.12f;
            Position = MoveTowards(Position, _targetPos, moveSpeed * dt);
        }

        private void StepGravityPulse(float dt)
        {
            IsTelegraphingDash = false;
            // Rhythmic elastic pulls toward edges, then rebounding toward center
            float cycle = _elapsed * (1.25f * _difficulty);
            float pulse = (float)Math.Sin(cycle);
            float shaped = Math.Sign(pulse) * (float)Math.Pow(Math.Abs(pulse), 0.65);
            float edgeTarget = 0.5f + shaped * 0.40f;

            // Spring-like pull toward the pulsing target
            float accel = (edgeTarget - Position) * (14.0f * _difficulty);
            Velocity = (Velocity + accel * dt) * (float)Math.Exp(-4.2 * dt);
            Position += Velocity * dt;
        }

        private void StepShootingStarDash(float dt)
        {
            _stateTimer -= dt;

            if (_phaseIndex == 0)
            {
                // Phase 0: Gentle drift before telegraph
                IsTelegraphingDash = false;
                float drift = 0.5f + 0.18f * (float)Math.Sin(_elapsed * 1.6f);
                Position = MoveTowards(Position, drift, 0.28f * dt);

                if (_stateTimer <= 0f)
                {
                    // Enter telegraph flash!
                    _phaseIndex = 1;
                    _stateTimer = 0.38f;
                    IsTelegraphingDash = true;
                    // Pick a dramatic destination on the opposite side
                    _targetPos = Position < 0.5f
                        ? 0.72f + (float)_rng.NextDouble() * 0.18f
                        : 0.10f + (float)_rng.NextDouble() * 0.18f;
                }
            }
            else if (_phaseIndex == 1)
            {
                // Phase 1: Telegraph flash (holds nearly still, vibrating slightly)
                IsTelegraphingDash = true;
                if (_stateTimer <= 0f)
                {
                    _phaseIndex = 2;
                    _stateTimer = 0.36f;
                    IsTelegraphingDash = false;
                }
            }
            else
            {
                // Phase 2: Fast Shooting Star Dash!
                IsTelegraphingDash = false;
                Position = MoveTowards(Position, _targetPos, 1.85f * _difficulty * dt);

                if (_stateTimer <= 0f || Math.Abs(Position - _targetPos) < 0.01f)
                {
                    _phaseIndex = 0;
                    _stateTimer = 0.95f + (float)_rng.NextDouble() * 0.55f;
                }
            }
        }

        private static float MoveTowards(float current, float target, float maxDelta)
        {
            if (Math.Abs(target - current) <= maxDelta) return target;
            return current + Math.Sign(target - current) * maxDelta;
        }

        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);
        private static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
    }
}
