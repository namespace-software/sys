using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Core.Inventory
{

    /// <summary>Stores inventory stacks and coordinates item storage and retrieval.</summary>
    public sealed class InventoryService : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour _rigAdapterComponent;
        [SerializeField, Min(0)] private int _capacity = 8;
        [SerializeField] private InventoryHand _preferredHand = InventoryHand.Right;

        private readonly List<InventoryStack> _stacks = new List<InventoryStack>();
        private IInventoryRigAdapter _rigAdapter;
        private bool _isBusy;

        /// <summary>Raised after an item has been successfully stored.</summary>
        public event Action<InventoryItem> OnItemAdded;
        /// <summary>Raised after an item has been successfully retrieved from the inventory.</summary>
        public event Action<InventoryItem> OnItemRemoved;
        /// <summary>Raised whenever the inventory contents change.</summary>
        public event Action OnChanged;

        /// <summary>Gets the current inventory stacks in display order.</summary>
        public IReadOnlyList<InventoryStack> Items => _stacks;
        /// <summary>Gets the maximum number of stacks the inventory can contain.</summary>
        public int Capacity => Mathf.Max(0, _capacity);
        /// <summary>Gets the number of additional stacks that can be stored.</summary>
        public int RemainingSlots => Mathf.Max(0, Capacity - _stacks.Count);
        /// <summary>Gets whether at least one stack slot is available.</summary>
        public bool HasFreeSlots => RemainingSlots > 0;

        private void Awake()
        {
            _rigAdapter = _rigAdapterComponent as IInventoryRigAdapter;

        }

        /// <summary>Checks whether the inventory contains at least one unit with the specified item ID.</summary>
        /// <param name="itemId">The item identifier to search for.</param>
        /// <returns><see langword="true"/> when a matching non-empty stack exists.</returns>
        public bool HasItem(string itemId)
        {
            return !string.IsNullOrWhiteSpace(itemId) &&
                   _stacks.Exists(stack => stack != null && stack.Count > 0 && stack.ItemId == itemId);
        }

        /// <summary>Gets the total number of units with the specified item ID across all stacks.</summary>
        /// <param name="itemId">The item identifier to count.</param>
        /// <returns>The total number of matching units, or zero for an empty identifier.</returns>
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

        /// <summary>Checks whether the specified item and its full amount fit in the inventory.</summary>
        /// <param name="item">The item to validate.</param>
        /// <returns><see langword="true"/> when all units can be stored without exceeding capacity.</returns>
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

        /// <summary>Gets the inventory item currently held by the specified hand through the rig adapter.</summary>
        /// <param name="hand">The hand to inspect.</param>
        /// <param name="item">Receives the held item, or <see langword="null"/> when no item is available.</param>
        /// <returns><see langword="true"/> when the rig adapter reports an inventory item.</returns>
        public bool TryGetHeldItem(InventoryHand hand, out InventoryItem item)
        {
            item = null;
            return _rigAdapter != null && _rigAdapter.TryGetHeldItem(hand, out item);
        }

        /// <summary>Attempts to store the item currently held by the specified hand.</summary>
        /// <param name="hand">The hand whose held item should be stored.</param>
        /// <returns><see langword="true"/> when the item was released and stored.</returns>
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

        /// <summary>Attempts to store the specified item after locating and releasing the hand that holds it.</summary>
        /// <param name="item">The held item to store.</param>
        /// <returns><see langword="true"/> when the item was released and stored.</returns>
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

        /// <summary>Stores an item from a trigger, releasing it first when it is currently held by the rig.</summary>
        /// <param name="item">The item to store.</param>
        /// <returns><see langword="true"/> when the item was stored.</returns>
        public bool TryStoreWorldItem(InventoryItem item)
        {
            if (_isBusy || !CanStoreItem(item))
                return false;

            _isBusy = true;
            try
            {
                if (_rigAdapter != null)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        InventoryHand hand = i == 0 ? InventoryHand.Left : InventoryHand.Right;
                        if (!_rigAdapter.TryGetHeldItem(hand, out InventoryItem heldItem) || heldItem != item)
                            continue;

                        if (!_rigAdapter.TryRelease(hand))
                            return false;

                        break;
                    }
                }

                return StoreReleasedItem(item);
            }
            finally
            {
                _isBusy = false;
            }
        }

        /// <summary>Attempts to retrieve one unit from a stack into the preferred available hand.</summary>
        /// <param name="stack">The stack from which one unit should be retrieved.</param>
        /// <returns><see langword="true"/> when the item was successfully grabbed and removed from the stack.</returns>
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
