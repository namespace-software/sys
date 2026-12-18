using System;
using UnityEngine;

namespace PromVR.RigSettings
{
    /// <summary>
    /// Public API and runtime owner of the current rig settings.
    /// UI and other systems should change settings through this component.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    public sealed class RigSettingsController : MonoBehaviour
    {
        [SerializeField] private RigSettingsAdapter _adapter;

        private IRigSettingsProvider _provider;
        private RigSettings _settings;
        private bool _isInitialized;

        public event Action<LocomotionMode> LocomotionModeChanged;
        public event Action<bool> ModeSwitchByButtonChanged;
        public event Action<bool> VignetteEnabledChanged;
        public event Action<RigSettings> SettingsChanged;
        public event Action<string> SaveFailed;

        public LocomotionMode ActiveLocomotionMode => Settings.ActiveLocomotionMode;
        public bool AllowLocomotionModeSwitchByButton => Settings.AllowLocomotionModeSwitchByButton;
        public bool VignetteEnabled => Settings.VignetteEnabled;

        public RigSettings CurrentSettings => Settings.Clone();

        private RigSettings Settings => _settings ?? (_settings = new RigSettings());

        private void Awake()
        {
            if (_adapter == null)
                _adapter = GetComponent<RigSettingsAdapter>();

            Initialize(new RigSettingsJsonProvider());
        }

        /// <summary>
        /// Initializes the controller with a settings provider.
        /// Can also be used to inject a custom provider in tests.
        /// </summary>
        public void Initialize(IRigSettingsProvider provider)
        {
            if (provider == null)
                throw new ArgumentNullException(nameof(provider));

            _provider = provider;
            _settings = _provider.Load() ?? new RigSettings();
            _settings.Normalize();
            _isInitialized = true;

            ApplyToRig();
        }

        /// <summary>
        /// Reloads settings from the configured provider and applies them.
        /// </summary>
        public void Reload()
        {
            EnsureInitialized();
            _settings = _provider.Load() ?? new RigSettings();
            _settings.Normalize();
            ApplyToRig();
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
            SaveAndNotify();
        }

        public void SetModeSwitchByButtonEnabled(bool enabled)
        {
            EnsureInitialized();

            if (Settings.AllowLocomotionModeSwitchByButton == enabled)
                return;

            Settings.AllowLocomotionModeSwitchByButton = enabled;
            ModeSwitchByButtonChanged?.Invoke(enabled);
            SaveAndNotify();
        }

        public void SetVignetteEnabled(bool enabled)
        {
            EnsureInitialized();

            if (Settings.VignetteEnabled == enabled)
                return;

            Settings.VignetteEnabled = enabled;
            VignetteEnabledChanged?.Invoke(enabled);
            SaveAndNotify();
        }

        /// <summary>
        /// Toggles between supported locomotion modes when button switching is enabled.
        /// UI should use SetLocomotionMode directly and is not restricted by this flag.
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

        /// <summary>
        /// Writes the current settings to the configured provider.
        /// </summary>
        public void Save()
        {
            EnsureInitialized();
            TrySave();
        }

        private void ApplyToRig()
        {
            if (_adapter != null)
                _adapter.Apply(Settings.Clone());
        }

        private void SaveAndNotify()
        {
            TrySave();
            SettingsChanged?.Invoke(Settings.Clone());
        }

        private void NotifyAllSettingsChanged()
        {
            LocomotionModeChanged?.Invoke(Settings.ActiveLocomotionMode);
            ModeSwitchByButtonChanged?.Invoke(Settings.AllowLocomotionModeSwitchByButton);
            VignetteEnabledChanged?.Invoke(Settings.VignetteEnabled);
            SettingsChanged?.Invoke(Settings.Clone());
        }

        private void TrySave()
        {
            try
            {
                _provider.Save(Settings);
            }
            catch (Exception exception)
            {
                var message = $"Could not save rig settings: {exception.Message}";
                Debug.LogError(message, this);
                SaveFailed?.Invoke(message);
            }
        }

        private void EnsureInitialized()
        {
            if (_isInitialized)
                return;

            Initialize(new RigSettingsJsonProvider());
        }
    }
}
