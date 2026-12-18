using System;

namespace PromVR.ControllerInput
{
    /// <summary>
    /// State and C# events for one controller button.
    /// </summary>
    public sealed class ControllerButtonInput
    {
        public event Action Pressed;
        public event Action Released;

        public bool IsPressed { get; private set; }
        public float Value { get; private set; }

        internal void UpdateState(bool isPressed, float value)
        {
            bool pressedThisFrame = isPressed && !IsPressed;
            bool releasedThisFrame = !isPressed && IsPressed;

            IsPressed = isPressed;
            Value = value;

            if (pressedThisFrame)
                Pressed?.Invoke();
            else if (releasedThisFrame)
                Released?.Invoke();
        }
    }
}
