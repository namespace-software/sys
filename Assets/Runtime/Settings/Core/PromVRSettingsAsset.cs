using UnityEngine;

namespace PromVR.Settings
{
    /// <summary>
    /// Project-level default settings. Runtime changes never modify this asset.
    /// </summary>
    [CreateAssetMenu(
        fileName = "PromVRSettings",
        menuName = "PromVR/Settings",
        order = 0)]
    public sealed class PromVRSettingsAsset : ScriptableObject
    {
        [SerializeField]
        private PromVRSettings _defaultSettings = new PromVRSettings();

        public PromVRSettings CreateDefaultSettings()
        {
            var settings = _defaultSettings != null
                ? _defaultSettings.Clone()
                : new PromVRSettings();

            settings.Normalize();
            return settings;
        }
    }
}
