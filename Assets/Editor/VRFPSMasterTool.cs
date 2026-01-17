// =============================================================
// FILE: VRFPSMasterTool.cs
// DESCRIPTION: Editor window to author and save master settings + quick scene checks.
// Saves to Assets/VRFPS Kit/Resources/VRFPSMasterSettings.asset so runtime can load it.
// PLACE UNDER: Assets/VRFPS Kit/Editor/
// =============================================================
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace VRFPSKit.EditorTools
{
    public class VRFPSMasterTool : EditorWindow
    {
        VRFPSKit.VRFPSMasterSettings settingsAsset;

        [MenuItem("VRFPS/Master Settings")]
        public static void Open() => GetWindow<VRFPSMasterTool>("VRFPS – Master Settings");

        void OnEnable()
        {
            LoadOrCreateSettingsAsset();
        }

        void OnGUI()
        {
            if (settingsAsset == null) LoadOrCreateSettingsAsset();

            EditorGUILayout.LabelField("Climbing", EditorStyles.boldLabel);
            settingsAsset.climbButton = (VRFPSKit.ClimbButton)EditorGUILayout.EnumPopup("Climb Button", settingsAsset.climbButton);
            settingsAsset.requireTouchToClimb = EditorGUILayout.Toggle("Require Touch", settingsAsset.requireTouchToClimb);
            settingsAsset.requireInputToClimb = EditorGUILayout.Toggle("Require Input", settingsAsset.requireInputToClimb);

#if ENABLE_INPUT_SYSTEM
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Optional: Input Actions (auto-fill)", EditorStyles.miniBoldLabel);
            settingsAsset.leftGripAction = (InputActionReference)EditorGUILayout.ObjectField("Left Action", settingsAsset.leftGripAction, typeof(InputActionReference), false);
            settingsAsset.rightGripAction = (InputActionReference)EditorGUILayout.ObjectField("Right Action", settingsAsset.rightGripAction, typeof(InputActionReference), false);
#endif

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Apply")) SaveSettingsAsset();
                if (GUILayout.Button("Run Climbing Checks")) RunClimbingChecks();
            }
        }

        void LoadOrCreateSettingsAsset()
        {
            const string resDir = "Assets/VRFPS Kit/Resources";
            const string assetPath = resDir + "/VRFPSMasterSettings.asset";
            settingsAsset = AssetDatabase.LoadAssetAtPath<VRFPSKit.VRFPSMasterSettings>(assetPath);
            if (settingsAsset == null)
            {
                if (!AssetDatabase.IsValidFolder("Assets/VRFPS Kit")) AssetDatabase.CreateFolder("Assets", "VRFPS Kit");
                if (!AssetDatabase.IsValidFolder(resDir)) AssetDatabase.CreateFolder("Assets/VRFPS Kit", "Resources");
                settingsAsset = ScriptableObject.CreateInstance<VRFPSKit.VRFPSMasterSettings>();
                AssetDatabase.CreateAsset(settingsAsset, assetPath);
                AssetDatabase.SaveAssets();
            }
        }

        void SaveSettingsAsset()
        {
            EditorUtility.SetDirty(settingsAsset);
            AssetDatabase.SaveAssets();
            Debug.Log("VRFPS Master Settings saved to Resources/VRFPSMasterSettings.asset");
        }

        void RunClimbingChecks()
        {
            var issues = 0;
            var hands = FindObjectsOfType<VRFPSKit.XRHandClimber>(true);
            if (hands.Length == 0) { Debug.LogWarning("No XRHandClimber components found in scene."); issues++; }
            foreach (var h in hands)
            {
                var col = h.GetComponent<Collider>();
                if (col == null || !col.isTrigger) { Debug.LogWarning($"Hand '{h.name}' needs a trigger Collider."); issues++; }
                var rb = h.GetComponent<Rigidbody>();
                if (rb == null || !rb.isKinematic) { Debug.LogWarning($"Hand '{h.name}' needs a kinematic Rigidbody."); issues++; }
#if ENABLE_INPUT_SYSTEM
                if (h.gripAction == null &&
                    ((h.isLeftHand && (settingsAsset == null || settingsAsset.leftGripAction == null)) ||
                     (!h.isLeftHand && (settingsAsset == null || settingsAsset.rightGripAction == null))))
                {
                    Debug.LogWarning($"Hand '{h.name}' has no InputActionReference and none set in Master Settings.");
                    issues++;
                }
#endif
            }

            var provider = FindObjectOfType<VRFPSKit.ClimbProviderImproved>(true);
            if (provider == null) { Debug.LogWarning("No ClimbProviderImproved found in scene."); issues++; }
            else
            {
                var hasSystem = provider.system != null || provider.GetComponentInParent<LocomotionSystem>() != null;
                if (!hasSystem) { Debug.LogWarning("ClimbProviderImproved needs a LocomotionSystem in hierarchy."); issues++; }
            }

            var surfaces = FindObjectsOfType<VRFPSKit.SimpleClimbable>(true);
            if (surfaces.Length == 0) { Debug.LogWarning("No SimpleClimbable surfaces in scene. Add them or run the Tagger."); issues++; }

            if (issues == 0) Debug.Log("Climbing Checks: All good! ✨");
            else Debug.LogWarning($"Climbing Checks completed with {issues} issue(s). See console warnings above.");
        }
    }
}
#endif
