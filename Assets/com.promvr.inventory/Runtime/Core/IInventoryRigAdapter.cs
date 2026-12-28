namespace _Core.Inventory
{
    /// <summary>
    /// Provides inventory with hand and grab operations without binding it to a VR framework.
    /// </summary>
    public interface IInventoryRigAdapter
    {
        bool TryGetHeldItem(InventoryHand hand, out InventoryItem item);
        bool IsHandAvailable(InventoryHand hand);
        bool TryRelease(InventoryHand hand);
        bool TryGrab(InventoryItem item, InventoryHand hand);
    }
}
