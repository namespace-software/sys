using UnityEngine;

namespace _Core.Inventory
{
    /// <summary>
    /// Marks a GameObject as an inventory item and provides inline or shared item data.
    /// </summary>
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

        public string ItemId => _definition ? _definition.ItemId : _itemId;
        public string DisplayName => _definition && !string.IsNullOrWhiteSpace(_definition.DisplayName)
            ? _definition.DisplayName
            : string.IsNullOrWhiteSpace(_displayName) ? gameObject.name : _displayName;
        public Sprite Icon => _definition ? _definition.Icon : _icon;
        public int MaxStackSize => _definition ? _definition.MaxStackSize : Mathf.Max(1, _maxStackSize);
        public int Amount => Mathf.Max(1, _amount);

        public void SetAmount(int amount)
        {
            _amount = Mathf.Max(1, amount);
        }
    }
}