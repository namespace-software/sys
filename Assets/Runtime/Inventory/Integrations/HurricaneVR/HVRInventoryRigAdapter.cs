using HurricaneVR.Framework.Core;
using HurricaneVR.Framework.Core.Grabbers;
using UnityEngine;

namespace _Core.Inventory.Integrations.HurricaneVR
{
    /// <summary>
    /// Bridges the inventory core to Hurricane VR hand grabbers.
    /// Assign the left and right HVRHandGrabber references in the Inspector.
    /// </summary>
    public sealed class HVRInventoryRigAdapter : MonoBehaviour, IInventoryRigAdapter
    {
        [SerializeField] private HVRHandGrabber _leftHand;
        [SerializeField] private HVRHandGrabber _rightHand;

        public bool TryGetHeldItem(InventoryHand hand, out InventoryItem item)
        {
            item = null;
            HVRHandGrabber grabber = GetHand(hand);
            HVRGrabbable grabbable = grabber ? grabber.GrabbedTarget : null;
            if (!grabbable)
                return false;

            item = grabbable.GetComponent<InventoryItem>();
            if (!item)
                item = grabbable.GetComponentInParent<InventoryItem>();

            return item;
        }

        public bool IsHandAvailable(InventoryHand hand)
        {
            HVRHandGrabber grabber = GetHand(hand);
            return grabber && grabber.AllowGrabbing && !grabber.IsGrabbing;
        }

        public bool TryRelease(InventoryHand hand)
        {
            HVRHandGrabber grabber = GetHand(hand);
            if (!grabber || !grabber.GrabbedTarget)
                return false;

            grabber.ForceRelease();
            return !grabber.GrabbedTarget;
        }

        public bool TryGrab(InventoryItem item, InventoryHand hand)
        {
            HVRHandGrabber grabber = GetHand(hand);
            if (!grabber || !item)
                return false;

            HVRGrabbable grabbable = item.GetComponent<HVRGrabbable>();
            if (!grabbable)
                grabbable = item.GetComponentInChildren<HVRGrabbable>();

            if (!grabbable || !grabber.AllowGrabbing || grabber.IsGrabbing)
                return false;

            grabber.TryGrab(grabbable, true);

            // TryGrab can return true even when the grab is cancelled by an event handler.
            return grabber.GrabbedTarget == grabbable && grabbable.IsBeingHeld;
        }

        private HVRHandGrabber GetHand(InventoryHand hand)
        {
            return hand == InventoryHand.Left ? _leftHand : _rightHand;
        }
    }
}
