using System.Collections.Generic;
using _Core.UI.RadialMenu;
using UnityEngine;

namespace _Core.Inventory.Integrations
{
    /// <summary>
    /// Populates a radial menu from inventory stacks and retrieves one physical item
    /// from the selected stack.
    /// </summary>
    public sealed class InventoryRadialMenuController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InventoryService _inventory;
        [SerializeField] private RadialMenu _radialMenu;

        [Header("Behaviour")]
        [SerializeField] private bool _closeAfterSuccessfulRetrieval = true;

        private readonly List<RadialMenuItemData> _menuItems = new List<RadialMenuItemData>();
        private readonly Dictionary<string, InventoryStack> _stacksByMenuItemId =
            new Dictionary<string, InventoryStack>();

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

        /// <summary>
        /// Refreshes the entries and opens the menu.
        /// </summary>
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

            if (_radialMenu.gameObject.activeSelf)
                Close();
            else
                Open();
        }

        public void Refresh()
        {
            if (!_inventory || !_radialMenu)
                return;

            _menuItems.Clear();
            _stacksByMenuItemId.Clear();

            IReadOnlyList<InventoryStack> stacks = _inventory.Items;
            for (int i = 0; i < stacks.Count; i++)
            {
                InventoryStack stack = stacks[i];
                if (stack == null || !stack.Item || stack.Count <= 0)
                    continue;

                // Use the slot index as the menu ID: different stacks can share an Item ID.
                string menuItemId = i.ToString();
                string title = stack.MaxStackSize > 1
                    ? $"{stack.DisplayName} ({stack.Count})"
                    : stack.DisplayName;

                _menuItems.Add(new RadialMenuItemData(
                    menuItemId,
                    title,
                    stack.Icon,
                    $"{stack.Count} / {stack.MaxStackSize}"));

                _stacksByMenuItemId.Add(menuItemId, stack);
            }

            _radialMenu.SetItems(_menuItems);
        }

        private void HandleInventoryChanged()
        {
            Refresh();
        }

        private void HandleItemSelected(RadialMenuItemData menuItem)
        {
            if (menuItem == null ||
                !_stacksByMenuItemId.TryGetValue(menuItem.Id, out InventoryStack stack))
                return;

            if (_inventory.TryRetrieveItem(stack) && _closeAfterSuccessfulRetrieval)
                _radialMenu.Close();
        }
    }
}