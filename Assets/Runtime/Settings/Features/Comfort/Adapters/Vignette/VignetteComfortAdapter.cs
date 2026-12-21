using PromVR.Settings;
using UnityEngine;

namespace PromVR.Settings.Features.Comfort.Adapters.Vignette
{
    /// <summary>
    /// Applies the Comfort feature's vignette preference to an optional vignette component.
    /// The reference is intentionally a Behaviour to keep this feature independent
    /// from a specific vignette implementation.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VignetteComfortAdapter : MonoBehaviour
    {
        [SerializeField] private PromVRSettingsController _settingsController;
        [SerializeField] private Behaviour _vignetteController;

        private void Awake()
        {
            if (_settingsController == null)
                _settingsController = GetComponentInParent<PromVRSettingsController>();
        }

        private void OnEnable()
        {
            if (_settingsController == null)
                return;

            _settingsController.ComfortSettingsChanged += Apply;
            Apply(_settingsController.CurrentSettings.Comfort);
        }

        private void OnDisable()
        {
            if (_settingsController != null)
                _settingsController.ComfortSettingsChanged -= Apply;
        }

        private void Apply(ComfortSettings settings)
        {
            if (_vignetteController == null || settings == null)
                return;

            _vignetteController.enabled = settings.VignetteEnabled;
        }
    }
}
