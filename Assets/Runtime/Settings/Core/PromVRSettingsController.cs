using System;
using System.Collections.Generic;
using PromVR.Settings.Features.Comfort;
using PromVR.Settings.Features.Haptics;
using PromVR.Settings.Features.Locomotion;
using PromVR.Settings.Features.Tracking;
using UnityEngine;

namespace PromVR.Settings
{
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
            if (!Enum.IsDefined(typeof(LocomotionMode), mode))
                return;

            UpdateSetting(
                () => Settings.Locomotion.ActiveMode,
                value => Settings.Locomotion.ActiveMode = value,
                mode,
                () => LocomotionSettingsChanged?.Invoke(Settings.Locomotion.Clone()),
                applyToRig: true);
        }

        public void SetModeSwitchByButtonEnabled(bool enabled)
        {
            UpdateSetting(
                () => Settings.Locomotion.AllowModeSwitchByButton,
                value => Settings.Locomotion.AllowModeSwitchByButton = value,
                enabled,
                () => LocomotionSettingsChanged?.Invoke(Settings.Locomotion.Clone()));
        }

        public void SetVignetteEnabled(bool enabled)
        {
            UpdateSetting(
                () => Settings.Comfort.VignetteEnabled,
                value => Settings.Comfort.VignetteEnabled = value,
                enabled,
                () => ComfortSettingsChanged?.Invoke(Settings.Comfort.Clone()));
        }

        public void SetHapticsEnabled(bool enabled)
        {
            UpdateSetting(
                () => Settings.Haptics.Enabled,
                value => Settings.Haptics.Enabled = value,
                enabled,
                () => HapticsSettingsChanged?.Invoke(Settings.Haptics.Clone()));
        }

        public void SetHapticsIntensity(float intensity)
        {
            intensity = Mathf.Clamp01(intensity);

            UpdateSetting(
                () => Settings.Haptics.Intensity,
                value => Settings.Haptics.Intensity = value,
                intensity,
                () => HapticsSettingsChanged?.Invoke(Settings.Haptics.Clone()),
                (current, next) => Mathf.Approximately(current, next));
        }

        public void SetTrackingOrigin(TrackingOriginMode origin)
        {
            if (!Enum.IsDefined(typeof(TrackingOriginMode), origin))
                return;

            UpdateSetting(
                () => Settings.Tracking.Origin,
                value => Settings.Tracking.Origin = value,
                origin,
                () => TrackingSettingsChanged?.Invoke(Settings.Tracking.Clone()));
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

        private bool UpdateSetting<T>(
            Func<T> getter,
            Action<T> setter,
            T value,
            Action notifyFeature,
            Func<T, T, bool> areEqual = null,
            bool applyToRig = false)
        {
            EnsureInitialized();

            var current = getter();
            var isEqual = areEqual != null
                ? areEqual(current, value)
                : EqualityComparer<T>.Default.Equals(current, value);

            if (isEqual)
                return false;

            setter(value);

            if (applyToRig)
                ApplyToRig();

            notifyFeature?.Invoke();
            NotifySettingsChanged();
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
