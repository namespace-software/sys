using System;
using UnityEngine;

namespace PromVR.RigSettings
{
    /// <summary>
    /// Serializable user preferences for the active VR rig.
    /// Contains data only and has no dependency on a concrete rig implementation.
    /// </summary>
    [Serializable]
    public sealed class RigSettings
    {
        public const int CurrentSchemaVersion = 1;

        public int SchemaVersion = CurrentSchemaVersion;
        public LocomotionMode ActiveLocomotionMode = LocomotionMode.Continuous;
        public bool AllowLocomotionModeSwitchByButton = true;
        public bool VignetteEnabled = true;

        public RigSettings Clone()
        {
            return new RigSettings
            {
                SchemaVersion = SchemaVersion,
                ActiveLocomotionMode = ActiveLocomotionMode,
                AllowLocomotionModeSwitchByButton = AllowLocomotionModeSwitchByButton,
                VignetteEnabled = VignetteEnabled
            };
        }

        public void Normalize()
        {
            SchemaVersion = CurrentSchemaVersion;

            if (!Enum.IsDefined(typeof(LocomotionMode), ActiveLocomotionMode))
                ActiveLocomotionMode = LocomotionMode.Continuous;
        }
    }
}
