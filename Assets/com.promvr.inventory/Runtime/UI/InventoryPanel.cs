using UnityEngine;

namespace _Core.Inventory.UI
{
    /// <summary>
    /// Controls a pre-placed inventory panel. Can be called from UnityEvents,
    /// for example from a chest trigger.
    /// </summary>
    public sealed class InventoryPanel : MonoBehaviour
    {
        [SerializeField] private GameObject _panelRoot;

        /// <summary>
        /// Shows the panel. Assign this method to a UnityEvent to open the inventory.
        /// </summary>
        public void Open()
        {
            GetPanelRoot().SetActive(true);
        }

        /// <summary>
        /// Hides the panel.
        /// </summary>
        public void Close()
        {
            GetPanelRoot().SetActive(false);
        }

        /// <summary>
        /// Toggles the panel visibility.
        /// </summary>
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
