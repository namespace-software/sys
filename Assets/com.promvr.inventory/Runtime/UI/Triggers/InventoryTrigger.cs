using UnityEngine;
using _Core.Inventory.UI;

/// <summary>Opens and closes an inventory panel when an object tagged Player enters or exits this trigger.</summary>
public class InventoryTrigger : MonoBehaviour
{
    [SerializeField] private InventoryPanel _inventoryPanel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            _inventoryPanel.Open();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            _inventoryPanel.Close();
    }
}