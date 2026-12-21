using System;
using PromVR.Settings.Comfort;
using PromVR.Settings.Haptics;
using PromVR.Settings.Locomotion;
using PromVR.Settings.Tracking;

namespace PromVR.Settings
{
    /// <summary>
    /// Root data model containing the settings groups supported by PromVR.
    /// Settings remain available even when a project has no component that applies a group.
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
            if (Locomotion == null)
                Locomotion = new LocomotionSettings();
            if (Comfort == null)
                Comfort = new ComfortSettings();
            if (Haptics == null)
                Haptics = new HapticsSettings();
            if (Tracking == null)
                Tracking = new TrackingSettings();

            Locomotion.Normalize();
            Comfort.Normalize();
            Haptics.Normalize();
            Tracking.Normalize();
        }
    }
}
