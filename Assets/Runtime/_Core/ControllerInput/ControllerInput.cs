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

        public ControllerHandInput GetHand(ControllerHand hand)
        {
            switch (hand)
            {
                case ControllerHand.Left: return Left;
                case ControllerHand.Right: return Right;
                default: return null;
            }
        }

        public ControllerButtonInput GetButton(bool isRightHand, ControllerButton button)
        {
            return GetHand(isRightHand).GetButton(button);
        }

        public ControllerButtonInput GetButton(ControllerHand hand, ControllerButton button)
        {
            return GetHand(hand)?.GetButton(button);
        }

        public ControllerButtonInput GetButton(ControllerButtonReference reference)
        {
            if (reference == null)
                return null;

            return GetButton(reference.hand, reference.button);
        }

        public ControllerAxisInput GetAxis(ControllerHand hand, ControllerAxis axis)
        {
            return GetHand(hand)?.GetAxis(axis);
        }

        internal void UpdateButton(bool isRightHand, ControllerButton button, bool isPressed, float value)
        {
            var buttonInput = GetButton(isRightHand, button);
            if (buttonInput != null)
                buttonInput.UpdateState(isPressed, value);
        }

        internal void UpdateAxis(bool isRightHand, ControllerAxis axis, Vector2 value)
        {
            var axisInput = GetHand(isRightHand)?.GetAxis(axis);
            if (axisInput != null)
                axisInput.UpdateValue(value);
        }

        internal void ResetHand(bool isRightHand)
        {
            GetHand(isRightHand).Reset();
        }
    }
}
