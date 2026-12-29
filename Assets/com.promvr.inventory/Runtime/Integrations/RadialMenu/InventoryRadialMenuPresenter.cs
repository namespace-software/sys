using System;
using System.Collections.Generic;
using _Core.UI.RadialMenu;
using TMPro;
using UnityEngine;

namespace _Core.Inventory.Integrations
{
    /// <summary>
    /// Displays inventory stacks in preconfigured radial menu sectors.
    /// This optional integration requires the PromVR Radial Menu package.
    /// </summary>
    public sealed class InventoryRadialMenuPresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InventoryService _inventory;
        [SerializeField] private RadialMenu _radialMenu;
        [SerializeField] private TMP_Text _itemTitle;

        [Header("Behaviour")]
        [SerializeField] private bool _closeAfterSuccessfulRetrieval = true;

        private readonly List<RadialMenuItemData> _menuItems = new List<RadialMenuItemData>();
        private readonly Dictionary<RadialMenuItemData, InventoryStack> _stacksByMenuItem =
            new Dictionary<RadialMenuItemData, InventoryStack>();

        private bool _previousCloseOnSelection;

        /// <summary>The item currently hovered in the radial menu, or null when no valid sector is selected.</summary>
        public RadialMenuItemData HoveredItem { get; private set; }

        /// <summary>Raised when the hovered item changes. Receives null when selection is cleared.</summary>
        public event Action<RadialMenuItemData> ItemHovered;

        private void OnEnable()
        {
            SetHoveredItem(null);

            if (_inventory)
                _inventory.OnChanged += HandleInventoryChanged;

            if (_radialMenu)
            {
                _previousCloseOnSelection = _radialMenu.CloseOnSelection;
                _radialMenu.CloseOnSelection = false;
                _radialMenu.SelectedItemChanged += HandleSelectedItemChanged;
                _radialMenu.ItemSelected += HandleItemSelected;
            }

            Refresh();
        }

        private void OnDisable()
        {
            SetHoveredItem(null);

            if (_inventory)
                _inventory.OnChanged -= HandleInventoryChanged;

            if (_radialMenu)
            {
                _radialMenu.SelectedItemChanged -= HandleSelectedItemChanged;
                _radialMenu.ItemSelected -= HandleItemSelected;
                _radialMenu.CloseOnSelection = _previousCloseOnSelection;
            }
        }

        /// <summary>Refreshes the menu and opens it.</summary>
        public void Open()
        {
            Refresh();

            if (_radialMenu)
                _radialMenu.Open();
        }

        public void Close()
        {
            if (_radialMenu)
                _radialMenu.Close();
        }

        public void Toggle()
        {
            if (!_radialMenu)
                return;

            if (_radialMenu.IsOpen)
                Close();
            else
                Open();
        }

        /// <summary>
        /// Updates content in the existing sector views. The number of menu items always
        /// matches the preconfigured sector count, so the menu keeps its existing layout.
        /// </summary>
        public void Refresh()
        {
            if (!_inventory || !_radialMenu)
                return;

            IReadOnlyList<RadialMenuSectorView> sectors = _radialMenu.SectorViews;
            IReadOnlyList<InventoryStack> stacks = _inventory.Items;

            _menuItems.Clear();
            _stacksByMenuItem.Clear();
            SetHoveredItem(null);

            int sectorCount = sectors.Count;
            int stackIndex = 0;

            while (stackIndex < stacks.Count && _menuItems.Count < sectorCount)
            {
                InventoryStack stack = stacks[stackIndex++];
                if (stack == null || !stack.Item || stack.Count <= 0)
                    continue;

                string title = stack.MaxStackSize > 1
                    ? $"{stack.DisplayName} ({stack.Count})"
                    : stack.DisplayName;

                RadialMenuItemData menuItem = new RadialMenuItemData(title, stack.Icon);
                _menuItems.Add(menuItem);
                _stacksByMenuItem.Add(menuItem, stack);
            }

            if (stackIndex < stacks.Count)
                Debug.LogWarning(
                    $"Inventory has more stacks than the radial menu has sectors ({sectorCount}). " +
                    "Only the first available stacks are displayed.",
                    this);

            // Keep every sector bound so hovering an empty sector still produces a
            // selection change. The presenter maps these placeholders to null.
            while (_menuItems.Count < sectorCount)
                _menuItems.Add(new RadialMenuItemData(string.Empty));

            _radialMenu.SetItems(_menuItems);
        }

        private void HandleInventoryChanged()
        {
            Refresh();
        }

        private void HandleSelectedItemChanged(RadialMenuItemData selectedItem)
        {
            RadialMenuItemData validItem = selectedItem != null &&
                                           _stacksByMenuItem.ContainsKey(selectedItem)
                ? selectedItem
                : null;

            SetHoveredItem(validItem);
        }

        private void SetHoveredItem(RadialMenuItemData item)
        {
            HoveredItem = item;

            if (_itemTitle)
            {
                _itemTitle.text = item != null ? item.Title : string.Empty;
                _itemTitle.enabled = item != null;
            }

            ItemHovered?.Invoke(HoveredItem);
        }

        private void HandleItemSelected(RadialMenuItemData menuItem)
        {
            if (menuItem == null ||
                !_stacksByMenuItem.TryGetValue(menuItem, out InventoryStack stack))
                return;

            if (_inventory.TryRetrieveItem(stack) && _closeAfterSuccessfulRetrieval)
                _radialMenu.Close();
        }
    }
}
