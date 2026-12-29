namespace _Core.Inventory
{

    /// <summary>
    /// Provides the hand and grabbing operations required by the inventory.
    /// Implement this interface to connect the inventory to a character rig.
    /// </summary>
    public interface IInventoryRigAdapter
    {
        /// <summary>Gets the inventory item currently held by the specified hand.</summary>
        /// <param name="hand">The hand to inspect.</param>
        /// <param name="item">Receives the held item, or <see langword="null"/> when no inventory item is held.</param>
        /// <returns><see langword="true"/> when the hand holds an inventory item.</returns>
        bool TryGetHeldItem(InventoryHand hand, out InventoryItem item);
        /// <summary>Checks whether the specified hand can grab an item.</summary>
        /// <param name="hand">The hand to check.</param>
        /// <returns><see langword="true"/> when the hand is available.</returns>
        bool IsHandAvailable(InventoryHand hand);
        /// <summary>Attempts to release the item held by the specified hand.</summary>
        /// <param name="hand">The hand that should release its item.</param>
        /// <returns><see langword="true"/> when the held item was released.</returns>
        bool TryRelease(InventoryHand hand);
        /// <summary>Attempts to grab an inventory item with the specified hand.</summary>
        /// <param name="item">The item to grab.</param>
        /// <param name="hand">The hand that should grab the item.</param>
        /// <returns><see langword="true"/> when the hand successfully grabbed the item.</returns>
        bool TryGrab(InventoryItem item, InventoryHand hand);
    }
}
