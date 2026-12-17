# Radial Menu

A reusable uGUI radial selector. It has no dependency on Inventory or a specific gameplay system.

## Setup

1. Create a uGUI object with a centered RectTransform and add `RadialMenu`.
2. Assign its Menu Rect (or leave it empty to use this object's RectTransform).
3. Add the required number of `RadialMenuSectorView` objects as children. Place and size them manually in the scene or prefab.
4. Assign those objects to the **Sector Views** list in `RadialMenu`.
5. Add one entry per sector to the **Items** list. Each entry contains an ID, title and optional icon.
6. Configure each sector view's icon, title and selection background references.
7. Keep the menu root inactive initially if it should start hidden. Call `Open()` to show it.
8. Make sure the scene has an EventSystem and the Canvas has a GraphicRaycaster. For VR, configure `HVRUIPointer` to target this Canvas.

The component does not instantiate, destroy, resize or position sector views. The number and layout of sector views are controlled manually in the hierarchy/Inspector.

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

## Public API

- `SetItems(items)` replaces the data list and binds it to the pre-assigned sector views.
- `RefreshSectors()` reapplies the Inspector-configured items to the assigned views.
- `GetItem(index)` returns item data by index.
- `SelectItem(index)` or `SelectItem(item)` changes the highlighted entry.
- `ConfirmSelection()` confirms the highlighted entry.
- `Open()`, `Close()` and `Toggle()` control visibility.
- `SelectedIndex`, `SelectedItem`, `Items` and `SectorViews` expose the current state.

Selection can be observed through the C# `SelectionChanged` / `ItemSelected` events or the Inspector-configurable `OnSelectionChanged` / `OnItemSelected` UnityEvents.

## Input

- Point at a bound entry with `HVRUIPointer` (or any EventSystem-based UI pointer) to highlight it.
- Press the pointer's UI click/submit action while pointing at an entry to select it.
- The menu closes after selection when `Close On Selection` is enabled.
- Call `Close()` from your VR input/controller to cancel the menu.

## Inventory integration

Add `InventoryRadialMenuController` to an always-active object on the player rig (not to a menu root that is disabled while closed). Assign the player's `InventoryService` and the `RadialMenu`.

The controller builds one entry per occupied inventory stack, using the stack's display name and icon. When the player points at an entry and clicks it, the controller calls `InventoryService.TryRetrieveItem` for that stack. The inventory service handles hand selection and spawns/grabs one physical unit.

The menu refreshes automatically when `InventoryService.OnChanged` fires. If retrieval fails (for example, both hands are occupied), the menu stays open so the player can try another entry. On successful retrieval it closes when `Close After Successful Retrieval` is enabled.

Do not attach the controller to the inactive menu root: it must remain enabled to listen for inventory changes and menu selection events.
