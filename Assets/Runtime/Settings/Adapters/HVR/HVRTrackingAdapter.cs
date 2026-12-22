using System.Collections.Generic;
using PromVR.Settings.Features.Tracking;
using UnityEngine;
using UnityEngine.XR;

namespace PromVR.Settings.Adapters.HVR
{
    /// <summary>
    /// Applies the tracking origin preference through the active Unity XR input subsystems.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HVRTrackingAdapter : MonoBehaviour
    {
        [SerializeField] private PromVRSettingsController _settingsController;

        private readonly List<XRInputSubsystem> _inputSubsystems = new List<XRInputSubsystem>();

        private void Awake()
        {
            if (_settingsController == null)
                _settingsController = GetComponentInParent<PromVRSettingsController>();
        }

        private void OnEnable()
        {
            if (_settingsController == null)
                return;

            _settingsController.TrackingSettingsChanged += Apply;
            Apply(_settingsController.CurrentSettings.Tracking);
        }

        private void OnDisable()
        {
            if (_settingsController != null)
                _settingsController.TrackingSettingsChanged -= Apply;
        }

        private void Apply(TrackingSettings settings)
        {
            if (settings == null)
                return;

            SubsystemManager.GetInstances(_inputSubsystems);

            var trackingOrigin = settings.Origin == TrackingOriginMode.Device
                ? TrackingOriginModeFlags.Device
                : TrackingOriginModeFlags.Floor;

            for (var i = 0; i < _inputSubsystems.Count; i++)
            {
                var subsystem = _inputSubsystems[i];

                if (subsystem == null || !subsystem.running)
                    continue;

                var supportedModes = subsystem.GetSupportedTrackingOriginModes();

                if ((supportedModes & trackingOrigin) == 0)
                    continue;

                subsystem.TrySetTrackingOriginMode(trackingOrigin);
            }
        }
    }
}
