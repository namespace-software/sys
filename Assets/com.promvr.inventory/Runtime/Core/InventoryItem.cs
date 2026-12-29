using UnityEngine;

namespace _Core.Inventory
{

    /// <summary>Describes an item that can be stored in an inventory.</summary>
    public sealed class InventoryItem : MonoBehaviour
    {
        [Header("Data Source")]
        [SerializeField] private InventoryItemDefinition _definition;

        [Header("Inline Data (used when Definition is empty)")]
        [SerializeField] private string _itemId;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;
        [SerializeField, Min(1)] private int _maxStackSize = 1;

        [Header("Pickup")]
        [SerializeField, Min(1)] private int _amount = 1;

        /// <summary>Gets the identifier used to group compatible items into stacks.</summary>
        public string ItemId => _definition ? _definition.ItemId : _itemId;
        /// <summary>Gets the display name, falling back to the GameObject name when no name is configured.</summary>
        public string DisplayName => _definition && !string.IsNullOrWhiteSpace(_definition.DisplayName)
            ? _definition.DisplayName
            : string.IsNullOrWhiteSpace(_displayName) ? gameObject.name : _displayName;
        /// <summary>Gets the icon used by inventory UI.</summary>
        public Sprite Icon => _definition ? _definition.Icon : _icon;
        /// <summary>Gets the maximum number of units allowed in one stack.</summary>
        public int MaxStackSize => _definition ? _definition.MaxStackSize : Mathf.Max(1, _maxStackSize);
        /// <summary>Gets the amount represented by this item, with a minimum value of one.</summary>
        public int Amount => Mathf.Max(1, _amount);

        /// <summary>Sets the number of units represented by this world item.</summary>
        /// <param name="amount">The requested amount. Values below one are clamped to one.</param>
        public void SetAmount(int amount)
        {
            _amount = Mathf.Max(1, amount);
        }
    }
}