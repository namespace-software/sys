using System;
using UnityEngine;

namespace _Core.Inventory
{

    [Serializable]
    /// <summary>Represents a stack of compatible inventory items.</summary>
    public sealed class InventoryStack
    {
        [SerializeField] private InventoryItem _item;
        [SerializeField, Min(1)] private int _count;

        /// <summary>Gets the world item used as the stack's item template.</summary>
        public InventoryItem Item => _item;
        /// <summary>Gets the number of units currently in the stack.</summary>
        public int Count => _count;
        /// <summary>Gets the maximum number of units this stack can contain.</summary>
        public int MaxStackSize => _item ? _item.MaxStackSize : 1;
        /// <summary>Gets the identifier shared by items in this stack.</summary>
        public string ItemId => _item ? _item.ItemId : string.Empty;
        /// <summary>Gets the display name of the stack's item.</summary>
        public string DisplayName => _item ? _item.DisplayName : string.Empty;
        /// <summary>Gets the icon of the stack's item.</summary>
        public Sprite Icon => _item ? _item.Icon : null;

        /// <summary>Creates a stack for the specified item and initial unit count.</summary>
        /// <param name="item">The item used as the stack template.</param>
        /// <param name="count">The initial count, clamped to the item's stack limit.</param>
        public InventoryStack(InventoryItem item, int count)
        {
            _item = item;
            _count = Mathf.Clamp(count, 1, item ? item.MaxStackSize : 1);
        }

        /// <summary>Adds as many units as the stack can currently accept.</summary>
        /// <param name="amount">The requested number of units.</param>
        /// <returns>The number of units actually added.</returns>
        public int Add(int amount)
        {
            int accepted = Mathf.Min(Mathf.Max(0, amount), MaxStackSize - _count);
            _count += accepted;
            return accepted;
        }

        /// <summary>Removes one unit from the stack, if it is not empty.</summary>
        public void RemoveOne()
        {
            _count = Mathf.Max(0, _count - 1);
        }
    }
}