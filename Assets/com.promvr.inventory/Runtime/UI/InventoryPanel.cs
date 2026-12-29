using UnityEngine;

namespace _Core.Inventory.UI
{

    /// <summary>Controls the visibility of an inventory panel GameObject.</summary>
    public sealed class InventoryPanel : MonoBehaviour
    {
        [SerializeField] private GameObject _panelRoot;

        /// <summary>Activates the inventory panel.</summary>
        public void Open()
        {
            GetPanelRoot().SetActive(true);
        }

        /// <summary>Deactivates the inventory panel.</summary>
        public void Close()
        {
            GetPanelRoot().SetActive(false);
        }

        /// <summary>Toggles the active state of the inventory panel.</summary>
        public void Toggle()
        {
            GameObject panelRoot = GetPanelRoot();
            panelRoot.SetActive(!panelRoot.activeSelf);
        }

        private GameObject GetPanelRoot()
        {
            return _panelRoot ? _panelRoot : gameObject;
        }
    }
}
