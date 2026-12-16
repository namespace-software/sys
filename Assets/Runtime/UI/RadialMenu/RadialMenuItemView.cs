using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Core.UI.RadialMenu
{
    /// <summary>
    /// Visual representation of one radial menu entry.
    /// </summary>
    public sealed class RadialMenuItemView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private Image _selectionBackground;
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _selectedColor = new Color(0.35f, 0.75f, 1f, 1f);

        public RadialMenuItemData Data { get; private set; }

        public void Bind(RadialMenuItemData data)
        {
            Data = data;

            if (_icon)
            {
                _icon.sprite = data != null ? data.Icon : null;
                _icon.enabled = _icon.sprite;
            }

            if (_title)
                _title.text = data != null ? data.Title : string.Empty;

            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            if (_selectionBackground)
                _selectionBackground.color = selected ? _selectedColor : _normalColor;
        }
    }
}
