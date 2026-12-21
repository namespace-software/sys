namespace PromVR.ControllerInput
{
    /// <summary>
    /// Platform-independent collection of inputs for one controller hand.
    /// </summary>
    public sealed class ControllerHandInput
    {
        public ControllerButtonInput Grip { get; } = new ControllerButtonInput();
        public ControllerButtonInput Trigger { get; } = new ControllerButtonInput();
        public ControllerButtonInput PrimaryButton { get; } = new ControllerButtonInput();
        public ControllerButtonInput PrimaryTouch { get; } = new ControllerButtonInput();
        public ControllerButtonInput SecondaryButton { get; } = new ControllerButtonInput();
        public ControllerButtonInput SecondaryTouch { get; } = new ControllerButtonInput();
        public ControllerButtonInput Menu { get; } = new ControllerButtonInput();
        public ControllerButtonInput JoystickButton { get; } = new ControllerButtonInput();
        public ControllerButtonInput TrackpadButton { get; } = new ControllerButtonInput();
        public ControllerButtonInput JoystickTouch { get; } = new ControllerButtonInput();
        public ControllerButtonInput TrackpadTouch { get; } = new ControllerButtonInput();
        public ControllerButtonInput TriggerTouch { get; } = new ControllerButtonInput();
        public ControllerButtonInput ThumbTouch { get; } = new ControllerButtonInput();
        public ControllerButtonInput TriggerNearTouch { get; } = new ControllerButtonInput();
        public ControllerButtonInput ThumbNearTouch { get; } = new ControllerButtonInput();
        public ControllerButtonInput TrackpadLeft { get; } = new ControllerButtonInput();
        public ControllerButtonInput TrackpadRight { get; } = new ControllerButtonInput();
        public ControllerButtonInput TrackpadUp { get; } = new ControllerButtonInput();
        public ControllerButtonInput TrackpadDown { get; } = new ControllerButtonInput();

        public ControllerAxisInput PrimaryAxis { get; } = new ControllerAxisInput();
        public ControllerAxisInput SecondaryAxis { get; } = new ControllerAxisInput();

        public ControllerButtonInput GetButton(ControllerButton button)
        {
            switch (button)
            {
                case ControllerButton.Grip: return Grip;
                case ControllerButton.Trigger: return Trigger;
                case ControllerButton.PrimaryButton: return PrimaryButton;
                case ControllerButton.PrimaryTouch: return PrimaryTouch;
                case ControllerButton.SecondaryButton: return SecondaryButton;
                case ControllerButton.SecondaryTouch: return SecondaryTouch;
                case ControllerButton.Menu: return Menu;
                case ControllerButton.JoystickButton: return JoystickButton;
                case ControllerButton.TrackpadButton: return TrackpadButton;
                case ControllerButton.JoystickTouch: return JoystickTouch;
                case ControllerButton.TrackpadTouch: return TrackpadTouch;
                case ControllerButton.TriggerTouch: return TriggerTouch;
                case ControllerButton.ThumbTouch: return ThumbTouch;
                case ControllerButton.TriggerNearTouch: return TriggerNearTouch;
                case ControllerButton.ThumbNearTouch: return ThumbNearTouch;
                case ControllerButton.TrackpadLeft: return TrackpadLeft;
                case ControllerButton.TrackpadRight: return TrackpadRight;
                case ControllerButton.TrackpadUp: return TrackpadUp;
                case ControllerButton.TrackpadDown: return TrackpadDown;
                default: return null;
            }
        }

        public ControllerAxisInput GetAxis(ControllerAxis axis)
        {
            switch (axis)
            {
                case ControllerAxis.Primary: return PrimaryAxis;
                case ControllerAxis.Secondary: return SecondaryAxis;
                default: return null;
            }
        }

        internal void Reset()
        {
            Grip.UpdateState(false, 0f);
            Trigger.UpdateState(false, 0f);
            PrimaryButton.UpdateState(false, 0f);
            PrimaryTouch.UpdateState(false, 0f);
            SecondaryButton.UpdateState(false, 0f);
            SecondaryTouch.UpdateState(false, 0f);
            Menu.UpdateState(false, 0f);
            JoystickButton.UpdateState(false, 0f);
            TrackpadButton.UpdateState(false, 0f);
            JoystickTouch.UpdateState(false, 0f);
            TrackpadTouch.UpdateState(false, 0f);
            TriggerTouch.UpdateState(false, 0f);
            ThumbTouch.UpdateState(false, 0f);
            TriggerNearTouch.UpdateState(false, 0f);
            ThumbNearTouch.UpdateState(false, 0f);
            TrackpadLeft.UpdateState(false, 0f);
            TrackpadRight.UpdateState(false, 0f);
            TrackpadUp.UpdateState(false, 0f);
            TrackpadDown.UpdateState(false, 0f);

            PrimaryAxis.Reset();
            SecondaryAxis.Reset();
        }
    }
}
