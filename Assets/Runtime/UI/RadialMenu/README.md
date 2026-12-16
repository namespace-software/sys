# Radial Menu

A reusable uGUI radial selector. It has no dependency on Inventory or a specific gameplay system.

## Setup

1. Create a uGUI panel with a centered RectTransform and add `RadialMenu`.
2. Assign the panel RectTransform to Menu Rect (or leave it empty to use this object's RectTransform).
3. Create a child RectTransform as Items Container and assign it.
4. Create an item prefab with `RadialMenuItemView`, an optional Image for the icon, TMP text for the title, and an Image for the selection background.
5. Assign the item prefab. Configure its visual references and the menu radius.
6. Keep the menu panel inactive initially. Call `Open()` to show it.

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

- Move the mouse from the center of the menu to select an entry.
- Left click confirms the current selection.
- Right click closes the menu.
- Set `Confirm On Mouse Click` and `Close On Right Click` to disable these shortcuts.
- Gamepad or VR input can call `SetSelectionDirection(Vector2)` with a direction relative to the menu center. Call `ConfirmSelection()` to confirm and `Close()` to cancel.

The dead zone is a normalized magnitude from 0 to 1 (default 0.15), so it works for both mouse movement and normalized stick input. The first entry is centered at Start Angle (0 degrees points up); entries are distributed clockwise.
