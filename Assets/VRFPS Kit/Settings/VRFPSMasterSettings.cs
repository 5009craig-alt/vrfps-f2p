// =============================================================
// FILE: VRFPSMasterSettings.cs
// DESCRIPTION: Runtime-configurable settings for climbing + optional input refs.
// PLACE UNDER: Assets/VRFPS Kit/Settings/  (NOT in any 'Editor' folder)
// =============================================================
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace VRFPSKit
{
    public enum ClimbButton
    {
        Grip = 0,
        Trigger = 1,
        Menu = 2
    }

    [CreateAssetMenu(menuName = "VRFPS/Master Settings", fileName = "VRFPSMasterSettings")]
    public class VRFPSMasterSettings : ScriptableObject
    {
        [Header("Climbing Behaviour")]
        public ClimbButton climbButton = ClimbButton.Grip;

        [Tooltip("Require the hand's trigger collider to touch a SimpleClimbable to count as climbing.")]
        public bool requireTouchToClimb = true;

        [Tooltip("Require the chosen input (e.g., Grip) be held to count as climbing.")]
        public bool requireInputToClimb = true;

        [Header("Optional: Input Action References (auto-applied if hands leave their field empty)")]
#if ENABLE_INPUT_SYSTEM
        public InputActionReference leftGripAction;
        public InputActionReference rightGripAction;
#endif

        // Runtime helper to load from Resources (Assets/.../Resources/VRFPSMasterSettings.asset)
        private static VRFPSMasterSettings _cached;
        public static VRFPSMasterSettings Load()
        {
            if (_cached != null) return _cached;
            _cached = Resources.Load<VRFPSMasterSettings>("VRFPSMasterSettings");
            return _cached;
        }
    }
}
