using System;
using PromVR.Settings.Features.Comfort;
using PromVR.Settings.Features.Haptics;
using PromVR.Settings.Features.Locomotion;
using PromVR.Settings.Features.Tracking;

namespace PromVR.Settings
{
    /// <summary>
    /// Root data model containing all settings feature groups.
    /// </summary>
    [Serializable]
    public sealed class PromVRSettings
    {
        public LocomotionSettings Locomotion = new LocomotionSettings();
        public ComfortSettings Comfort = new ComfortSettings();
        public HapticsSettings Haptics = new HapticsSettings();
        public TrackingSettings Tracking = new TrackingSettings();

        public PromVRSettings Clone()
        {
            return new PromVRSettings
            {
                Locomotion = Locomotion != null ? Locomotion.Clone() : new LocomotionSettings(),
                Comfort = Comfort != null ? Comfort.Clone() : new ComfortSettings(),
                Haptics = Haptics != null ? Haptics.Clone() : new HapticsSettings(),
                Tracking = Tracking != null ? Tracking.Clone() : new TrackingSettings()
            };
        }

        public void Normalize()
        {
            if (Locomotion == null) Locomotion = new LocomotionSettings();
            if (Comfort == null) Comfort = new ComfortSettings();
            if (Haptics == null) Haptics = new HapticsSettings();
            if (Tracking == null) Tracking = new TrackingSettings();

            Locomotion.Normalize();
            Haptics.Normalize();
            Tracking.Normalize();
        }
    }
}
