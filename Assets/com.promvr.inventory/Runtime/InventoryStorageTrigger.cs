using UnityEngine;

namespace _Core.Inventory
{
    /// <summary>
    /// Stores InventoryItem objects that enter this trigger volume.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class InventoryStorageTrigger : MonoBehaviour
    {
        [SerializeField] private InventoryService _inventory;

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_inventory)
                return;

            InventoryItem item = other.GetComponentInParent<InventoryItem>();
            if (!item)
                return;

            _inventory.TryStoreWorldItem(item);
        }
    }
}
