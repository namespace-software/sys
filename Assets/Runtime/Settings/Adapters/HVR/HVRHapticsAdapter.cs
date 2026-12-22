using HurricaneVR.Framework.Shared;
using PromVR.Settings.Features.Haptics;
using UnityEngine;

namespace PromVR.Settings.Adapters.HVR
{
    /// <summary>
    /// Applies haptics preferences to HVR controllers.
    /// Haptic effects should be sent through this adapter to respect the user's settings.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HVRHapticsAdapter : MonoBehaviour
    {
        [SerializeField] private PromVRSettingsController _settingsController;
        [SerializeField] private HVRController _leftController;
        [SerializeField] private HVRController _rightController;

        private bool _hapticsEnabled = true;
        private float _intensity = 1f;

        private void Awake()
        {
            if (_settingsController == null)
                _settingsController = GetComponentInParent<PromVRSettingsController>();
        }

        private void OnEnable()
        {
            if (_settingsController == null)
                return;

            _settingsController.HapticsSettingsChanged += Apply;
            Apply(_settingsController.CurrentSettings.Haptics);
        }

        private void OnDisable()
        {
            if (_settingsController != null)
                _settingsController.HapticsSettingsChanged -= Apply;
        }

        public void Vibrate(HVRHandSide hand, float amplitude, float duration = 1f, float frequency = 1f)
        {
            if (!_hapticsEnabled)
                return;

            var controller = hand == HVRHandSide.Left ? _leftController : _rightController;

            if (controller == null)
                return;

            amplitude = Mathf.Clamp01(amplitude) * _intensity;

            if (amplitude <= 0f)
                return;

            controller.Vibrate(amplitude, duration, frequency);
        }

        private void Apply(HapticsSettings settings)
        {
            if (settings == null)
                return;

            _hapticsEnabled = settings.Enabled;
            _intensity = Mathf.Clamp01(settings.Intensity);
        }
    }
}
