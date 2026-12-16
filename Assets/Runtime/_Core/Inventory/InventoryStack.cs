using System;
using UnityEngine;

namespace _Core.Inventory
{
    /// <summary>
    /// Runtime stack. Item is the inactive source object used to create physical instances.
    /// </summary>
    [Serializable]
    public sealed class InventoryStack
    {
        [SerializeField] private InventoryItem _item;
        [SerializeField, Min(1)] private int _count;

        public InventoryItem Item => _item;
        public int Count => _count;
        public int MaxStackSize => _item ? _item.MaxStackSize : 1;
        public string ItemId => _item ? _item.ItemId : string.Empty;
        public string DisplayName => _item ? _item.DisplayName : string.Empty;
        public Sprite Icon => _item ? _item.Icon : null;

        public InventoryStack(InventoryItem item, int count)
        {
            _item = item;
            _count = Mathf.Clamp(count, 1, item ? item.MaxStackSize : 1);
        }

        public int Add(int amount)
        {
            int accepted = Mathf.Min(Mathf.Max(0, amount), MaxStackSize - _count);
            _count += accepted;
            return accepted;
        }

        public void RemoveOne()
        {
            _count = Mathf.Max(0, _count - 1);
        }
    }
}