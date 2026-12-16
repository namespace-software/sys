# Runtime VR Inventory

A framework-independent runtime inventory for Unity VR projects, with an optional Hurricane VR adapter and ScenarioSystem condition.

## Core setup

1. Add `InventoryService` to a scene GameObject.
2. Add `HVRInventoryRigAdapter` to the rig (or provide another component implementing `IInventoryRigAdapter`).
3. Assign the rig adapter to `InventoryService` and configure the preferred retrieval hand.
4. For each storable object, add `InventoryItem` and assign a non-empty, stable `ItemId`. Multiple objects may share an ID; each instance is stored separately.
5. The same object is deactivated while stored and reactivated when retrieved. It is not instantiated or destroyed.

## Hurricane VR

Assign the left and right `HVRHandGrabber` references to `HVRInventoryRigAdapter`. Storable objects need an `HVRGrabbable` on the item or one of its children.

## UI

Create a button prefab containing `InventoryItemButton`, a Unity `Button`, and an optional TMP label and icon. Add `InventoryView` to the inventory panel and assign the inventory service, item container, and button prefab. Optional left/right store buttons put the currently held item into inventory. If both hands are occupied, the user can choose which hand's item to store.

## ScenarioSystem

Add `InventoryCondition` to a scenario condition list, assign the inventory service and set the item ID. The condition resolves successfully when an item with that ID is already stored or is added later.

## Extension point

A different VR framework can be integrated by implementing `IInventoryRigAdapter`; the inventory core and UI do not reference Hurricane VR.
