using System;
using UnityEngine;

namespace PromVR.ControllerInput
{
    /// <summary>
    /// Current value and change event for one two-dimensional controller axis.
    /// </summary>
    public sealed class ControllerAxisInput
    {
        private const float ChangeEpsilonSqr = 0.00000001f;

        public event Action<Vector2> ValueChanged;

        public Vector2 Value { get; private set; }

        internal void UpdateValue(Vector2 value)
        {
            if ((value - Value).sqrMagnitude <= ChangeEpsilonSqr)
                return;

            Value = value;
            ValueChanged?.Invoke(value);
        }

        internal void Reset()
        {
            UpdateValue(Vector2.zero);
        }
    }
}
