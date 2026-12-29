using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Core.Inventory
{
    /// <summary>
    /// Stores item stacks and coordinates physical item retrieval through a rig adapter.
    /// </summary>
    public sealed class InventoryService : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour _rigAdapterComponent;
        [SerializeField, Min(0)] private int _capacity = 8;
        [SerializeField] private InventoryHand _preferredHand = InventoryHand.Right;

        private readonly List<InventoryStack> _stacks = new List<InventoryStack>();
        private IInventoryRigAdapter _rigAdapter;
        private bool _isBusy;

        public event Action<InventoryItem> OnItemAdded;
        public event Action<InventoryItem> OnItemRemoved;
        public event Action OnChanged;

        public IReadOnlyList<InventoryStack> Items => _stacks;
        public int Capacity => Mathf.Max(0, _capacity);
        public int RemainingSlots => Mathf.Max(0, Capacity - _stacks.Count);
        public bool HasFreeSlots => RemainingSlots > 0;

        private void Awake()
        {
            _rigAdapter = _rigAdapterComponent as IInventoryRigAdapter;
            if (_rigAdapter == null)
                Debug.LogError("Inventory rig adapter is missing or does not implement IInventoryRigAdapter.", this);
        }

        public bool HasItem(string itemId)
        {
            return !string.IsNullOrWhiteSpace(itemId) &&
                   _stacks.Exists(stack => stack != null && stack.Count > 0 && stack.ItemId == itemId);
        }

        public int GetItemCount(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
                return 0;

            int count = 0;
            foreach (InventoryStack stack in _stacks)
                if (stack != null && stack.ItemId == itemId)
                    count += stack.Count;

            return count;
        }

        public bool CanStoreItem(InventoryItem item)
        {
            if (!item || string.IsNullOrWhiteSpace(item.ItemId) || ContainsTemplate(item))
                return false;

            int remaining = item.Amount;
            foreach (InventoryStack stack in _stacks)
            {
                if (stack == null || stack.ItemId != item.ItemId)
                    continue;

                remaining -= Mathf.Min(remaining, stack.MaxStackSize - stack.Count);
                if (remaining <= 0)
                    return true;
            }

            int requiredSlots = Mathf.CeilToInt(remaining / (float)item.MaxStackSize);
            return _stacks.Count + requiredSlots <= Capacity;
        }

        public bool TryGetHeldItem(InventoryHand hand, out InventoryItem item)
        {
            item = null;
            return _rigAdapter != null && _rigAdapter.TryGetHeldItem(hand, out item);
        }

        public bool TryStoreHeldItem(InventoryHand hand)
        {
            if (_isBusy || _rigAdapter == null ||
                !_rigAdapter.TryGetHeldItem(hand, out InventoryItem item) || !CanStoreItem(item))
                return false;

            _isBusy = true;
            try
            {
                return _rigAdapter.TryRelease(hand) && StoreReleasedItem(item);
            }
            finally
            {
                _isBusy = false;
            }
        }

        public bool TryStoreItem(InventoryItem item)
        {
            if (_isBusy || _rigAdapter == null || !CanStoreItem(item))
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

                return released && StoreReleasedItem(item);
            }
            finally
            {
                _isBusy = false;
            }
        }

        /// <summary>
        /// Stores an item that has entered a storage area without requiring it to be held by the rig.
        /// </summary>
        public bool TryStoreWorldItem(InventoryItem item)
        {
            if (_isBusy || !CanStoreItem(item))
                return false;

            _isBusy = true;
            try
            {
                return StoreReleasedItem(item);
            }
            finally
            {
                _isBusy = false;
            }
        }

        public bool TryRetrieveItem(InventoryStack stack)
        {
            if (_isBusy || _rigAdapter == null || stack == null || !_stacks.Contains(stack) ||
                !stack.Item || stack.Count <= 0)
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

                InventoryItem source = stack.Item;
                bool mustInstantiate = stack.Count > 1 || IsTemplateUsedByAnotherStack(stack, source);
                InventoryItem retrievedItem = mustInstantiate
                    ? Instantiate(source, transform).GetComponent<InventoryItem>()
                    : source;

                if (!retrievedItem)
                    return false;

                retrievedItem.SetAmount(1);
                retrievedItem.gameObject.SetActive(true);

                if (!_rigAdapter.TryGrab(retrievedItem, selectedHand.Value))
                {
                    if (mustInstantiate)
                        Destroy(retrievedItem.gameObject);
                    else
                        retrievedItem.gameObject.SetActive(false);
                    return false;
                }

                stack.RemoveOne();
                if (stack.Count == 0)
                    _stacks.Remove(stack);

                OnItemRemoved?.Invoke(retrievedItem);
                OnChanged?.Invoke();
                return true;
            }
            finally
            {
                _isBusy = false;
            }
        }

        private bool StoreReleasedItem(InventoryItem item)
        {
            if (!item || !CanStoreItem(item))
                return false;

            int remaining = item.Amount;
            foreach (InventoryStack stack in _stacks)
            {
                if (remaining <= 0)
                    break;
                if (stack == null || stack.ItemId != item.ItemId)
                    continue;

                remaining -= stack.Add(remaining);
            }

            bool sourceUsedAsTemplate = false;
            while (remaining > 0)
            {
                int stackCount = Mathf.Min(remaining, item.MaxStackSize);
                _stacks.Add(new InventoryStack(item, stackCount));
                remaining -= stackCount;
                sourceUsedAsTemplate = true;
            }

            item.gameObject.SetActive(false);
            if (!sourceUsedAsTemplate)
                Destroy(item.gameObject);

            OnItemAdded?.Invoke(item);
            OnChanged?.Invoke();
            return true;
        }

        private bool ContainsTemplate(InventoryItem item)
        {
            return _stacks.Exists(stack => stack != null && stack.Item == item);
        }

        private bool IsTemplateUsedByAnotherStack(InventoryStack current, InventoryItem template)
        {
            foreach (InventoryStack stack in _stacks)
                if (stack != current && stack != null && stack.Item == template)
                    return true;

            return false;
        }
    }
}
