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
        [SerializeField, TextArea] private string _description;
        [SerializeField] private Sprite _icon;

        public string Id => _id;
        public string Title => _title;
        public string Description => _description;
        public Sprite Icon => _icon;

        public RadialMenuItemData(string id, string title, Sprite icon = null, string description = null)
        {
            _id = id;
            _title = title;
            _icon = icon;
            _description = description;
        }
    }
}
