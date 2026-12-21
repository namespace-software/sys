using System;
using UnityEngine;

namespace PromVR.Settings.Features.Haptics
{
    [Serializable]
    public sealed class HapticsSettings
    {
        public bool Enabled = true;
        [Range(0f, 1f)] public float Intensity = 1f;

        public HapticsSettings Clone()
        {
            return new HapticsSettings
            {
                Enabled = Enabled,
                Intensity = Intensity
            };
        }

        public void Normalize()
        {
            Intensity = Mathf.Clamp01(Intensity);
        }
    }
}
