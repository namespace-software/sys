using UnityEngine;

namespace _Core.Inventory
{
    
    
    
    [CreateAssetMenu(menuName = "Inventory/Item Definition", fileName = "InventoryItemDefinition")]
    public sealed class InventoryItemDefinition : ScriptableObject
    {
        [SerializeField] private string _itemId;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;
        [SerializeField, Min(1)] private int _maxStackSize = 1;

        public string ItemId => _itemId;
        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
        public int MaxStackSize => Mathf.Max(1, _maxStackSize);
    }
}