using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace _Core.Inventory.UI
{

    /// <summary>Synchronizes inventory stacks with a collection of UI slot views.</summary>
    public sealed class InventoryView : MonoBehaviour
    {
        /// <summary>Defines how the view obtains its slot objects.</summary>
        public enum SlotCreationMode { /// <summary>Uses slot views that are already placed under the slots container.</summary>
        public enum SlotCreationMode { Preconfigured, /// <summary>Creates slot views from the configured prefab.</summary>
        public enum SlotCreationMode { Preconfigured, GenerateFromPrefab }

        [SerializeField] private InventoryService _inventory;
        [SerializeField] private Transform _slotsContainer;
        [SerializeField] private SlotCreationMode _slotCreationMode;
        [SerializeField] private InventorySlotView _slotPrefab;
        [SerializeField] private Button _storeLeftButton;
        [SerializeField] private Button _storeRightButton;

        private readonly List<InventorySlotView> _slots = new List<InventorySlotView>();
        private int _generatedSlotCapacity = -1;

        private void OnEnable()
        {
            if (_inventory)
                _inventory.OnChanged += HandleInventoryChanged;
            if (_storeLeftButton)
                _storeLeftButton.onClick.AddListener(StoreLeft);
            if (_storeRightButton)
                _storeRightButton.onClick.AddListener(StoreRight);
            Refresh();
        }

        private void OnDisable()
        {
            if (_inventory)
                _inventory.OnChanged -= HandleInventoryChanged;
            if (_storeLeftButton)
                _storeLeftButton.onClick.RemoveListener(StoreLeft);
            if (_storeRightButton)
                _storeRightButton.onClick.RemoveListener(StoreRight);
        }

        /// <summary>Refreshes visible slots and storage buttons from the current inventory state.</summary>
        public void Refresh()
        {
            if (!_inventory || !_slotsContainer)
                return;

            PrepareSlots();
            int visibleSlots = Mathf.Min(_slots.Count, _inventory.Capacity);
            for (int i = 0; i < _slots.Count; i++)
            {
                InventorySlotView slot = _slots[i];
                if (!slot)
                    continue;
                if (i >= visibleSlots)
                {
                    slot.gameObject.SetActive(false);
                    continue;
                }

                slot.gameObject.SetActive(true);
                InventoryStack stack = i < _inventory.Items.Count ? _inventory.Items[i] : null;
                if (stack != null)
                    slot.Bind(stack, () => _inventory.TryRetrieveItem(stack));
                else
                    slot.BindEmpty();
            }

            if (_storeLeftButton)
                _storeLeftButton.interactable = true;
            if (_storeRightButton)
                _storeRightButton.interactable = true;
        }

        private void PrepareSlots()
        {
            if (_slotCreationMode == SlotCreationMode.Preconfigured)
            {
                _slots.Clear();
                _slots.AddRange(_slotsContainer.GetComponentsInChildren<InventorySlotView>(true));
                return;
            }

            if (!_slotPrefab)
                return;

            if (_generatedSlotCapacity != _inventory.Capacity)
            {
                for (int i = _slotsContainer.childCount - 1; i >= 0; i--)
                    Destroy(_slotsContainer.GetChild(i).gameObject);

                _slots.Clear();
                for (int i = 0; i < _inventory.Capacity; i++)
                    _slots.Add(Instantiate(_slotPrefab, _slotsContainer));

                _generatedSlotCapacity = _inventory.Capacity;
            }
        }

        private void HandleInventoryChanged()
        {
            Refresh();
        }

        private void StoreLeft() => _inventory.TryStoreHeldItem(InventoryHand.Left);
        private void StoreRight() => _inventory.TryStoreHeldItem(InventoryHand.Right);
    }
}