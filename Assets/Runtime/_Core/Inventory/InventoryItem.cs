using UnityEngine;

namespace _Core.Inventory
{
    /// <summary>
    /// Marks a GameObject as an item that can be stored in the runtime inventory.
    /// </summary>
    public sealed class InventoryItem : MonoBehaviour
    {
        [SerializeField] private string _itemId;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;

        public string ItemId => _itemId;
        public string DisplayName => string.IsNullOrWhiteSpace(_displayName) ? gameObject.name : _displayName;
        public Sprite Icon => _icon;
    }
}
