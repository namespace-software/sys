using System;
using UnityEngine;

namespace _Core.UI.RadialMenu
{
    /// <summary>
    /// Data displayed by one radial menu entry.
    /// </summary>
    [Serializable]
    public sealed class RadialMenuItemData
    {
        [SerializeField] private string _id;
        [SerializeField] private string _title;
        [SerializeField] private Sprite _icon;

        public string Id => _id;
        public string Title => _title;
        public Sprite Icon => _icon;

        public RadialMenuItemData(string id, string title, Sprite icon = null)
        {
            _id = id;
            _title = title;
            _icon = icon;
        }
    }
}
