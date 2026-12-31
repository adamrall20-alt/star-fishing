using UnityEngine;

namespace StarFishing.World
{
    /// <summary>
    /// Animates a cluster of stylized 3D water bubbles rising and popping gently on the water surface.
    /// </summary>
    public class WaterBubbleSpot : MonoBehaviour
    {
        [SerializeField] private Transform[] bubbles;
        [SerializeField] private Transform ringTransform;
        [SerializeField] private float riseHeight = 0.48f;
        [SerializeField] private float cycleSpeed = 0.65f;

        private Vector3[] _baseLocalPos;
        private float[] _baseScale;

        private void Awake()
        {
            if (bubbles == null) return;
            _baseLocalPos = new Vector3[bubbles.Length];
            _baseScale = new float[bubbles.Length];
            for (int i = 0; i < bubbles.Length; i++)
            {
                if (bubbles[i] == null) continue;
                _baseLocalPos[i] = bubbles[i].localPosition;
                _baseScale[i] = bubbles[i].localScale.x;
            }
        }

        private void Update()
        {
            float t = Time.time;

            if (ringTransform != null)
            {
                float pulse = 1.0f + Mathf.Sin(t * 2.4f) * 0.08f;
                ringTransform.localScale = new Vector3(pulse, 1f, pulse);
            }

            if (bubbles == null) return;
            for (int i = 0; i < bubbles.Length; i++)
            {
                Transform b = bubbles[i];
                if (b == null) continue;

                float phase = Mathf.Repeat(t * cycleSpeed + i * 0.23f, 1.0f);
                float yOffset = Mathf.Lerp(-0.12f, riseHeight, phase);
                float swayX = Mathf.Sin(t * 2.6f + i * 1.7f) * 0.08f;
                float swayZ = Mathf.Cos(t * 2.2f + i * 1.3f) * 0.08f;

                b.localPosition = _baseLocalPos[i] + new Vector3(swayX, yOffset, swayZ);

                float scaleCurve = Mathf.Sin(phase * Mathf.PI);
                float s = _baseScale[i] * Mathf.Lerp(0.35f, 1.15f, scaleCurve);
                b.localScale = Vector3.one * s;
            }
        }
    }
}
