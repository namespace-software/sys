using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Core.UI.RadialMenu
{
    /// <summary>
    /// Visual representation of one radial menu sector.
    /// The view is positioned at the sector bisector; its content remains upright.
    /// </summary>
    public sealed class RadialMenuSectorView : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
    {
        [Header("Visuals")]
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private Image _selectionBackground;
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _selectedColor = new Color(0.35f, 0.75f, 1f, 1f);

        public RadialMenuItemData Data { get; private set; }

        private RadialMenu _menu;
        private int _index;

        public void Bind(RadialMenuItemData data, RadialMenu menu, int index, float centerAngle, float radius)
        {
            Data = data;
            _menu = menu;
            _index = index;

            float radians = centerAngle * Mathf.Deg2Rad;
            RectTransform rect = transform as RectTransform;
            if (rect)
            {
                rect.anchoredPosition = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)) * radius;
                rect.localRotation = Quaternion.identity;
            }

            if (_icon)
            {
                _icon.sprite = data != null ? data.Icon : null;
                _icon.enabled = _icon.sprite != null;
                _icon.raycastTarget = false;
            }

            if (_title)
            {
                _title.text = data != null ? data.Title : string.Empty;
                _title.raycastTarget = false;
            }

            SetSelected(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _menu?.SelectItem(_index);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _menu?.SelectItem(_index);
            _menu?.ConfirmSelection();
        }

        public void SetSelected(bool selected)
        {
            if (_selectionBackground)
                _selectionBackground.color = selected ? _selectedColor : _normalColor;
        }
    }
}