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
    /// A reusable uGUI control representing one radial-menu sector.
    /// Supports Inspector defaults, standard Selectable interaction and UnityEvents.
    /// </summary>
    [AddComponentMenu("UI/Radial Menu/Sector View")]
    [DisallowMultipleComponent]
    public sealed class RadialMenuSectorView : Selectable, IPointerClickHandler,ISubmitHandler
    {
        [Header("Content")]
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private string _initialTitle = "Sector";
        [SerializeField, TextArea] private string _initialDescription;
        [SerializeField] private Sprite _initialIcon;

        [Header("Visuals")]
        [SerializeField] private Image _selectionBackground;
        [SerializeField] private Color _normalColor = Color.white;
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
        public string Description => _description ? _description.text : _initialDescription;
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

        protected override void Awake()
        {
            if (!_selectionBackground)
                _selectionBackground = targetGraphic as Image;

            if (!targetGraphic && _selectionBackground)
                targetGraphic = _selectionBackground;

            base.Awake();

            if (!_initialized)
            {
                SetContent(_initialTitle, _initialDescription, _initialIcon, false);
                IsSelected = _initiallySelected;
                _initialized = true;
            }

            DoStateTransition(currentSelectionState, true);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

            if (!_selectionBackground && targetGraphic is Image image)
                _selectionBackground = image;

            if (!targetGraphic && _selectionBackground)
                targetGraphic = _selectionBackground;

            if (!Application.isPlaying)
                ApplyContent(_initialTitle, _initialDescription, _initialIcon);
        }
#endif

        /// <summary>
        /// Sets the Inspector-configured content at runtime.
        /// </summary>
        public void SetContent(string title, string description = null, Sprite icon = null)
        {
            SetContent(title, description, icon, true);
        }

        private void SetContent(string title, string description, Sprite icon, bool notify)
        {
            string previousTitle = Title;
            _initialTitle = title ?? string.Empty;
            _initialDescription = description ?? string.Empty;
            _initialIcon = icon;

            ApplyContent(_initialTitle, _initialDescription, _initialIcon);

            if (notify && previousTitle != _initialTitle)
                _onTitleChanged?.Invoke(_initialTitle);
        }

        private void ApplyContent(string title, string description, Sprite icon)
        {
            if (_title)
                _title.text = title ?? string.Empty;

            if (_description)
            {
                _description.text = description ?? string.Empty;
                _description.gameObject.SetActive(!string.IsNullOrEmpty(description));
            }

            if (_icon)
            {
                _icon.sprite = icon;
                _icon.enabled = icon != null;
                _icon.raycastTarget = false;
            }

            if (_title)
                _title.raycastTarget = false;

            if (_description)
                _description.raycastTarget = false;
        }

        /// <summary>
        /// Binds a menu entry and positions this view at the sector bisector.
        /// </summary>
        public void Bind(RadialMenuItemData data, RadialMenu menu, int index, float centerAngle, float radius)
        {
            Data = data;
            _menu = menu;
            _index = index;

            if (data != null)
                SetContent(data.Title, data.Description, data.Icon, false);

            RectTransform rect = transform as RectTransform;
            if (rect)
            {
                float radians = centerAngle * Mathf.Deg2Rad;
                rect.anchoredPosition = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)) * radius;
                rect.localRotation = Quaternion.identity;
            }

            _onDataBound?.Invoke(data);
            SetSelected(false);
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

            if (!IsInteractable())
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

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsInteractable() || eventData.button != PointerEventData.InputButton.Left)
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
            if (!IsInteractable())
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

            Color targetColor = _normalColor;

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