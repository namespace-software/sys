namespace PromVR.ControllerInput
{
    /// <summary>
    /// Inspector configuration identifying a controller hand and button.
    /// Runtime input is resolved by ControllerInput.
    /// </summary>
    [System.Serializable]
    public sealed class ControllerButtonReference
    {
        public ControllerHand hand = ControllerHand.Right;
        public ControllerButton button = ControllerButton.Trigger;
    }
}
