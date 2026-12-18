using UnityEngine;

namespace PromVR.RigSettings
{
    /// <summary>
    /// Base class for applying settings to a concrete VR rig.
    /// Keep rig-specific dependencies inside derived adapters.
    /// </summary>
    public abstract class RigSettingsAdapter : MonoBehaviour
    {
        public abstract void Apply(RigSettings settings);
    }
}
