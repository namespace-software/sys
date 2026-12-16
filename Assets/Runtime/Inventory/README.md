# Runtime VR Inventory

Framework-independent runtime inventory for Unity VR projects, with an optional Hurricane VR adapter and ScenarioSystem condition.

## Item data

Every physical pickup has an InventoryItem component. It supports two data modes:

- Inline: leave Definition empty and configure Item ID, Display Name, Icon and Max Stack Size directly on the component. This is the quickest option for small projects.
- Shared definition: create an asset through Assets > Create > Inventory > Item Definition and assign it to multiple prefabs. The asset supplies ID, name, icon and maximum stack size; inline fields are ignored.

Amount is configured on the InventoryItem component in both modes. It defines how many units a physical pickup adds. Example: a bolt pickup with Amount = 15 and Max Stack Size = 20 adds 15 units, which can then be retrieved one at a time.

## Stacking rules

1. Items with the same Item ID are compatible.
2. New units fill existing non-full stacks first.
3. Remaining units occupy as many new inventory slots as required.
4. If there are not enough slots for the whole pickup, storing is rejected before the item is released.
5. Clicking a stack retrieves exactly one physical item.
6. If a pickup merges entirely into existing stacks, its incoming GameObject is destroyed after a successful store.
7. If a new stack is needed, the incoming GameObject is retained inactive as the source/template used to instantiate retrieved items. Multiple stacks may share that source.
8. The source object is destroyed only after it is no longer referenced by any stack.

Inventory capacity counts occupied stacks, not individual units.

## Core setup

1. Add one InventoryService to each inventory owner (player rig, chest, cabinet, etc.).
2. Add HVRInventoryRigAdapter to the player rig (or provide another component implementing IInventoryRigAdapter).
3. Assign the rig adapter to each inventory that retrieves items into the player's hands. Configure capacity (8 for player, 4 for chest) and preferred retrieval hand.
4. Add InventoryItem to every storable prefab. Configure inline data or a shared definition. Use the same stable Item ID for items that should stack.
5. Configure Amount for the number of units represented by the pickup, and Max Stack Size for the maximum units per slot.

## Hurricane VR

Assign the left and right HVRHandGrabber references to HVRInventoryRigAdapter. Storable objects need an HVRGrabbable on the item or one of its children.

## UI setup

1. Create a pre-placed World Space Canvas under the player rig or container.
2. Add InventoryPanel and InventoryView, assigning the matching InventoryService.
3. Create slot objects with InventorySlotView, a Unity Button, optional TMP name and icon references, and a TMP Capacity Label. The capacity label displays Count / Max Stack Size and is hidden when Max Stack Size is 1.
4. Use preconfigured slots or a slot prefab. The view displays one slot per stack capacity.
5. Optional left/right store buttons store the currently held item. They are disabled when the held item cannot fit.

Occupied slots retrieve one unit per click. Empty slots are not interactable. If both hands are occupied, retrieval fails and the stack remains stored.

## Opening and closing

Position the panel manually in the scene or prefab. Call InventoryPanel.Open(), Close() or Toggle() from UnityEvents or input handlers.

Each owner should have its own InventoryService, InventoryPanel and InventoryView. A chest can have its own capacity and contents while using the player's rig adapter for retrieval.

## ScenarioSystem

InventoryCondition resolves when at least one unit with the configured Item ID is stored or added later. InventoryService.GetItemCount(itemId) returns the total unit count across stacks.

## Extension point

A different VR framework can be integrated by implementing IInventoryRigAdapter; the inventory core and UI do not reference Hurricane VR.
