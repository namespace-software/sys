using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Core.Inventory.UI
{
    /// <summary>
    /// Displays a fixed number of inventory slots and the hand-store actions.
    /// </summary>
    public sealed class InventoryView : MonoBehaviour
    {
        [SerializeField] private InventoryService _inventory;
        [SerializeField] private Transform _slotsContainer;
        [SerializeField] private InventorySlotView _slotPrefab;
        [SerializeField] private TMP_Text _capacityLabel;
        [SerializeField] private Button _storeLeftButton;
        [SerializeField] private Button _storeRightButton;

        private void OnEnable()
        {
            if (_inventory)
            {
                _inventory.OnItemAdded += HandleInventoryChanged;
                _inventory.OnItemRemoved += HandleInventoryChanged;
            }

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
            if (!_inventory || !_slotsContainer || !_slotPrefab)
                return;

            for (int i = _slotsContainer.childCount - 1; i >= 0; i--)
                Destroy(_slotsContainer.GetChild(i).gameObject);

            int capacity = _inventory.Capacity;
            for (int i = 0; i < capacity; i++)
            {
                InventoryItem item = i < _inventory.Items.Count ? _inventory.Items[i] : null;
                InventorySlotView slot = Instantiate(_slotPrefab, _slotsContainer);

                if (item)
                    slot.Bind(item, () => _inventory.TryRetrieveItem(item));
                else
                    slot.BindEmpty();
            }

            if (_capacityLabel)
                _capacityLabel.text = $"{_inventory.Items.Count} / {capacity}";

            if (_storeLeftButton)
                _storeLeftButton.interactable = _inventory.HasFreeSlots;
            if (_storeRightButton)
                _storeRightButton.interactable = _inventory.HasFreeSlots;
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
