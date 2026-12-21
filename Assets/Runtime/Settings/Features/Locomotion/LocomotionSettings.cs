using System;

namespace PromVR.Settings.Features.Locomotion
{
    [Serializable]
    public sealed class LocomotionSettings
    {
        public LocomotionMode ActiveMode = LocomotionMode.Continuous;
        public bool AllowModeSwitchByButton = true;

        public LocomotionSettings Clone()
        {
            return new LocomotionSettings
            {
                ActiveMode = ActiveMode,
                AllowModeSwitchByButton = AllowModeSwitchByButton
            };
        }

        public void Normalize()
        {
            if (!Enum.IsDefined(typeof(LocomotionMode), ActiveMode))
                ActiveMode = LocomotionMode.Continuous;
        }
    }
}
