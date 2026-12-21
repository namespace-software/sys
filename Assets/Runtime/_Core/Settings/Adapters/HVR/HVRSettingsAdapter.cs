using HurricaneVR.Framework.Core.Player;
using PromVR.Settings.Features.Locomotion;
using UnityEngine;

namespace PromVR.Settings.Adapters.HVR
{
    /// <summary>
    /// Applies locomotion preferences to a Hurricane VR player rig.
    /// Other settings groups are intentionally ignored by this adapter.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HVRSettingsAdapter : PromVRSettingsAdapter
    {
        [SerializeField] private HVRPlayerController _playerController;
        [SerializeField] private HVRTeleporter _teleporter;

        private void Awake()
        {
            ResolveReferences();
        }

        public override void Apply(PromVRSettings settings)
        {
            if (settings == null || settings.Locomotion == null)
                return;

            ResolveReferences();

            if (_playerController == null)
            {
                Debug.LogWarning("HVRSettingsAdapter requires an HVRPlayerController.", this);
                return;
            }

            var isTeleportMode = settings.Locomotion.ActiveMode == LocomotionMode.Teleport;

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
