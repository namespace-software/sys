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
