using UnityEngine;

namespace PromVR.ControllerInput
{
    /// <summary>
    /// Platform-independent public API for controller input.
    /// Add this component beside a platform-specific adapter.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ControllerInput : MonoBehaviour
    {
        public ControllerHandInput Left { get; } = new ControllerHandInput();
        public ControllerHandInput Right { get; } = new ControllerHandInput();

        public ControllerHandInput GetHand(bool isRightHand)
        {
            return isRightHand ? Right : Left;
        }

        public ControllerButtonInput GetButton(bool isRightHand, ControllerButton button)
        {
            return GetHand(isRightHand).GetButton(button);
        }

        internal void UpdateButton(bool isRightHand, ControllerButton button, bool isPressed, float value)
        {
            var buttonInput = GetButton(isRightHand, button);
            if (buttonInput != null)
                buttonInput.UpdateState(isPressed, value);
        }

        internal void ResetHand(bool isRightHand)
        {
            GetHand(isRightHand).Reset();
        }
    }
}
