using UnityEngine;

namespace Bnu54Memorial.Rendering
{
    /// <summary>Supplies the legacy tree bending inputs to URP mesh trees on Terrain.</summary>
    [ExecuteAlways]
    [RequireComponent(typeof(WindZone))]
    [DisallowMultipleComponent]
    public sealed class URPTreeWindDriver : MonoBehaviour
    {
        static readonly int WindId = Shader.PropertyToID("_MemorialTreeWind");
        WindZone windZone;

        void OnEnable()
        {
            windZone = GetComponent<WindZone>();
            Update();
        }

        void Update()
        {
            if (windZone == null || !windZone.gameObject.activeInHierarchy || windZone.mode != WindZoneMode.Directional)
            {
                Shader.SetGlobalVector(WindId, Vector4.zero);
                return;
            }

            float pulse = Mathf.Sin(Time.time * windZone.windPulseFrequency * Mathf.PI * 2f);
            float strength = Mathf.Max(0f, windZone.windMain + pulse * windZone.windPulseMagnitude);
            Vector3 direction = transform.forward * (strength * 0.1f);
            Shader.SetGlobalVector(WindId,
                new Vector4(direction.x, direction.y, direction.z, windZone.windTurbulence));
        }

        void OnDisable() => Shader.SetGlobalVector(WindId, Vector4.zero);
    }
}
