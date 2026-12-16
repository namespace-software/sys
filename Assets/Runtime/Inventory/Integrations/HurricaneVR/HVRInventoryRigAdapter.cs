using HurricaneVR.Framework.Core;
using HurricaneVR.Framework.Core.Grabbers;
using HurricaneVR.Framework.Core.HandPoser;
using HurricaneVR.Framework.Shared;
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

            HVRPosableGrabPoint grabPoint = grabbable.GetGrabPoint(grabber, GrabpointFilter.Normal);

            if (grabPoint)
            {
                // Use the hand's normal Active input mode. Toggle would require an extra
                // activation to clear GrabToggleActive before the item can be released.
                grabber.Grab(grabbable, HVRGrabTrigger.Active, grabPoint);
            }
            else
            {
                // Items without authored grab points use HVR's dynamic/offset grab.
                // Move the item to the palm first so it does not remain at its stored world position.
                Transform itemTransform = grabbable.MainTransform;
                itemTransform.SetPositionAndRotation(grabber.Palm.position, grabber.transform.rotation);

                if (grabbable.Rigidbody)
                {
                    grabbable.Rigidbody.linearVelocity = Vector3.zero;
                    grabbable.Rigidbody.angularVelocity = Vector3.zero;
                }

                // Keep the hand's configured Active trigger. Temporarily switching it to
                // Toggle leaves GrabToggleActive set and makes the first release input
                // only clear the toggle instead of releasing the item.
                grabber.TryGrab(grabbable, true);
            }

            return grabber.GrabbedTarget == grabbable && grabbable.IsBeingHeld;
        }

        private HVRHandGrabber GetHand(InventoryHand hand)
        {
            return hand == InventoryHand.Left ? _leftHand : _rightHand;
        }
    }
}