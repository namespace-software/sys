using System;
using UnityEngine;

namespace _Core.UI.RadialMenu
{
    
    
    
    [Serializable]
    public sealed class RadialMenuItemData
    {
        [SerializeField] private string _title;
        [SerializeField] private Sprite _icon;

        public string Title => _title;
        public Sprite Icon => _icon;

        public RadialMenuItemData()
        {
        }

        public RadialMenuItemData(string title, Sprite icon = null)
        {
            _title = title;
            _icon = icon;
        }
    }
}