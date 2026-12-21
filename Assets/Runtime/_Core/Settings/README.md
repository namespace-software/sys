# PromVR settings

The settings system stores four independent groups: Locomotion, Comfort, Haptics, and Tracking.
The data model is independent from HVR and other concrete XR rig implementations.

## Structure

- `PromVRSettings` is the root serializable model.
- `LocomotionSettings`, `ComfortSettings`, `HapticsSettings`, and `TrackingSettings` contain their own data and cloning/normalization logic.
- `PromVRSettingsAsset` stores project defaults.
- `PromVRSettingsController` owns the runtime copy and exposes the public API and change events.
- `PromVRSettingsAdapter` is the optional rig integration point.
- `HVRSettingsAdapter` applies the Locomotion group to Hurricane VR.
- `PromVRSettingsInput` optionally maps a controller button to locomotion mode switching.

## Optional implementations

All four groups remain part of `PromVRSettings`, regardless of which implementations are present in a project.
An absent implementation simply means that the corresponding values are stored but not applied. It does not prevent other groups from working.

The HVR adapter currently applies only Locomotion. It intentionally ignores Comfort, Haptics, and Tracking.
A comfort component can subscribe to `ComfortSettingsChanged` and read `CurrentSettings.Comfort` on enable.
Haptics and Tracking integrations can subscribe to their respective group events when implementations are added.

## Setup

1. Create an asset through **Create → PromVR → Settings**.
2. Add `PromVRSettingsController` to the rig root and assign the asset.
3. Add a concrete adapter when the project needs rig-specific application. For HVR, use `HVRSettingsAdapter`.
4. Add `PromVRSettingsInput` only when controller-button locomotion switching is required.
5. Keep UI changes on the controller API.

## Public API

- `SetLocomotionMode(LocomotionMode mode)`
- `SetModeSwitchByButtonEnabled(bool enabled)`
- `SetVignetteEnabled(bool enabled)`
- `SetHapticsEnabled(bool enabled)`
- `SetHapticsIntensity(float intensity)`
- `SetTrackingOrigin(TrackingOriginMode origin)`
- `TryToggleLocomotionMode()`
- `ResetToDefaults()`

Runtime changes are applied immediately where an implementation exists, raise group-specific and aggregate events, and never modify the settings asset.
