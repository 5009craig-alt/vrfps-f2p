// =============================================================
// FILE: SimpleClimbable.cs
// DESCRIPTION: Ensures climbable surfaces are solid (non-trigger) and draws gizmos.
// PLACE UNDER: Assets/VRFPS Kit/Scripts/XR/
// =============================================================
using UnityEngine;

namespace VRFPSKit
{
    [AddComponentMenu("VRFPS/Climbing/Simple Climbable Surface")]
    public class SimpleClimbable : MonoBehaviour
    {
        Collider _col;

        void Reset()
        {
            _col = GetComponent<Collider>();
            if (_col == null) _col = gameObject.AddComponent<BoxCollider>();
            _col.isTrigger = false; // surfaces should be solid

            var rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
#if UNITY_EDITOR
                DestroyImmediate(rb);
#else
                Destroy(rb);
#endif
            }
        }

        void OnValidate()
        {
            _col = GetComponent<Collider>();
            if (_col != null) _col.isTrigger = false;
        }

        void OnDrawGizmosSelected()
        {
            var c = GetComponent<Collider>();
            if (c == null) return;

            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0f, 1f, 1f, 0.15f);

            if (c is BoxCollider b)
            {
                Gizmos.DrawCube(b.center, b.size);
                Gizmos.color = new Color(0f, 1f, 1f, 0.8f);
                Gizmos.DrawWireCube(b.center, b.size);
            }
        }
    }
}
