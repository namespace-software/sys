using PromVR.ControllerInput;
using UnityEngine;

namespace PromVR.RigSettings
{
    /// <summary>
    /// Connects a configurable controller button to the locomotion mode toggle.
    /// The input layer remains independent from the rig settings implementation.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RigSettingsInput : MonoBehaviour
    {
        [SerializeField] private RigSettingsController _settingsController;
        [SerializeField] private ControllerInput _controllerInput;
        [SerializeField] private ControllerButtonReference _switchModeButton = new ControllerButtonReference();

        private ControllerButtonInput _buttonInput;

        private void Awake()
        {
            if (_settingsController == null)
                _settingsController = GetComponent<RigSettingsController>();

            if (_controllerInput == null)
                _controllerInput = GetComponent<ControllerInput>();
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (_settingsController == null || _controllerInput == null || _switchModeButton == null)
                return;

            _buttonInput = _switchModeButton.GetInput(_controllerInput);
            if (_buttonInput != null)
                _buttonInput.Pressed += OnSwitchModePressed;
        }

        private void Unsubscribe()
        {
            if (_buttonInput != null)
                _buttonInput.Pressed -= OnSwitchModePressed;

            _buttonInput = null;
        }

        private void OnSwitchModePressed()
        {
            _settingsController.TryToggleLocomotionMode();
        }
    }
}
