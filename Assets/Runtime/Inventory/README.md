# Runtime VR Inventory

A framework-independent runtime inventory for Unity VR projects, with an optional Hurricane VR adapter and ScenarioSystem condition.

## Core setup

1. Add one `InventoryService` to each inventory owner (player rig, chest, cabinet, etc.).
2. Add `HVRInventoryRigAdapter` to the player rig (or provide another component implementing `IInventoryRigAdapter`).
3. Assign the rig adapter to the player's `InventoryService`, set its capacity (8 for the player) and preferred retrieval hand.
4. For each storable object, add `InventoryItem` and assign a non-empty, stable `ItemId`. Multiple objects may share an ID; each instance is stored separately.
5. The same object is deactivated while stored and reactivated when retrieved. It is not instantiated or destroyed.

A container's `InventoryService` owns its capacity. Configure 8 slots for the player and 4 for a chest in the Inspector. Capacity is enforced by the service, not only by the UI.

## Hurricane VR

Assign the left and right `HVRHandGrabber` references to `HVRInventoryRigAdapter`. Storable objects need an `HVRGrabbable` on the item or one of its children.

## UI setup

1. Create a pre-placed World Space Canvas under the player rig or the container (for example, as a child of a chest).
2. Add `InventoryPanel` to the panel root. Optionally assign a separate root object to `Panel Root`; otherwise the component's GameObject is shown/hidden.
3. Add `InventoryView` to the panel and assign that container's `InventoryService`.
4. Create a slot prefab with `InventorySlotView`, a Unity `Button`, an optional TMP label and icon, and optionally an empty-slot visual. Assign the references on `InventorySlotView`.
5. Add a Grid Layout Group (or another layout component) to the slots container and assign it, along with the slot prefab, to `InventoryView`.
6. Optionally assign a TMP capacity label and left/right store buttons. Store buttons put the currently held item into this inventory.

The view creates exactly as many slots as the service capacity. Occupied slots can be clicked to retrieve their item directly into a free hand. Empty slots are visible but not interactable. If both hands are occupied, retrieval fails and the item remains stored.

## Opening and closing

The panel is positioned manually in the scene or prefab. The UI does not reposition itself relative to the player or container.

Call `InventoryPanel.Open()` from a UnityEvent to show it. For example, add the panel's `Open()` method to the chest trigger's UnityEvent. Use `Close()` for a close button or another trigger, and `Toggle()` when a toggle action is needed.

Each owner should have its own `InventoryService`, `InventoryPanel` and `InventoryView`. A chest can therefore have a capacity of 4 and its own panel without sharing the player's item list.

## ScenarioSystem

Add `InventoryCondition` to a scenario condition list, assign the inventory service and set the item ID. The condition resolves successfully when an item with that ID is already stored or is added later.

## Extension point

A different VR framework can be integrated by implementing `IInventoryRigAdapter`; the inventory core and UI do not reference Hurricane VR.
