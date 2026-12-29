using HurricaneVR.Framework.Core;
using HurricaneVR.Framework.Core.Grabbers;
using HurricaneVR.Framework.Core.HandPoser;
using HurricaneVR.Framework.Shared;
using UnityEngine;

namespace _Core.Inventory.Integrations.HurricaneVR
{

    /// <summary>Connects the inventory service to Hurricane VR hand grabbers.</summary>
    public sealed class HVRInventoryRigAdapter : MonoBehaviour, IInventoryRigAdapter
    {
        [SerializeField] private HVRHandGrabber _leftHand;
        [SerializeField] private HVRHandGrabber _rightHand;

        /// <inheritdoc/>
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

        /// <inheritdoc/>
        public bool IsHandAvailable(InventoryHand hand)
        {
            HVRHandGrabber grabber = GetHand(hand);
            return grabber && grabber.AllowGrabbing && !grabber.IsGrabbing;
        }

        /// <inheritdoc/>
        public bool TryRelease(InventoryHand hand)
        {
            HVRHandGrabber grabber = GetHand(hand);
            if (!grabber || !grabber.GrabbedTarget)
                return false;

            grabber.ForceRelease();
            return !grabber.GrabbedTarget;
        }

        /// <inheritdoc/>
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

                grabber.Grab(grabbable, HVRGrabTrigger.Toggle, grabPoint);
            }
            else
            {

                Transform itemTransform = grabbable.MainTransform;
                itemTransform.SetPositionAndRotation(grabber.Palm.position, grabber.transform.rotation);

                if (grabbable.Rigidbody)
                {
                    grabbable.Rigidbody.linearVelocity = Vector3.zero;
                    grabbable.Rigidbody.angularVelocity = Vector3.zero;
                }

                HVRGrabTrigger previousTrigger = grabber.GrabTrigger;
                grabber.GrabTrigger = HVRGrabTrigger.Toggle;

                try
                {
                    grabber.TryGrab(grabbable, true);
                }
                finally
                {
                    grabber.GrabTrigger = previousTrigger;
                }
            }

            return grabber.GrabbedTarget == grabbable && grabbable.IsBeingHeld;
        }

        private HVRHandGrabber GetHand(InventoryHand hand)
        {
            return hand == InventoryHand.Left ? _leftHand : _rightHand;
        }
    }
}