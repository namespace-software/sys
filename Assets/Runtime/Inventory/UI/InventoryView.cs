using UnityEngine;
using UnityEngine.UI;

namespace _Core.Inventory.UI
{
    /// <summary>
    /// Binds inventory contents and hand-store actions to a simple Unity UI.
    /// </summary>
    public sealed class InventoryView : MonoBehaviour
    {
        [SerializeField] private InventoryService _inventory;
        [SerializeField] private Transform _itemsContainer;
        [SerializeField] private InventoryItemButton _itemButtonPrefab;
        [SerializeField] private Button _storeLeftButton;
        [SerializeField] private Button _storeRightButton;

        private void OnEnable()
        {
            if (!_inventory)
                return;

            _inventory.OnItemAdded += HandleInventoryChanged;
            _inventory.OnItemRemoved += HandleInventoryChanged;

            if (_storeLeftButton)
                _storeLeftButton.onClick.AddListener(StoreLeft);
            if (_storeRightButton)
                _storeRightButton.onClick.AddListener(StoreRight);

            Refresh();
        }

        private void OnDisable()
        {
            if (_inventory)
            {
                _inventory.OnItemAdded -= HandleInventoryChanged;
                _inventory.OnItemRemoved -= HandleInventoryChanged;
            }

            if (_storeLeftButton)
                _storeLeftButton.onClick.RemoveListener(StoreLeft);
            if (_storeRightButton)
                _storeRightButton.onClick.RemoveListener(StoreRight);
        }

        public void Refresh()
        {
            if (!_inventory || !_itemsContainer || !_itemButtonPrefab)
                return;

            for (int i = _itemsContainer.childCount - 1; i >= 0; i--)
                Destroy(_itemsContainer.GetChild(i).gameObject);

            foreach (InventoryItem item in _inventory.Items)
            {
                if (!item)
                    continue;

                InventoryItemButton button = Instantiate(_itemButtonPrefab, _itemsContainer);
                button.Bind(item, () => _inventory.TryRetrieveItem(item));
            }
        }

        private void HandleInventoryChanged(InventoryItem item)
        {
            Refresh();
        }

        private void StoreLeft()
        {
            _inventory.TryStoreHeldItem(InventoryHand.Left);
        }

        private void StoreRight()
        {
            _inventory.TryStoreHeldItem(InventoryHand.Right);
        }
    }
}
