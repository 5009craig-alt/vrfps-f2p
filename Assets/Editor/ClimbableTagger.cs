// =============================================================
// FILE: ClimbableTagger.cs
// DESCRIPTION: Bulk-add SimpleClimbable to children with colliders, skipping LOD1/2/3.
// PLACE UNDER: Assets/VRFPS Kit/Editor/
// =============================================================
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace VRFPSKit.EditorTools
{
    public static class ClimbableTagger
    {
        [MenuItem("VRFPS/Climbing/Tag Children As Climbable (Selection Root)")]
        public static void TagSelection()
        {
            if (Selection.activeTransform == null)
            {
                Debug.LogWarning("ClimbableTagger: Select a root GameObject first.");
                return;
            }
            TagChildren(Selection.activeTransform);
        }

        public static void TagChildren(Transform root)
        {
            int tagged = 0, skipped = 0;
            foreach (var col in root.GetComponentsInChildren<Collider>(true))
            {
                var t = col.transform;
                var n = t.name;
                if (n.EndsWith(" LOD1") || n.EndsWith(" LOD2") || n.EndsWith(" LOD3")) { skipped++; continue; }

                if (t.GetComponent<VRFPSKit.SimpleClimbable>() == null)
                {
                    t.gameObject.AddComponent<VRFPSKit.SimpleClimbable>();
                    tagged++;
                }
                else skipped++;
            }

            Debug.Log($"ClimbableTagger: Added SimpleClimbable to {tagged} children. Skipped {skipped} (no collider or excluded).");
        }
    }
}
#endif
