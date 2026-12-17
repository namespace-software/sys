# Radial Menu

A reusable uGUI radial selector. It has no dependency on Inventory or a specific gameplay system.

## Setup

1. Create a uGUI panel with a centered RectTransform and add `RadialMenu`.
2. Assign the panel RectTransform to Menu Rect (or leave it empty to use this object's RectTransform).
3. Create a child RectTransform as Items Container and assign it.
4. Create an item prefab with `RadialMenuItemView`, an optional Image for the icon, TMP text for the title, and an Image for the selection background.
5. Assign the item prefab. Configure its visual references and the menu radius.
6. Keep the menu panel inactive initially. Call `Open()` to show it.
7. Make sure the scene has an EventSystem and the Canvas has a GraphicRaycaster. For VR, configure `HVRUIPointer` to target this Canvas.

## Usage

```csharp
using System.Collections.Generic;
using _Core.UI.RadialMenu;
using UnityEngine;

public sealed class ToolPicker : MonoBehaviour
{
    [SerializeField] private RadialMenu _menu;
    [SerializeField] private Sprite _hammerIcon;
    [SerializeField] private Sprite _wrenchIcon;

    private void Start()
    {
        _menu.SetItems(new List<RadialMenuItemData>
        {
            new RadialMenuItemData("hammer", "Hammer", _hammerIcon),
            new RadialMenuItemData("wrench", "Wrench", _wrenchIcon)
        });

        _menu.ItemSelected += HandleItemSelected;
    }

    public void Show()
    {
        _menu.Open();
    }

    private void HandleItemSelected(RadialMenuItemData item)
    {
        Debug.Log($"Selected: {item.Id}");
    }
}
```

## Input

- Point at an entry with `HVRUIPointer` (or any EventSystem-based UI pointer) to highlight it.
- Press the pointer's UI click/submit action while pointing at an entry to select it.
- The menu closes after selection when `Close On Selection` is enabled.
- Call `Close()` from your VR input/controller to cancel the menu.
- `ConfirmSelection()` remains available for a separate confirmation action if needed.

Each item receives standard Unity `IPointerEnterHandler` and `IPointerClickHandler` events. The first entry is centered at Start Angle (0 degrees points up); entries are distributed clockwise.


## Inventory integration

Add `InventoryRadialMenuController` to an always-active object on the player rig (not to the menu panel that is disabled while closed). Assign the player's `InventoryService` and the `RadialMenu`.

Call `InventoryRadialMenuController.Open()` from your VR input action. The controller builds one entry per occupied inventory stack, using the stack's display name, icon and count. When the player points at an entry with `HVRUIPointer` and clicks it, the controller calls `InventoryService.TryRetrieveItem` for that stack. The inventory service handles hand selection and spawns/grabs one physical unit.

The menu refreshes automatically when `InventoryService.OnChanged` fires. If retrieval fails (for example, both hands are occupied), the menu stays open so the player can try another entry. On successful retrieval it closes when `Close After Successful Retrieval` is enabled.

Do not attach the controller to the inactive menu root: it must remain enabled to listen for inventory changes and menu selection events.


## Radial Layout Group

Add `RadialLayoutGroup` to the `ItemsContainer` object. It works similarly to `HorizontalLayoutGroup` / `VerticalLayoutGroup`: direct child RectTransforms are laid out automatically whenever children are added or removed.

Settings:
- **Radius** — distance from the center to each child.
- **Child Width / Height** — size assigned to each child RectTransform.
- **Start Angle** — angle of the first child; 0 degrees is at the top.
- **Clockwise** — controls the direction in which children are arranged.
- **Rotate Children** — rotates each child to follow its radial position.

When `RadialMenu` finds this component on `ItemsContainer`, it leaves positioning to the layout group. Without it, the menu uses its built-in radial positioning as a fallback.

The layout group arranges child objects; it does not generate wedge-shaped meshes. Each child can use a custom sector Graphic or a prepared sector sprite for its visual shape.
