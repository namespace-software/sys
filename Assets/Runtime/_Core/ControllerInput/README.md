# Controller input

The public API is platform-independent. Runtime code should reference only
`PromVR.ControllerInput`; it should not use Hurricane VR types.

## Scene setup

1. Add `ControllerInput` to a GameObject in the active rig/scene.
2. Add `HVRControllerInputAdapter` to the same GameObject.
3. Subscribe to the required button events from your gameplay scripts.

The adapter reads HVR's processed button states in `LateUpdate`, after HVR
updates its controller states. It also clears the corresponding hand state if
the HVR manager/controller becomes unavailable.

## Example

```csharp
using PromVR.ControllerInput;
using UnityEngine;

public class ControllerInputExample : MonoBehaviour
{
    [SerializeField] private ControllerInput _input;

    private void OnEnable()
    {
        _input.Right.Trigger.Pressed += OnRightTriggerPressed;
        _input.Right.Trigger.Released += OnRightTriggerReleased;
        _input.Left.Grip.Pressed += OnLeftGripPressed;
    }

    private void OnDisable()
    {
        _input.Right.Trigger.Pressed -= OnRightTriggerPressed;
        _input.Right.Trigger.Released -= OnRightTriggerReleased;
        _input.Left.Grip.Pressed -= OnLeftGripPressed;
    }

    private void OnRightTriggerPressed()
    {
        Debug.Log("Right trigger pressed");
    }

    private void OnRightTriggerReleased()
    {
        Debug.Log("Right trigger released");
    }

    private void OnLeftGripPressed()
    {
        Debug.Log("Left grip pressed");
    }
}
```

Each button exposes `Pressed`, `Released`, `IsPressed`, and `Value`.
The analog value is meaningful for analog controls such as Grip and Trigger.
