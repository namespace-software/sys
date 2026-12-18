namespace PromVR.ControllerInput
{
    /// <summary>
    /// Selects a controller hand and button in the Inspector,
    /// then resolves the selection to a runtime button input.
    /// </summary>
    [System.Serializable]
    public sealed class ControllerButtonReference
    {
        public enum Hand
        {
            Left,
            Right
        }

        public Hand hand = Hand.Right;
        public ControllerButton button = ControllerButton.Trigger;

        /// <summary>
        /// Gets the selected button input from the provided ControllerInput.
        /// </summary>
        public ControllerButtonInput GetInput(ControllerInput controllerInput)
        {
            if (controllerInput == null)
                return null;

            bool isRightHand = hand == Hand.Right;
            return controllerInput.GetButton(isRightHand, button);
        }
    }
}
