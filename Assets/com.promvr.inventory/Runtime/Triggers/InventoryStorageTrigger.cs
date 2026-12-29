using UnityEngine;

namespace _Core.Inventory
{

    [RequireComponent(typeof(Collider))]
    /// <summary>Stores inventory items when their colliders enter this trigger volume.</summary>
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

            if (_inventory.TryGetHeldItem(InventoryHand.Left, out InventoryItem leftItem) && leftItem == item)
            {
                _inventory.TryStoreHeldItem(InventoryHand.Left);
                return;
            }

            if (_inventory.TryGetHeldItem(InventoryHand.Right, out InventoryItem rightItem) && rightItem == item)
            {
                _inventory.TryStoreHeldItem(InventoryHand.Right);
                return;
            }

            _inventory.TryStoreWorldItem(item);
        }
    }
}
