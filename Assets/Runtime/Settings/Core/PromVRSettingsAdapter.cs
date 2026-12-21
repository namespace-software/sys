using UnityEngine;

namespace PromVR.Settings
{
    /// <summary>
    /// Base class for applying supported settings to a concrete XR rig.
    /// Derived adapters may ignore groups they do not support.
    /// </summary>
    public abstract class PromVRSettingsAdapter : MonoBehaviour
    {
        public abstract void Apply(PromVRSettings settings);
    }
}
