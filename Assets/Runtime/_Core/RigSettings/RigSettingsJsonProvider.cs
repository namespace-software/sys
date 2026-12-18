using System;
using System.IO;
using UnityEngine;

namespace PromVR.RigSettings
{
    /// <summary>
    /// Persists rig settings as JSON in Application.persistentDataPath.
    /// </summary>
    public sealed class RigSettingsJsonProvider : IRigSettingsProvider
    {
        public const string DefaultFileName = "RigSettings.json";

        private readonly string _filePath;

        public string FilePath => _filePath;

        public RigSettingsJsonProvider(string fileName = DefaultFileName)
        {
            _filePath = Path.Combine(Application.persistentDataPath, fileName);
        }

        public RigSettings Load()
        {
            var settings = new RigSettings();

            if (!File.Exists(_filePath))
                return settings;

            try
            {
                var json = File.ReadAllText(_filePath);
                JsonUtility.FromJsonOverwrite(json, settings);
                settings.Normalize();
                return settings;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not load rig settings from '{_filePath}'. Default settings will be used. {exception}");
                return new RigSettings();
            }
        }

        public void Save(RigSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var normalizedSettings = settings.Clone();
            normalizedSettings.Normalize();

            var temporaryPath = _filePath + ".tmp";
            var json = JsonUtility.ToJson(normalizedSettings, true);

            File.WriteAllText(temporaryPath, json);

            if (File.Exists(_filePath))
                File.Delete(_filePath);

            File.Move(temporaryPath, _filePath);
        }
    }
}
