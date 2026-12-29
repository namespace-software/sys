namespace _Core.Inventory
{
    
    
    
    public interface IInventoryRigAdapter
    {
        bool TryGetHeldItem(InventoryHand hand, out InventoryItem item);
        bool IsHandAvailable(InventoryHand hand);
        bool TryRelease(InventoryHand hand);
        bool TryGrab(InventoryItem item, InventoryHand hand);
    }
}
