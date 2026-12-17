using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Core.UI.RadialMenu
{
    [Serializable]
    public sealed class RadialMenuSectorDataEvent : UnityEvent<RadialMenuItemData> { }

    /// <summary>
    /// A pre-placed uGUI view representing one radial-menu item.
    /// </summary>
    [AddComponentMenu("UI/Radial Menu/Sector View")]
    [DisallowMultipleComponent]
    public sealed class RadialMenuSectorView : Selectable, IPointerClickHandler, ISubmitHandler
    {
        [Header("Content")]
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private string _initialTitle = "Sector";
        [SerializeField] private Sprite _initialIcon;

        [Header("Visuals")]
        [SerializeField] private Graphic _selectionBackground;
        [SerializeField] private Color _selectedColor = new Color(0.35f, 0.75f, 1f, 1f);
        [SerializeField] private Color _pressedColor = new Color(0.2f, 0.55f, 0.85f, 1f);
        [SerializeField] private Color _disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

        [Header("Initial State")]
        [SerializeField] private bool _initiallySelected;

        [Header("Events")]
        [SerializeField] private UnityEvent _onClick = new UnityEvent();
        [SerializeField] private UnityEvent _onPointerEnter = new UnityEvent();
        [SerializeField] private UnityEvent<bool> _onSelectionChanged = new UnityEvent<bool>();
        [SerializeField] private UnityEvent<string> _onTitleChanged = new UnityEvent<string>();
        [SerializeField] private RadialMenuSectorDataEvent _onDataBound = new RadialMenuSectorDataEvent();

        public string Title => _title ? _title.text : _initialTitle;
        public Sprite Icon => _icon ? _icon.sprite : _initialIcon;
        public RadialMenuItemData Data { get; private set; }
        public bool IsSelected { get; private set; }

        public UnityEvent OnClick => _onClick;
        public UnityEvent OnPointerEnterEvent => _onPointerEnter;
        public UnityEvent<bool> OnSelectionChanged => _onSelectionChanged;
        public UnityEvent<string> OnTitleChanged => _onTitleChanged;
        public RadialMenuSectorDataEvent OnDataBound => _onDataBound;

        private RadialMenu _menu;
        private int _index;
        private bool _initialized;
        private Color _baseGraphicColor = Color.white;

        protected override void Awake()
        {
            if (!_selectionBackground)
                _selectionBackground = targetGraphic;

            if (!targetGraphic && _selectionBackground)
                targetGraphic = _selectionBackground;

            if (_selectionBackground)
                _baseGraphicColor = _selectionBackground.color;

            base.Awake();

            if (!_initialized)
            {
                ApplyContent(_initialTitle, _initialIcon);
                IsSelected = _initiallySelected;
                _initialized = true;
            }

            DoStateTransition(currentSelectionState, true);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

            if (!_selectionBackground && targetGraphic)
                _selectionBackground = targetGraphic;

            if (!targetGraphic && _selectionBackground)
                targetGraphic = _selectionBackground;

            if (!Application.isPlaying)
                ApplyContent(_initialTitle, _initialIcon);
        }
#endif

        public void SetContent(string title, Sprite icon = null)
        {
            string previousTitle = Title;
            _initialTitle = title ?? string.Empty;
            _initialIcon = icon;
            ApplyContent(_initialTitle, _initialIcon);

            if (previousTitle != _initialTitle)
                _onTitleChanged?.Invoke(_initialTitle);
        }

        public void Bind(RadialMenuItemData data, RadialMenu menu, int index)
        {
            Data = data;
            _menu = menu;
            _index = index;

            if (data != null)
            {
                string previousTitle = Title;
                _initialTitle = data.Title ?? string.Empty;
                _initialIcon = data.Icon;
                ApplyContent(_initialTitle, _initialIcon);

                if (previousTitle != _initialTitle)
                    _onTitleChanged?.Invoke(_initialTitle);
            }

            _onDataBound?.Invoke(data);
            SetSelected(false);
        }

        public void Unbind()
        {
            Data = null;
            _menu = null;
            _index = -1;
            SetSelected(false);
        }

        private void ApplyContent(string title, Sprite icon)
        {
            if (_title)
                _title.text = title ?? string.Empty;

            if (_icon)
            {
                _icon.sprite = icon;
                _icon.enabled = icon != null;
                _icon.raycastTarget = false;
            }

            if (_title)
                _title.raycastTarget = false;
        }

        public void SetContentPosition(Vector2 position)
        {
            if (_icon)
                (_icon.transform as RectTransform).anchoredPosition = position + Vector2.up * 24f;

            if (_title)
                (_title.transform as RectTransform).anchoredPosition = position - Vector2.up * 24f;
        }

        public void SetSelected(bool selected)
        {
            if (IsSelected == selected)
                return;

            IsSelected = selected;
            DoStateTransition(currentSelectionState, false);
            _onSelectionChanged?.Invoke(selected);
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);

            if (!IsInteractable() || Data == null)
                return;

            _onPointerEnter?.Invoke();

            if (_menu)
                _menu.SelectItem(_index);
            else
                SetSelected(true);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);

            if (!_menu)
                SetSelected(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsInteractable() || Data == null ||
                eventData.button != PointerEventData.InputButton.Left)
                return;

            _onClick?.Invoke();

            if (_menu)
            {
                _menu.SelectItem(_index);
                _menu.ConfirmSelection();
            }
        }

        public void OnSubmit(BaseEventData eventData)
        {
            if (!IsInteractable() || Data == null)
                return;

            _onClick?.Invoke();

            if (_menu)
            {
                _menu.SelectItem(_index);
                _menu.ConfirmSelection();
            }
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            if (!_selectionBackground)
                return;

            Color targetColor = _baseGraphicColor;

            if (!IsInteractable())
                targetColor = _disabledColor;
            else if (state == SelectionState.Pressed)
                targetColor = _pressedColor;
            else if (IsSelected || state == SelectionState.Highlighted || state == SelectionState.Selected)
                targetColor = _selectedColor;

            if (instant || !gameObject.activeInHierarchy)
                _selectionBackground.color = targetColor;
            else
                _selectionBackground.CrossFadeColor(targetColor, colors.fadeDuration, true, true);
        }
    }
}
