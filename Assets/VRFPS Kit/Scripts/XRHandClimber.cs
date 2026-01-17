// =============================================================
// FILE: XRHandClimber.cs
// DESCRIPTION: Per-hand detector + input gate that exposes a climb target (the hand itself).
// NOTE: This version uses reflection to read VRFPSMasterSettings at runtime,
//       so it compiles even if that class is in another assembly or missing.
// PLACE UNDER: Assets/VRFPS Kit/Scripts/XR/
// REQUIREMENTS: Each hand needs a small Trigger collider + Kinematic Rigidbody.
// =============================================================
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
// Alias Unity Transform to avoid collision with log4net.Util.Transform
using UnityTransform = UnityEngine.Transform;

namespace VRFPSKit
{
    [RequireComponent(typeof(Collider))]
    [AddComponentMenu("VRFPS/Climbing/XR Hand Climber")]
    public class XRHandClimber : MonoBehaviour
    {
        [Header("Hand Setup")]
        [Tooltip("Mark true on the left controller/hand, false on the right.")]
        public bool isLeftHand = true;

        [Header("Input (optional – can be auto-filled from Settings asset)")]
#if ENABLE_INPUT_SYSTEM
        public InputActionReference gripAction;
#endif

        [Header("State (readonly)")]
        public bool isGripping;
        public bool isTouchingClimbable;

        Collider _col;

        // ---- Settings proxy (reflection, no compile-time dependency) ----
        static class SettingsProxy
        {
            static bool _initialized;
            static double _lastRefresh;
            static bool _requireTouchToClimb = true;
            static bool _requireInputToClimb = true;
#if ENABLE_INPUT_SYSTEM
            static InputActionReference _leftGrip;
            static InputActionReference _rightGrip;
#endif

            public static bool RequireTouchToClimb { get { RefreshIfNeeded(); return _requireTouchToClimb; } }
            public static bool RequireInputToClimb { get { RefreshIfNeeded(); return _requireInputToClimb; } }

#if ENABLE_INPUT_SYSTEM
            public static InputActionReference DefaultGrip(bool left)
            {
                RefreshIfNeeded();
                return left ? _leftGrip : _rightGrip;
            }
#endif

            static void RefreshIfNeeded()
            {
                if (_initialized && (Time.unscaledTimeAsDouble - _lastRefresh) < 1.0) return; // refresh at most ~1s
                _lastRefresh = Time.unscaledTimeAsDouble;

                // Try to load a Resources asset named "VRFPSMasterSettings"
                ScriptableObject asset = Resources.Load("VRFPSMasterSettings") as ScriptableObject;
                if (asset == null) { _initialized = true; return; }

                var t = asset.GetType();
                // bool requireTouchToClimb
                var fTouch = t.GetField("requireTouchToClimb");
                if (fTouch != null && fTouch.FieldType == typeof(bool))
                    _requireTouchToClimb = (bool)fTouch.GetValue(asset);

                // bool requireInputToClimb
                var fInput = t.GetField("requireInputToClimb");
                if (fInput != null && fInput.FieldType == typeof(bool))
                    _requireInputToClimb = (bool)fInput.GetValue(asset);

#if ENABLE_INPUT_SYSTEM
                // InputActionReference leftGripAction / rightGripAction
                var fLeft = t.GetField("leftGripAction");
                var fRight = t.GetField("rightGripAction");
                if (fLeft != null) _leftGrip = fLeft.GetValue(asset) as InputActionReference;
                if (fRight != null) _rightGrip = fRight.GetValue(asset) as InputActionReference;
#endif

                _initialized = true;
            }
        }
        // -----------------------------------------------------------------

        void Reset()
        {
            _col = GetComponent<Collider>();
            if (_col) _col.isTrigger = true; // hands should be triggers
            var rb = GetComponent<Rigidbody>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false; // needed so trigger events always fire
        }

        void Awake()
        {
#if ENABLE_INPUT_SYSTEM
            // Auto-fill from settings if left empty
            if (gripAction == null)
                gripAction = SettingsProxy.DefaultGrip(isLeftHand);
#endif
        }

        void OnEnable()
        {
#if ENABLE_INPUT_SYSTEM
            if (gripAction != null && gripAction.action != null)
            {
                gripAction.action.performed += OnGrip;
                gripAction.action.canceled += OnRelease;
                gripAction.action.Enable();
            }
#endif
        }

        void OnDisable()
        {
#if ENABLE_INPUT_SYSTEM
            if (gripAction != null && gripAction.action != null)
            {
                gripAction.action.performed -= OnGrip;
                gripAction.action.canceled -= OnRelease;
                gripAction.action.Disable();
            }
#endif
        }

#if ENABLE_INPUT_SYSTEM
        void OnGrip(InputAction.CallbackContext _) => isGripping = true;
        void OnRelease(InputAction.CallbackContext _) => isGripping = false;
#endif

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<SimpleClimbable>() != null)
                isTouchingClimbable = true;
        }

        void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<SimpleClimbable>() != null)
                isTouchingClimbable = false;
        }

        /// <summary>
        /// Returns true while this hand should be considered a valid climb anchor.
        /// Outputs THIS hand's transform so the provider can move opposite our motion.
        /// </summary>
        public bool TryGetClimbTarget(out UnityTransform target)
        {
            bool requireTouch = SettingsProxy.RequireTouchToClimb;
            bool requireInput = SettingsProxy.RequireInputToClimb;

            bool touchOk = !requireTouch || isTouchingClimbable;
            bool inputOk = !requireInput || isGripping;

            bool valid = touchOk && inputOk;
            target = valid ? transform : null;
            return valid;
        }

        // Fallback for direct control from other scripts
        public void SetGripping(bool value) => isGripping = value;
    }
}
