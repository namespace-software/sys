using UnityEngine;

namespace _Core.Inventory.UI
{
    
    
    
    
    public sealed class InventoryPanel : MonoBehaviour
    {
        [SerializeField] private GameObject _panelRoot;

        
        
        
        public void Open()
        {
            GetPanelRoot().SetActive(true);
        }

        
        
        
        public void Close()
        {
            GetPanelRoot().SetActive(false);
        }

        
        
        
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
