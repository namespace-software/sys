# Rig settings

The rig settings module uses a project-level ScriptableObject asset as its only configuration source.
It has no JSON or file-system persistence.

## Components

- `RigSettingsAsset` stores default project configuration and can be created through **Create → PromVR → Rig Settings**.
- `RigSettingsController` is the public runtime API and owns a runtime copy of the settings.
- `RigSettingsAdapter` applies rig-specific settings.
- `HVRRigSettingsAdapter` maps Teleport and Continuous modes to Hurricane VR components.
- `RigSettingsInput` optionally maps a button from the platform-independent Controller Input layer to mode switching.

The controller clones values from the asset during initialization. Changes made through the runtime API never modify the asset.

Vignette is a rig-independent setting. A vignette controller should subscribe directly to
`RigSettingsController.VignetteEnabledChanged` and read `VignetteEnabled` once when enabled.
It should not be routed through `RigSettingsAdapter`.

## Scene setup

1. Create a settings asset through **Create → PromVR → Rig Settings**.
2. Add `RigSettingsController` to the rig root.
3. Assign the settings asset to **Settings Asset**.
4. Assign an adapter derived from `RigSettingsAdapter` (for Hurricane VR, use `HVRRigSettingsAdapter`).
5. Add `RigSettingsInput` if physical-button switching is required.
6. Assign the `ControllerInput` component and select a button in the Inspector.
7. Keep UI changes on the public controller API.

## Public API

- `SetLocomotionMode(LocomotionMode mode)`
- `SetModeSwitchByButtonEnabled(bool enabled)`
- `SetVignetteEnabled(bool enabled)`
- `TryToggleLocomotionMode()`
- `ResetToDefaults()`

The button-switch permission only affects `TryToggleLocomotionMode`. UI can always set a mode directly.

## Runtime behavior

- At startup, the controller copies defaults from the assigned asset.
- Runtime changes are applied immediately and raise the corresponding events.
- Runtime changes are not written back to the asset and do not persist after the application restarts.
- `ResetToDefaults()` restores the runtime state from the assigned asset.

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
