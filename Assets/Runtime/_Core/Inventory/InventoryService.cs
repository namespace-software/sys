using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Core.Inventory
{
    /// <summary>
    /// Stores item GameObjects during the current session and coordinates retrieval through a rig adapter.
    /// </summary>
    public sealed class InventoryService : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour _rigAdapterComponent;
        [SerializeField, Min(0)] private int _capacity = 8;
        [SerializeField] private InventoryHand _preferredHand = InventoryHand.Right;

        private readonly List<InventoryItem> _items = new List<InventoryItem>();
        private IInventoryRigAdapter _rigAdapter;
        private bool _isBusy;

        public event Action<InventoryItem> OnItemAdded;
        public event Action<InventoryItem> OnItemRemoved;

        public IReadOnlyList<InventoryItem> Items => _items;
        public int Capacity => Mathf.Max(0, _capacity);
        public int RemainingSlots => Mathf.Max(0, Capacity - _items.Count);
        public bool HasFreeSlots => RemainingSlots > 0;

        private void Awake()
        {
            _rigAdapter = _rigAdapterComponent as IInventoryRigAdapter;
            if (_rigAdapter == null)
                Debug.LogError("Inventory rig adapter is missing or does not implement IInventoryRigAdapter.", this);
        }

        public bool HasItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
                return false;

            return _items.Exists(item => item && item.ItemId == itemId);
        }

        public bool TryGetHeldItem(InventoryHand hand, out InventoryItem item)
        {
            item = null;
            return _rigAdapter != null && _rigAdapter.TryGetHeldItem(hand, out item);
        }

        public bool TryStoreHeldItem(InventoryHand hand)
        {
            if (_isBusy || !HasFreeSlots || _rigAdapter == null ||
                !_rigAdapter.TryGetHeldItem(hand, out InventoryItem item) || !item || string.IsNullOrWhiteSpace(item.ItemId))
                return false;

            _isBusy = true;
            try
            {
                if (!_rigAdapter.TryRelease(hand))
                    return false;

                return StoreReleasedItem(item);
            }
            finally
            {
                _isBusy = false;
            }
        }

        public bool TryStoreItem(InventoryItem item)
        {
            if (_isBusy || !HasFreeSlots || _rigAdapter == null || !item || string.IsNullOrWhiteSpace(item.ItemId) || _items.Contains(item))
                return false;

            _isBusy = true;
            try
            {
                bool released = false;
                for (int i = 0; i < 2; i++)
                {
                    InventoryHand hand = i == 0 ? InventoryHand.Left : InventoryHand.Right;
                    if (_rigAdapter.TryGetHeldItem(hand, out InventoryItem heldItem) && heldItem == item)
                    {
                        released = _rigAdapter.TryRelease(hand);
                        break;
                    }
                }

                if (!released)
                    return false;

                return StoreReleasedItem(item);
            }
            finally
            {
                _isBusy = false;
            }
        }

        public bool TryRetrieveItem(InventoryItem item)
        {
            if (_isBusy || _rigAdapter == null || !item || !_items.Contains(item))
                return false;

            _isBusy = true;
            try
            {
                InventoryHand otherHand = _preferredHand == InventoryHand.Right
                    ? InventoryHand.Left
                    : InventoryHand.Right;

                InventoryHand? selectedHand = null;
                if (_rigAdapter.IsHandAvailable(_preferredHand))
                    selectedHand = _preferredHand;
                else if (_rigAdapter.IsHandAvailable(otherHand))
                    selectedHand = otherHand;

                if (!selectedHand.HasValue)
                    return false;

                item.gameObject.SetActive(true);
                if (!_rigAdapter.TryGrab(item, selectedHand.Value))
                {
                    item.gameObject.SetActive(false);
                    return false;
                }

                _items.Remove(item);
                OnItemRemoved?.Invoke(item);
                return true;
            }
            finally
            {
                _isBusy = false;
            }
        }

        private bool StoreReleasedItem(InventoryItem item)
        {
            if (!item || !HasFreeSlots || string.IsNullOrWhiteSpace(item.ItemId) || _items.Contains(item))
                return false;

            item.gameObject.SetActive(false);
            _items.Add(item);
            OnItemAdded?.Invoke(item);
            return true;
        }
    }
}
