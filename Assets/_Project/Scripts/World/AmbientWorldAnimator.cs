using UnityEngine;

namespace StarFishing.World
{
    /// <summary>
    /// Brings Starlight Pier alive with cozy ambient motion:
    /// - Rotating volumetric lighthouse beacon beam
    /// - Slowly drifting & bobbing 3D pillowy clouds
    /// - Pulsing golden star-ledge fishing ring
    /// - Warm flickering pier & lighthouse lanterns
    /// - Gently swimming ambient glowing star-fish silhouettes in the water
    /// </summary>
    public class AmbientWorldAnimator : MonoBehaviour
    {
        [SerializeField] private Transform lighthouseBeamPivot;
        [SerializeField] private Transform fishingLedgeRing;
        [SerializeField] private Light pierLanternLight;
        [SerializeField] private Light lighthouseLight;
        [SerializeField] private Transform[] driftingClouds;
        [SerializeField] private Transform[] swimmingStarFish;

        private Vector3[] _cloudBasePos;
        private Vector3[] _fishBasePos;
        private Vector3 _ringBaseScale = Vector3.one;
        private float _pierBaseIntensity = 5.5f;
        private float _lhBaseIntensity = 7.5f;

        private void Start()
        {
            if (driftingClouds != null)
            {
                _cloudBasePos = new Vector3[driftingClouds.Length];
                for (int i = 0; i < driftingClouds.Length; i++)
                {
                    if (driftingClouds[i] != null) _cloudBasePos[i] = driftingClouds[i].localPosition;
                }
            }

            if (swimmingStarFish != null)
            {
                _fishBasePos = new Vector3[swimmingStarFish.Length];
                for (int i = 0; i < swimmingStarFish.Length; i++)
                {
                    if (swimmingStarFish[i] != null) _fishBasePos[i] = swimmingStarFish[i].position;
                }
            }

            if (fishingLedgeRing != null) _ringBaseScale = fishingLedgeRing.localScale;
            if (pierLanternLight != null) _pierBaseIntensity = pierLanternLight.intensity;
            if (lighthouseLight != null) _lhBaseIntensity = lighthouseLight.intensity;
        }

        private void Update()
        {
            float t = Time.time;

            // Slow dreamy lighthouse sweep
            if (lighthouseBeamPivot != null)
            {
                lighthouseBeamPivot.Rotate(Vector3.up, 18f * Time.deltaTime, Space.Self);
            }

            // Gentle breathing pulse on the glowing fishing spot ring
            if (fishingLedgeRing != null)
            {
                float pulse = 1f + Mathf.Sin(t * 2.6f) * 0.055f;
                fishingLedgeRing.localScale = new Vector3(_ringBaseScale.x * pulse, _ringBaseScale.y, _ringBaseScale.z * pulse);
                fishingLedgeRing.Rotate(Vector3.up, 14f * Time.deltaTime, Space.Self);
            }

            // Warm cozy lantern flickers
            if (pierLanternLight != null)
            {
                pierLanternLight.intensity = _pierBaseIntensity + Mathf.Sin(t * 4.7f) * 0.28f + Mathf.Sin(t * 9.3f) * 0.12f;
            }
            if (lighthouseLight != null)
            {
                lighthouseLight.intensity = _lhBaseIntensity + Mathf.Sin(t * 2.2f) * 0.45f;
            }

            // Pillowy clouds gently bobbing & swaying across the horizon
            if (driftingClouds != null && _cloudBasePos != null)
            {
                for (int i = 0; i < driftingClouds.Length; i++)
                {
                    Transform c = driftingClouds[i];
                    if (c == null) continue;
                    float phase = i * 1.7f;
                    float bobY = Mathf.Sin(t * 0.55f + phase) * 0.35f;
                    float driftZ = Mathf.Sin(t * 0.18f + phase) * 1.8f;
                    c.localPosition = _cloudBasePos[i] + new Vector3(0f, bobY, driftZ);
                }
            }

            // Ambient glowing star-fish silhouettes lazily circling in the starry sea
            if (swimmingStarFish != null && _fishBasePos != null)
            {
                for (int i = 0; i < swimmingStarFish.Length; i++)
                {
                    Transform f = swimmingStarFish[i];
                    if (f == null) continue;
                    float speed = 0.45f + (i % 3) * 0.15f;
                    float radius = 1.6f + (i % 2) * 0.9f;
                    float angle = t * speed + i * 2.1f;
                    Vector3 offset = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(t * 1.8f + i) * 0.04f, Mathf.Sin(angle) * radius);
                    Vector3 nextPos = _fishBasePos[i] + offset;
                    Vector3 dir = nextPos - f.position;
                    dir.y = 0f;
                    if (dir.sqrMagnitude > 0.0001f)
                    {
                        f.rotation = Quaternion.Slerp(f.rotation, Quaternion.LookRotation(dir.normalized, Vector3.up), Time.deltaTime * 5f);
                    }
                    f.position = nextPos;
                }
            }
        }
    }
}
