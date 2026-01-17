// =============================================================
// FILE: ClimbProviderImproved.cs
// DESCRIPTION: Manual climb provider that moves the XR Origin opposite the active hand's motion.
// PLACE UNDER: Assets/VRFPS Kit/Scripts/XR/
// REQUIREMENTS: XR Interaction Toolkit (ClimbProvider, LocomotionSystem, XROrigin).
// =============================================================
using log4net.Util;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Climbing;
// Alias Unity Transform to avoid collision with log4net.Util.Transform
using UnityTransform = UnityEngine.Transform;

namespace VRFPSKit
{
    [AddComponentMenu("VRFPS/Climbing/Climb Provider Improved")]
    public class ClimbProviderImproved : ClimbProvider
    {
        [Header("References (optional – will auto-find)")]
        public XRHandClimber leftHand;
        public XRHandClimber rightHand;

        [Header("Movement")]
        [Tooltip("If true, movement is applied via CharacterController.Move when available.")]
        public bool preferCharacterController = true;

        UnityTransform _activeAnchor;   // the hand transform when climbing
        Vector3 _lastAnchorPosWS;
        bool _manualClimbing;

        XROrigin _xrOrigin;
        CharacterController _cc;
        ContinuousMoveProviderBase _moveProvider;

        void Awake()
        {
            _xrOrigin = system != null ? system.xrOrigin : GetComponentInParent<XROrigin>();
            if (_xrOrigin != null)
                _cc = _xrOrigin.GetComponentInChildren<CharacterController>();

            _moveProvider = GetComponentInParent<ContinuousMoveProviderBase>();
        }

        void Start()
        {
            // Auto-find hands if missing
            if (leftHand == null || rightHand == null)
            {
                var hands = FindObjectsOfType<XRHandClimber>(true);
                foreach (var h in hands)
                {
                    if (h.isLeftHand && leftHand == null) leftHand = h;
                    if (!h.isLeftHand && rightHand == null) rightHand = h;
                }
            }
        }

        void Update()
        {
            // Acquire anchor (hand) each frame
            UnityTransform newAnchor = null;
            if (leftHand != null && leftHand.TryGetClimbTarget(out UnityTransform leftT)) newAnchor = leftT;
            if (rightHand != null && rightHand.TryGetClimbTarget(out UnityTransform rightT)) newAnchor = rightT; // right overrides if both are valid

            if (newAnchor != null)
            {
                if (_activeAnchor != newAnchor)
                {
                    _activeAnchor = newAnchor;
                    _lastAnchorPosWS = _activeAnchor.position;
                    _manualClimbing = true;
                    SetGravityEnabled(false);
                }
            }
            else if (_manualClimbing)
            {
                // Released
                _activeAnchor = null;
                _manualClimbing = false;
                SetGravityEnabled(true);
            }

            if (_manualClimbing && _activeAnchor != null)
            {
                var currentPos = _activeAnchor.position;
                var delta = currentPos - _lastAnchorPosWS; // hand movement since last frame
                if (delta.sqrMagnitude > 0f)
                {
                    ApplyRigDisplacement(-delta); // move opposite to hand motion
                }
                _lastAnchorPosWS = currentPos;
            }
        }

        void ApplyRigDisplacement(Vector3 worldDelta)
        {
            if (_xrOrigin == null)
            {
                _xrOrigin = system != null ? system.xrOrigin : GetComponentInParent<XROrigin>();
                if (_xrOrigin == null) { transform.position += worldDelta; return; }
            }

            // XROrigin.Origin is a GameObject; grab its Transform explicitly
            UnityTransform originTransform = _xrOrigin.Origin != null ? _xrOrigin.Origin.transform : _xrOrigin.transform;

            if (CanBeginLocomotion()) BeginLocomotion();

            if (preferCharacterController && _cc != null && _cc.enabled)
            {
                _cc.Move(worldDelta);
            }
            else
            {
                originTransform.position += worldDelta;
            }

            EndLocomotion();
        }

        void SetGravityEnabled(bool enabled)
        {
            if (_moveProvider != null && _moveProvider.useGravity != enabled)
            {
                _moveProvider.useGravity = enabled;
            }
        }
    }
}
