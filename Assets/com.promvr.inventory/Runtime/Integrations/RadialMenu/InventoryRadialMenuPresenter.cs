using System.Collections.Generic;
using _Core.UI.RadialMenu;
using UnityEngine;

namespace _Core.Inventory.Integrations
{
    /// <summary>
    /// Displays inventory stacks in preconfigured radial menu sectors.
    /// Hovering a populated sector retrieves its item from the inventory.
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
        private readonly Dictionary<int, InventoryStack> _stacksBySectorIndex =
            new Dictionary<int, InventoryStack>();

        private bool _previousCloseOnSelection;

        private void OnEnable()
        {
            if (_inventory)
                _inventory.OnChanged += HandleInventoryChanged;

            if (_radialMenu)
            {
                _previousCloseOnSelection = _radialMenu.CloseOnSelection;
                _radialMenu.CloseOnSelection = false;
                _radialMenu.SelectionChanged += HandleSelectionChanged;
            }

            Refresh();
        }

        private void OnDisable()
        {
            if (_inventory)
                _inventory.OnChanged -= HandleInventoryChanged;

            if (_radialMenu)
            {
                _radialMenu.SelectionChanged -= HandleSelectionChanged;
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
            _stacksBySectorIndex.Clear();

            int sectorCount = sectors.Count;
            int stackIndex = 0;

            for (int sectorIndex = 0; sectorIndex < sectorCount; sectorIndex++)
            {
                InventoryStack stack = null;

                while (stackIndex < stacks.Count)
                {
                    stack = stacks[stackIndex++];
                    if (stack != null && stack.Item && stack.Count > 0)
                        break;

                    stack = null;
                }

                if (stack == null)
                {
                    _menuItems.Add(new RadialMenuItemData(string.Empty));
                    continue;
                }

                string title = stack.MaxStackSize > 1
                    ? $"{stack.DisplayName} ({stack.Count})"
                    : stack.DisplayName;

                _menuItems.Add(new RadialMenuItemData(title, stack.Icon));
                _stacksBySectorIndex.Add(sectorIndex, stack);
            }

            if (stackIndex < stacks.Count)
                Debug.LogWarning(
                    $"Inventory has more stacks than the radial menu has sectors ({sectorCount}). " +
                    "Only the first available stacks are displayed.",
                    this);

            _radialMenu.SetItems(_menuItems);
        }

        private void HandleInventoryChanged()
        {
            Refresh();
        }

        private void HandleSelectionChanged(int sectorIndex)
        {
            if (sectorIndex < 0 ||
                !_stacksBySectorIndex.TryGetValue(sectorIndex, out InventoryStack stack))
                return;

            if (_inventory.TryRetrieveItem(stack) && _closeAfterSuccessfulRetrieval)
                _radialMenu.Close();
        }
    }
}
