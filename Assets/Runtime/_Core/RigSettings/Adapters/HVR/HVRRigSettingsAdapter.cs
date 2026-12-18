using HurricaneVR.Framework.Core.Player;
using UnityEngine;

namespace PromVR.RigSettings.Adapters.HVR
{
    /// <summary>
    /// Applies generic rig settings to a Hurricane VR player rig.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HVRRigSettingsAdapter : RigSettingsAdapter
    {
        [SerializeField] private HVRPlayerController _playerController;
        [SerializeField] private HVRTeleporter _teleporter;

        private void Awake()
        {
            ResolveReferences();
        }

        public override void Apply(RigSettings settings)
        {
            if (settings == null)
                return;

            ResolveReferences();

            if (_playerController == null)
            {
                Debug.LogWarning("HVRRigSettingsAdapter requires an HVRPlayerController.", this);
                return;
            }

            var isTeleportMode = settings.ActiveLocomotionMode == LocomotionMode.Teleport;

            if (isTeleportMode && _teleporter == null)
            {
                Debug.LogWarning("Teleport locomotion was selected, but no HVRTeleporter was found on the rig.", this);
                _playerController.MovementEnabled = true;
                return;
            }

            _playerController.MovementEnabled = !isTeleportMode;

            if (_teleporter != null)
                _teleporter.enabled = isTeleportMode;
        }

        private void ResolveReferences()
        {
            if (_playerController == null)
                _playerController = GetComponentInParent<HVRPlayerController>();

            if (_teleporter == null && _playerController != null)
                _teleporter = _playerController.GetComponent<HVRTeleporter>();

            if (_teleporter == null)
                _teleporter = GetComponentInParent<HVRTeleporter>();
        }
    }
}
