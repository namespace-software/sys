using System;
using PromVR.Settings.Comfort;
using PromVR.Settings.Haptics;
using PromVR.Settings.Locomotion;
using PromVR.Settings.Tracking;
using UnityEngine;

namespace PromVR.Settings
{
    /// <summary>
    /// Public runtime API and owner of the current PromVR settings.
    /// The assigned asset provides defaults; runtime changes are not persisted.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    public sealed class PromVRSettingsController : MonoBehaviour
    {
        [SerializeField] private PromVRSettingsAsset _settingsAsset;
        [SerializeField] private PromVRSettingsAdapter _adapter;

        private PromVRSettings _settings;
        private bool _isInitialized;

        public event Action<LocomotionSettings> LocomotionSettingsChanged;
        public event Action<ComfortSettings> ComfortSettingsChanged;
        public event Action<HapticsSettings> HapticsSettingsChanged;
        public event Action<TrackingSettings> TrackingSettingsChanged;
        public event Action<PromVRSettings> SettingsChanged;

        public LocomotionMode ActiveLocomotionMode => Settings.Locomotion.ActiveMode;
        public bool AllowLocomotionModeSwitchByButton => Settings.Locomotion.AllowModeSwitchByButton;
        public bool VignetteEnabled => Settings.Comfort.VignetteEnabled;
        public bool HapticsEnabled => Settings.Haptics.Enabled;
        public float HapticsIntensity => Settings.Haptics.Intensity;
        public TrackingOriginMode TrackingOrigin => Settings.Tracking.Origin;

        public PromVRSettings CurrentSettings => Settings.Clone();

        private PromVRSettings Settings => _settings ?? (_settings = new PromVRSettings());

        private void Awake()
        {
            if (_adapter == null)
                _adapter = GetComponent<PromVRSettingsAdapter>();

            InitializeFromAsset();
        }

        public void ResetToDefaults()
        {
            InitializeFromAsset();
            NotifyAllSettingsChanged();
        }

        public void SetLocomotionMode(LocomotionMode mode)
        {
            EnsureInitialized();

            if (!Enum.IsDefined(typeof(LocomotionMode), mode) || Settings.Locomotion.ActiveMode == mode)
                return;

            Settings.Locomotion.ActiveMode = mode;
            ApplyToRig();
            LocomotionSettingsChanged?.Invoke(Settings.Locomotion.Clone());
            NotifySettingsChanged();
        }

        public void SetModeSwitchByButtonEnabled(bool enabled)
        {
            EnsureInitialized();

            if (Settings.Locomotion.AllowModeSwitchByButton == enabled)
                return;

            Settings.Locomotion.AllowModeSwitchByButton = enabled;
            LocomotionSettingsChanged?.Invoke(Settings.Locomotion.Clone());
            NotifySettingsChanged();
        }

        public void SetVignetteEnabled(bool enabled)
        {
            EnsureInitialized();

            if (Settings.Comfort.VignetteEnabled == enabled)
                return;

            Settings.Comfort.VignetteEnabled = enabled;
            ComfortSettingsChanged?.Invoke(Settings.Comfort.Clone());
            NotifySettingsChanged();
        }

        public void SetHapticsEnabled(bool enabled)
        {
            EnsureInitialized();

            if (Settings.Haptics.Enabled == enabled)
                return;

            Settings.Haptics.Enabled = enabled;
            HapticsSettingsChanged?.Invoke(Settings.Haptics.Clone());
            NotifySettingsChanged();
        }

        public void SetHapticsIntensity(float intensity)
        {
            EnsureInitialized();

            intensity = Mathf.Clamp01(intensity);
            if (Mathf.Approximately(Settings.Haptics.Intensity, intensity))
                return;

            Settings.Haptics.Intensity = intensity;
            HapticsSettingsChanged?.Invoke(Settings.Haptics.Clone());
            NotifySettingsChanged();
        }

        public void SetTrackingOrigin(TrackingOriginMode origin)
        {
            EnsureInitialized();

            if (!Enum.IsDefined(typeof(TrackingOriginMode), origin) || Settings.Tracking.Origin == origin)
                return;

            Settings.Tracking.Origin = origin;
            TrackingSettingsChanged?.Invoke(Settings.Tracking.Clone());
            NotifySettingsChanged();
        }

        public bool TryToggleLocomotionMode()
        {
            EnsureInitialized();

            if (!Settings.Locomotion.AllowModeSwitchByButton)
                return false;

            var nextMode = Settings.Locomotion.ActiveMode == LocomotionMode.Teleport
                ? LocomotionMode.Continuous
                : LocomotionMode.Teleport;

            SetLocomotionMode(nextMode);
            return true;
        }

        private void InitializeFromAsset()
        {
            _settings = _settingsAsset != null
                ? _settingsAsset.CreateDefaultSettings()
                : new PromVRSettings();

            _settings.Normalize();
            _isInitialized = true;

            if (_settingsAsset == null)
                Debug.LogWarning("PromVRSettingsAsset is not assigned. Built-in defaults will be used.", this);

            ApplyToRig();
        }

        private void ApplyToRig()
        {
            if (_adapter != null)
                _adapter.Apply(Settings.Clone());
        }

        private void NotifySettingsChanged()
        {
            SettingsChanged?.Invoke(Settings.Clone());
        }

        private void NotifyAllSettingsChanged()
        {
            LocomotionSettingsChanged?.Invoke(Settings.Locomotion.Clone());
            ComfortSettingsChanged?.Invoke(Settings.Comfort.Clone());
            HapticsSettingsChanged?.Invoke(Settings.Haptics.Clone());
            TrackingSettingsChanged?.Invoke(Settings.Tracking.Clone());
            NotifySettingsChanged();
        }

        private void EnsureInitialized()
        {
            if (!_isInitialized)
                InitializeFromAsset();
        }
    }
}
