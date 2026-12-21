using System;

namespace PromVR.Settings.Comfort
{
    /// <summary>
    /// User comfort preferences. Optional comfort implementations may ignore this group.
    /// </summary>
    [Serializable]
    public sealed class ComfortSettings
    {
        public bool VignetteEnabled = true;

        public ComfortSettings Clone()
        {
            return new ComfortSettings
            {
                VignetteEnabled = VignetteEnabled
            };
        }

        public void Normalize()
        {
        }
    }
}
