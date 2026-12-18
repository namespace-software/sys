namespace PromVR.RigSettings
{
    /// <summary>
    /// Loads and saves user rig settings.
    /// </summary>
    public interface IRigSettingsProvider
    {
        RigSettings Load();

        void Save(RigSettings settings);
    }
}
