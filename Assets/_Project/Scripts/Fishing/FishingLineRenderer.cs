using System.Collections.Generic;
using UnityEngine;

namespace StarFishing.Fishing
{
    /// <summary>
    /// Renders the glowing quadratic Bezier fishing line, bobber motion, and expanding starlight ripples.
    /// </summary>
    public class FishingLineRenderer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private Transform rodTipTransform;
        [SerializeField] private Transform bobberTransform;
        [SerializeField] private Sprite rippleSprite;

        [Header("Line Style")]
        [SerializeField] private int curveSegments = 24;
        [SerializeField] private float waitingSag = 0.85f;
        [SerializeField] private float reelingSag = 0.12f;

        private readonly List<RippleEffect> _ripples = new List<RippleEffect>();
        private Vector3 _waterTargetPos;
        private float _castTimer;
        private float _castDuration = 0.55f;
        private float _rippleCooldown;
        private FishingState _state = FishingState.Idle;
        private bool _lineVisible;

        private class RippleEffect
        {
            public GameObject go;
            public SpriteRenderer sr;
            public float age;
            public float lifetime;
            public float maxScale;
        }

        private void Awake()
        {
            if (lineRenderer != null)
            {
                lineRenderer.positionCount = curveSegments;
                lineRenderer.enabled = false;
            }
            if (bobberTransform != null)
            {
                bobberTransform.gameObject.SetActive(false);
            }
        }

        public void BeginCast(Vector3 targetWaterPos, float duration)
        {
            _waterTargetPos = targetWaterPos;
            _castDuration = Mathf.Max(0.15f, duration);
            _castTimer = 0f;
            _lineVisible = true;
            _state = FishingState.Casting;

            if (lineRenderer != null) lineRenderer.enabled = true;
            if (bobberTransform != null)
            {
                bobberTransform.gameObject.SetActive(true);
                bobberTransform.position = rodTipTransform != null ? rodTipTransform.position : transform.position;
            }
        }

        public void SetState(FishingState state)
        {
            _state = state;
            if (state == FishingState.Idle || state == FishingState.ChargingCast)
            {
                _lineVisible = false;
                if (lineRenderer != null) lineRenderer.enabled = false;
                if (bobberTransform != null) bobberTransform.gameObject.SetActive(false);
            }
            else if (state == FishingState.WaitingForBite)
            {
                SpawnRipple(_waterTargetPos, 1.35f, 0.9f);
                _rippleCooldown = 0.9f;
            }
            else if (state == FishingState.BiteAlert)
            {
                SpawnRipple(_waterTargetPos, 2.0f, 0.7f);
            }
        }

        public Vector3 GetBobberWorldPosition()
        {
            return bobberTransform != null ? bobberTransform.position : _waterTargetPos;
        }

        private void Update()
        {
            UpdateRipples(Time.deltaTime);

            if (!_lineVisible || rodTipTransform == null || bobberTransform == null)
            {
                return;
            }

            Vector3 start = rodTipTransform.position;

            if (_state == FishingState.Casting)
            {
                _castTimer += Time.deltaTime;
                float u = Mathf.Clamp01(_castTimer / _castDuration);
                float arcHeight = Mathf.Sin(u * Mathf.PI) * 2.4f;
                Vector3 pos = Vector3.Lerp(start, _waterTargetPos, u);
                pos.y += arcHeight;
                bobberTransform.position = pos;
                DrawBezier(start, pos, 0.25f);
                return;
            }

            // Floating / biting / reeling bobber motion
            Vector3 bobPos = _waterTargetPos;
            float sag = waitingSag;

            if (_state == FishingState.WaitingForBite)
            {
                bobPos.y += Mathf.Sin(Time.time * 3.0f) * 0.08f;
                _rippleCooldown -= Time.deltaTime;
                if (_rippleCooldown <= 0f)
                {
                    SpawnRipple(bobPos, 1.25f, 1.15f);
                    _rippleCooldown = 1.25f;
                }
            }
            else if (_state == FishingState.BiteAlert)
            {
                bobPos.y -= 0.22f + Mathf.Sin(Time.time * 30f) * 0.05f;
                sag = 0.25f;
            }
            else if (_state == FishingState.Reeling)
            {
                bobPos.x += Mathf.Sin(Time.time * 9.5f) * 0.35f;
                bobPos.y += Mathf.Cos(Time.time * 13f) * 0.12f;
                sag = reelingSag;

                _rippleCooldown -= Time.deltaTime;
                if (_rippleCooldown <= 0f)
                {
                    SpawnRipple(bobPos, 1.5f, 0.65f);
                    _rippleCooldown = 0.42f;
                }
            }
            else if (_state == FishingState.CatchResult)
            {
                bobPos = Vector3.Lerp(bobberTransform.position, start + new Vector3(0.4f, -0.5f, 0f), Time.deltaTime * 6f);
                sag = 0.15f;
            }

            bobberTransform.position = bobPos;
            DrawBezier(start, bobPos, sag);
        }

        private void DrawBezier(Vector3 p0, Vector3 p2, float sag)
        {
            if (lineRenderer == null) return;
            if (lineRenderer.positionCount != curveSegments)
            {
                lineRenderer.positionCount = curveSegments;
            }

            Vector3 mid = (p0 + p2) * 0.5f;
            mid.y -= sag;

            for (int i = 0; i < curveSegments; i++)
            {
                float t = i / (float)(curveSegments - 1);
                float omt = 1f - t;
                Vector3 pt = (omt * omt * p0) + (2f * omt * t * mid) + (t * t * p2);
                pt.z = -0.2f;
                lineRenderer.SetPosition(i, pt);
            }
        }

        public void SpawnRipple(Vector3 pos, float maxScale, float lifetime)
        {
            if (rippleSprite == null) return;

            GameObject go = new GameObject("StarRipple");
            go.transform.position = new Vector3(pos.x, pos.y - 0.05f, -0.1f);
            go.transform.localScale = new Vector3(0.25f, 0.14f, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = rippleSprite;
            sr.sortingOrder = 5;
            sr.color = new Color(1f, 0.95f, 0.82f, 0.85f);

            _ripples.Add(new RippleEffect
            {
                go = go,
                sr = sr,
                age = 0f,
                lifetime = lifetime,
                maxScale = maxScale
            });
        }

        private void UpdateRipples(float dt)
        {
            for (int i = _ripples.Count - 1; i >= 0; i--)
            {
                RippleEffect r = _ripples[i];
                r.age += dt;
                float u = Mathf.Clamp01(r.age / r.lifetime);

                if (r.go != null)
                {
                    float s = Mathf.Lerp(0.25f, r.maxScale, u);
                    // Squashed vertically for 2.5D water perspective
                    r.go.transform.localScale = new Vector3(s, s * 0.52f, 1f);
                }
                if (r.sr != null)
                {
                    Color c = r.sr.color;
                    c.a = (1f - u) * 0.8f;
                    r.sr.color = c;
                }

                if (u >= 1f)
                {
                    if (r.go != null) Destroy(r.go);
                    _ripples.RemoveAt(i);
                }
            }
        }
    }
}
