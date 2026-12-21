using System;

namespace PromVR.Settings.Tracking
{
    /// <summary>
    /// Generic tracking-origin preference. Adapters may ignore unsupported origin modes.
    /// </summary>
    [Serializable]
    public sealed class TrackingSettings
    {
        public TrackingOriginMode Origin = TrackingOriginMode.Floor;

        public TrackingSettings Clone()
        {
            return new TrackingSettings
            {
                Origin = Origin
            };
        }

        public void Normalize()
        {
            if (!Enum.IsDefined(typeof(TrackingOriginMode), Origin))
                Origin = TrackingOriginMode.Floor;
        }
    }

    public enum TrackingOriginMode
    {
        Device = 0,
        Floor = 1
    }
}
