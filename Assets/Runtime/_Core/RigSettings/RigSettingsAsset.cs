using UnityEngine;

namespace PromVR.RigSettings
{
    /// <summary>
    /// Project-level default configuration for a VR rig.
    /// Runtime changes are kept by RigSettingsController and never modify this asset.
    /// </summary>
    [CreateAssetMenu(
        fileName = "RigSettings",
        menuName = "PromVR/Rig Settings",
        order = 0)]
    public sealed class RigSettingsAsset : ScriptableObject
    {
        [SerializeField]
        private RigSettings _defaultSettings = new RigSettings();

        public RigSettings CreateDefaultSettings()
        {
            var settings = _defaultSettings != null
                ? _defaultSettings.Clone()
                : new RigSettings();

            settings.Normalize();
            return settings;
        }
    }
}
