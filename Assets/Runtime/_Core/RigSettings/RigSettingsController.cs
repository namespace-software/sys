using System;
using UnityEngine;

namespace PromVR.RigSettings
{
    /// <summary>
    /// Public API and runtime owner of the current rig settings.
    /// The assigned RigSettingsAsset provides defaults; runtime changes are not persisted.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    public sealed class RigSettingsController : MonoBehaviour
    {
        [SerializeField] private RigSettingsAsset _settingsAsset;
        [SerializeField] private RigSettingsAdapter _adapter;

        private RigSettings _settings;
        private bool _isInitialized;

        public event Action<LocomotionMode> LocomotionModeChanged;
        public event Action<bool> ModeSwitchByButtonChanged;
        public event Action<bool> VignetteEnabledChanged;
        public event Action<RigSettings> SettingsChanged;

        public LocomotionMode ActiveLocomotionMode => Settings.ActiveLocomotionMode;
        public bool AllowLocomotionModeSwitchByButton => Settings.AllowLocomotionModeSwitchByButton;
        public bool VignetteEnabled => Settings.VignetteEnabled;

        public RigSettings CurrentSettings => Settings.Clone();

        private RigSettings Settings => _settings ?? (_settings = new RigSettings());

        private void Awake()
        {
            if (_adapter == null)
                _adapter = GetComponent<RigSettingsAdapter>();

            InitializeFromAsset();
        }

        /// <summary>
        /// Restores the runtime state from the assigned settings asset.
        /// Does not modify the asset.
        /// </summary>
        public void ResetToDefaults()
        {
            InitializeFromAsset();
            NotifyAllSettingsChanged();
        }

        public void SetLocomotionMode(LocomotionMode mode)
        {
            EnsureInitialized();

            if (!Enum.IsDefined(typeof(LocomotionMode), mode) || Settings.ActiveLocomotionMode == mode)
                return;

            Settings.ActiveLocomotionMode = mode;
            ApplyToRig();
            LocomotionModeChanged?.Invoke(mode);
            NotifySettingsChanged();
        }

        public void SetModeSwitchByButtonEnabled(bool enabled)
        {
            EnsureInitialized();

            if (Settings.AllowLocomotionModeSwitchByButton == enabled)
                return;

            Settings.AllowLocomotionModeSwitchByButton = enabled;
            ModeSwitchByButtonChanged?.Invoke(enabled);
            NotifySettingsChanged();
        }

        public void SetVignetteEnabled(bool enabled)
        {
            EnsureInitialized();

            if (Settings.VignetteEnabled == enabled)
                return;

            Settings.VignetteEnabled = enabled;
            VignetteEnabledChanged?.Invoke(enabled);
            NotifySettingsChanged();
        }

        /// <summary>
        /// Toggles between supported locomotion modes when button switching is enabled.
        /// UI can set a mode directly regardless of this flag.
        /// </summary>
        public bool TryToggleLocomotionMode()
        {
            EnsureInitialized();

            if (!Settings.AllowLocomotionModeSwitchByButton)
                return false;

            var nextMode = Settings.ActiveLocomotionMode == LocomotionMode.Teleport
                ? LocomotionMode.Continuous
                : LocomotionMode.Teleport;

            SetLocomotionMode(nextMode);
            return true;
        }

        private void InitializeFromAsset()
        {
            _settings = _settingsAsset != null
                ? _settingsAsset.CreateDefaultSettings()
                : new RigSettings();

            _settings.Normalize();
            _isInitialized = true;

            if (_settingsAsset == null)
                Debug.LogWarning("RigSettingsAsset is not assigned. Built-in defaults will be used.", this);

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
            LocomotionModeChanged?.Invoke(Settings.ActiveLocomotionMode);
            ModeSwitchByButtonChanged?.Invoke(Settings.AllowLocomotionModeSwitchByButton);
            VignetteEnabledChanged?.Invoke(Settings.VignetteEnabled);
            NotifySettingsChanged();
        }

        private void EnsureInitialized()
        {
            if (!_isInitialized)
                InitializeFromAsset();
        }
    }
}
