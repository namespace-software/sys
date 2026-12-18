# Rig settings

The rig settings module stores user preferences independently from a concrete VR rig.

## Components

- `RigSettingsController` is the public runtime API and owns the current settings.
- `RigSettingsJsonProvider` loads and saves settings in `Application.persistentDataPath/RigSettings.json`.
- `RigSettingsAdapter` applies rig-specific settings.
- `HVRRigSettingsAdapter` maps Teleport and Continuous modes to Hurricane VR components.
- `RigSettingsInput` optionally maps a button from the platform-independent Controller Input layer to mode switching.

Vignette is a rig-independent setting. A vignette controller should subscribe directly to
`RigSettingsController.VignetteEnabledChanged` and read `VignetteEnabled` once when enabled.
It should not be routed through `RigSettingsAdapter`.

## Scene setup

1. Add `RigSettingsController` to the rig root.
2. Assign an adapter derived from `RigSettingsAdapter` (for Hurricane VR, use `HVRRigSettingsAdapter`).
3. Add `RigSettingsInput` if physical-button switching is required.
4. Assign the `ControllerInput` component and select a button in the Inspector.
5. Keep UI changes on the public controller API.

## Public API

- `SetLocomotionMode(LocomotionMode mode)`
- `SetModeSwitchByButtonEnabled(bool enabled)`
- `SetVignetteEnabled(bool enabled)`
- `TryToggleLocomotionMode()`
- `Reload()`
- `Save()`

The button-switch permission only affects `TryToggleLocomotionMode`. UI can always set a mode directly.

## Example: vignette integration

```csharp
private void OnEnable()
{
    _settingsController.VignetteEnabledChanged += OnVignetteEnabledChanged;
    ApplyVignette(_settingsController.VignetteEnabled);
}

private void OnDisable()
{
    _settingsController.VignetteEnabledChanged -= OnVignetteEnabledChanged;
}

private void OnVignetteEnabledChanged(bool enabled)
{
    ApplyVignette(enabled);
}
```

The provider starts with defaults if the JSON file does not exist. Invalid or unreadable files
are reported and defaults are used. Each successful setting change is persisted immediately.
