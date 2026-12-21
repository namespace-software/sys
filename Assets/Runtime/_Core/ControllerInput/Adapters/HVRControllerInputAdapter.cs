using HurricaneVR.Framework.ControllerInput;
using HurricaneVR.Framework.Shared;
using PromVR.ControllerInput;
using UnityEngine;

namespace PromVR.ControllerInput.Adapters
{
    /// <summary>
    /// Reads processed Hurricane VR button states and forwards them to the
    /// platform-independent ControllerInput component.
    /// </summary>
    [DefaultExecutionOrder(10000)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ControllerInput))]
    public sealed class HVRControllerInputAdapter : MonoBehaviour
    {
        [SerializeField] private ControllerInput _controllerInput;

        private void Awake()
        {
            if (_controllerInput == null)
                _controllerInput = GetComponent<ControllerInput>();
        }

        private void LateUpdate()
        {
            if (_controllerInput == null)
                return;

            var manager = HVRInputManager.Instance;
            if (manager == null)
            {
                _controllerInput.ResetHand(false);
                _controllerInput.ResetHand(true);
                return;
            }

            UpdateHand(manager.GetController(HVRHandSide.Left), false);
            UpdateHand(manager.GetController(HVRHandSide.Right), true);
        }

        private void OnDisable()
        {
            if (_controllerInput == null)
                return;

            _controllerInput.ResetHand(false);
            _controllerInput.ResetHand(true);
        }

        private void UpdateHand(HVRController controller, bool isRightHand)
        {
            if (controller == null || !controller.isActiveAndEnabled)
            {
                _controllerInput.ResetHand(isRightHand);
                return;
            }

            UpdateButton(isRightHand, ControllerButton.Grip, controller.GripButtonState);
            UpdateButton(isRightHand, ControllerButton.Trigger, controller.TriggerButtonState);
            UpdateButton(isRightHand, ControllerButton.PrimaryButton, controller.PrimaryButtonState);
            UpdateButton(isRightHand, ControllerButton.PrimaryTouch, controller.PrimaryTouchButtonState);
            UpdateButton(isRightHand, ControllerButton.SecondaryButton, controller.SecondaryButtonState);
            UpdateButton(isRightHand, ControllerButton.SecondaryTouch, controller.SecondaryTouchButtonState);
            UpdateButton(isRightHand, ControllerButton.Menu, controller.MenuButtonState);
            UpdateButton(isRightHand, ControllerButton.JoystickButton, controller.JoystickButtonState);
            UpdateButton(isRightHand, ControllerButton.TrackpadButton, controller.TrackpadButtonState);
            UpdateButton(isRightHand, ControllerButton.JoystickTouch, controller.JoystickTouchState);
            UpdateButton(isRightHand, ControllerButton.TrackpadTouch, controller.TrackPadTouchState);
            UpdateButton(isRightHand, ControllerButton.TriggerTouch, controller.TriggerTouchState);
            UpdateButton(isRightHand, ControllerButton.ThumbTouch, controller.ThumbTouchState);
            UpdateButton(isRightHand, ControllerButton.TriggerNearTouch, controller.TriggerNearTouchState);
            UpdateButton(isRightHand, ControllerButton.ThumbNearTouch, controller.ThumbNearTouchState);
            UpdateButton(isRightHand, ControllerButton.TrackpadLeft, controller.TrackPadLeft);
            UpdateButton(isRightHand, ControllerButton.TrackpadRight, controller.TrackPadRight);
            UpdateButton(isRightHand, ControllerButton.TrackpadUp, controller.TrackPadUp);
            UpdateButton(isRightHand, ControllerButton.TrackpadDown, controller.TrackPadDown);

            _controllerInput.UpdateAxis(isRightHand, ControllerAxis.Primary, controller.JoystickAxis);
            _controllerInput.UpdateAxis(isRightHand, ControllerAxis.Secondary, controller.TrackpadAxis);
        }

        private void UpdateButton(bool isRightHand, ControllerButton button, HVRButtonState state)
        {
            _controllerInput.UpdateButton(isRightHand, button, state.Active, state.Value);
        }
    }
}
