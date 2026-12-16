using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Core.Inventory.UI
{
    /// <summary>
    /// Displays inventory contents using preconfigured slots or generated slot prefabs.
    /// </summary>
    public sealed class InventoryView : MonoBehaviour
    {
        public enum SlotCreationMode
        {
            Preconfigured,
            GenerateFromPrefab
        }

        [SerializeField] private InventoryService _inventory;
        [SerializeField] private Transform _slotsContainer;
        [SerializeField] private SlotCreationMode _slotCreationMode;
        [SerializeField] private InventorySlotView _slotPrefab;
        [SerializeField] private TMP_Text _capacityLabel;
        [SerializeField] private Button _storeLeftButton;
        [SerializeField] private Button _storeRightButton;

        private readonly List<InventorySlotView> _slots = new List<InventorySlotView>();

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
            if (!_inventory || !_slotsContainer)
                return;

            PrepareSlots();

            int visibleSlots = Mathf.Min(_slots.Count, _inventory.Capacity);
            for (int i = 0; i < _slots.Count; i++)
            {
                InventorySlotView slot = _slots[i];
                if (i >= visibleSlots)
                {
                    slot.gameObject.SetActive(false);
                    continue;
                }

                slot.gameObject.SetActive(true);
                InventoryItem item = i < _inventory.Items.Count ? _inventory.Items[i] : null;

                if (item)
                    slot.Bind(item, () => _inventory.TryRetrieveItem(item));
                else
                    slot.BindEmpty();
            }

            if (_capacityLabel)
                _capacityLabel.text = $"{_inventory.Items.Count} / {_inventory.Capacity}";

            if (_storeLeftButton)
                _storeLeftButton.interactable = _inventory.HasFreeSlots;
            if (_storeRightButton)
                _storeRightButton.interactable = _inventory.HasFreeSlots;
        }

        private void PrepareSlots()
        {
            _slots.Clear();

            if (_slotCreationMode == SlotCreationMode.Preconfigured)
            {
                _slots.AddRange(_slotsContainer.GetComponentsInChildren<InventorySlotView>(true));
                return;
            }

            if (!_slotPrefab)
                return;

            for (int i = _slotsContainer.childCount - 1; i >= 0; i--)
                Destroy(_slotsContainer.GetChild(i).gameObject);

            for (int i = 0; i < _inventory.Capacity; i++)
                _slots.Add(Instantiate(_slotPrefab, _slotsContainer));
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
