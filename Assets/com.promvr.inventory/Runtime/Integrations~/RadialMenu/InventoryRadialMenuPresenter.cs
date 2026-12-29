using System.Collections.Generic;
using _Core.UI.RadialMenu;
using UnityEngine;

namespace _Core.Inventory.Integrations
{
    /// <summary>
    /// Presents inventory stacks in a radial menu and retrieves one item from the selected stack.
    /// This optional integration requires the PromVR Radial Menu package.
    /// </summary>
    public sealed class InventoryRadialMenuPresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InventoryService _inventory;
        [SerializeField] private RadialMenu _radialMenu;

        [Header("Behaviour")]
        [SerializeField] private bool _closeAfterSuccessfulRetrieval = true;

        private readonly List<RadialMenuItemData> _menuItems = new List<RadialMenuItemData>();
        private readonly Dictionary<RadialMenuItemData, InventoryStack> _stacksByMenuItem =
            new Dictionary<RadialMenuItemData, InventoryStack>();

        private bool _previousCloseOnSelection;

        private void OnEnable()
        {
            if (_inventory)
                _inventory.OnChanged += HandleInventoryChanged;

            if (_radialMenu)
            {
                _previousCloseOnSelection = _radialMenu.CloseOnSelection;
                _radialMenu.CloseOnSelection = false;
                _radialMenu.ItemSelected += HandleItemSelected;
            }

            Refresh();
        }

        private void OnDisable()
        {
            if (_inventory)
                _inventory.OnChanged -= HandleInventoryChanged;

            if (_radialMenu)
            {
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

        /// <summary>Rebuilds radial menu entries from the current inventory stacks.</summary>
        public void Refresh()
        {
            if (!_inventory || !_radialMenu)
                return;

            _menuItems.Clear();
            _stacksByMenuItem.Clear();

            IReadOnlyList<InventoryStack> stacks = _inventory.Items;
            int slotCount = _radialMenu.SectorViews.Count;
            int stackIndex = 0;

            for (int slotIndex = 0; slotIndex < slotCount; slotIndex++)
            {
                RadialMenuItemData menuItem = null;

                while (stackIndex < stacks.Count)
                {
                    InventoryStack stack = stacks[stackIndex++];
                    if (stack == null || !stack.Item || stack.Count <= 0)
                        continue;

                    string title = stack.MaxStackSize > 1
                        ? $"{stack.DisplayName} ({stack.Count})"
                        : stack.DisplayName;

                    menuItem = new RadialMenuItemData(title, stack.Icon);
                    _stacksByMenuItem.Add(menuItem, stack);
                    break;
                }

                _menuItems.Add(menuItem);
            }

            if (stackIndex < stacks.Count)
                Debug.LogWarning("Inventory has more stacks than the radial menu has predefined sectors.", this);

            _radialMenu.SetSlotItems(_menuItems);
        }

        private void HandleInventoryChanged()
        {
            Refresh();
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
