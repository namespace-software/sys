using UnityEngine;

namespace _Core.Inventory
{

    [CreateAssetMenu(menuName = "Inventory/Item Definition", fileName = "InventoryItemDefinition")]
    /// <summary>Stores reusable display and stacking data for inventory items.</summary>
    public sealed class InventoryItemDefinition : ScriptableObject
    {
        [SerializeField] private string _itemId;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;
        [SerializeField, Min(1)] private int _maxStackSize = 1;

        /// <summary>Gets the identifier used to match items and combine their stacks.</summary>
        public string ItemId => _itemId;
        /// <summary>Gets the display name assigned to items that use this definition.</summary>
        public string DisplayName => _displayName;
        /// <summary>Gets the icon assigned to items that use this definition.</summary>
        public Sprite Icon => _icon;
        /// <summary>Gets the maximum number of units allowed in one stack.</summary>
        public int MaxStackSize => Mathf.Max(1, _maxStackSize);
    }
}