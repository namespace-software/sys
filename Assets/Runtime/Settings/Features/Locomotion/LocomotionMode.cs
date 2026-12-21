namespace PromVR.Settings.Features.Locomotion
{
    /// <summary>
    /// Locomotion modes supported by the settings model.
    /// Concrete rig adapters decide how each mode is implemented.
    /// </summary>
    public enum LocomotionMode
    {
        Teleport = 0,
        Continuous = 1
    }
}
