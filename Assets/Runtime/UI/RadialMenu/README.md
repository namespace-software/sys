# Radial Menu

A reusable uGUI radial selector. It has no dependency on Inventory or a specific gameplay system.

## Setup

1. Create a uGUI object with a centered RectTransform and add `RadialMenu`.
2. Assign its Menu Rect (or leave it empty to use this object's RectTransform).
3. Assign the `Sector.prefab` (or another prefab containing `RadialMenuSectorView` and `RadialMenuSectorGraphic`) to **Sector Prefab**.
4. Keep **Auto Generate Sectors** enabled. The menu creates one sector view for each item.
5. Configure **Start Angle**, **Arc Angle**, **Clockwise**, **Inner Radius**, **Outer Radius** and **Sector Gap**.
6. Add entries to **Items**. Each entry contains a title and optional icon.
7. Configure the sector prefab's icon and title references. The `RadialMenuSectorGraphic` should be on the same GameObject as `RadialMenuSectorView`.
8. Keep the menu root inactive initially if it should start hidden. Call `Open()` to show it.
9. Make sure the scene has an EventSystem and the Canvas has a GraphicRaycaster. For VR, configure `HVRUIPointer` to target this Canvas.

When auto-generation is disabled, assign pre-placed sector views to **Sector Views** manually. The menu still applies the configured geometry to their `RadialMenuSectorGraphic` components.

## Sector layout

- `Arc Angle` is the total angular range occupied by the menu, clamped to 0–360 degrees.
- The total arc is divided evenly between the current items.
- `Start Angle` defines the first sector's leading edge. 0 degrees points up.
- `Clockwise` controls the direction in which sectors are distributed.
- `Inner Radius` and `Outer Radius` define the ring thickness.
- `Sector Gap` is measured in Canvas units and is converted to an angular inset by the graphic.

The menu does not use a separate layout group. It configures each sector's geometry through `RadialMenuSectorGraphic.SetSector()`.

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
            new RadialMenuItemData("Hammer", _hammerIcon),
            new RadialMenuItemData("Wrench", _wrenchIcon)
        });

        _menu.ItemSelected += HandleItemSelected;
    }

    public void Show()
    {
        _menu.Open();
    }

    private void HandleItemSelected(RadialMenuItemData item)
    {
        Debug.Log($"Selected: {item.Title}");
    }
}
```

## Public API

- `SetItems(items)` replaces the data list and refreshes the sector views.
- `GenerateSectors()` recreates generated views from the assigned prefab.
- `ClearGeneratedSectors()` removes only views created by this menu.
- `RefreshSectors()` reapplies item data and geometry.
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
