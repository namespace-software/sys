using System;

namespace PromVR.Settings.Features.Comfort
{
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
    }
}
