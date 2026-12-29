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
    /// Displays and handles interaction for one radial-menu sector.
    /// Content placement is authored directly through the child RectTransforms in the Inspector.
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

        [Header("Initial State")]
        [SerializeField] private bool _initiallySelected;

        [Header("Events")]
        [SerializeField] private UnityEvent _onClick = new UnityEvent();
        [SerializeField] private UnityEvent _onPointerEnter = new UnityEvent();
        [SerializeField] private UnityEvent _onPointerExit = new UnityEvent();
        [SerializeField] private UnityEvent<bool> _onSelectionChanged = new UnityEvent<bool>();
        [SerializeField] private UnityEvent<string> _onTitleChanged = new UnityEvent<string>();
        [SerializeField] private RadialMenuSectorDataEvent _onDataBound = new RadialMenuSectorDataEvent();

        public string Title => _title ? _title.text : _initialTitle;
        public Sprite Icon => _icon ? _icon.sprite : _initialIcon;
        public RadialMenuItemData Data { get; private set; }
        public bool IsSelected { get; private set; }

        public UnityEvent OnClick => _onClick;
        public UnityEvent OnPointerEnterEvent => _onPointerEnter;
        public UnityEvent OnPointerExitEvent => _onPointerExit;
        public UnityEvent<bool> OnSelectionChanged => _onSelectionChanged;
        public UnityEvent<string> OnTitleChanged => _onTitleChanged;
        public RadialMenuSectorDataEvent OnDataBound => _onDataBound;

        private RadialMenu _menu;
        private int _index = -1;
        private bool _initialized;

        protected override void Awake()
        {
            base.Awake();

            if (!_initialized)
            {
                ApplyContent(_initialTitle, _initialIcon);
                IsSelected = _initiallySelected;
                _initialized = true;
            }

            // Apply the initial logical selection through Selectable's built-in transition.
            DoStateTransition(currentSelectionState, true);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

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

        public void SetSelected(bool selected)
        {
            if (IsSelected == selected)
                return;

            IsSelected = selected;

            // Keep Unity's current pointer/submit state; the override maps Normal to Selected.
            DoStateTransition(currentSelectionState, false);

            _onSelectionChanged?.Invoke(selected);
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);

            Debug.Log($"[RadialMenuSectorView] PointerEnter: {name}, Index={_index}, " +
                      $"Interactable={IsInteractable()}, Data={(Data == null ? "<null>" : $"'{Data.Title}'")}, " +
                      $"Menu={(_menu ? _menu.name : "<missing>")}, SelectedIndex={(_menu ? _menu.SelectedIndex : -999)}", this);

            if (!IsInteractable() || Data == null)
            {
                Debug.LogWarning($"[RadialMenuSectorView] PointerEnter ignored: {name}. " +
                                 $"Interactable={IsInteractable()}, DataNull={Data == null}", this);
                return;
            }

            _onPointerEnter?.Invoke();

            if (_menu)
                _menu.SelectItem(_index);
            else
                SetSelected(true);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            _onPointerExit?.Invoke();

            Debug.Log($"[RadialMenuSectorView] PointerExit: {name}, Index={_index}, " +
                      $"Data={(Data == null ? "<null>" : $"'{Data.Title}'")}, " +
                      $"Menu={(_menu ? _menu.name : "<missing>")}, SelectedIndex={(_menu ? _menu.SelectedIndex : -999)}", this);

            if (_menu)
            {
                if (_menu.SelectedIndex == _index)
                {
                    Debug.Log($"[RadialMenuSectorView] Clearing menu selection from sector {name} (index {_index}).", this);
                    _menu.ClearSelection();
                }
            }
            else
            {
                SetSelected(false);
            }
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

        private void ApplyContent(string title, Sprite icon)
        {
            if (_title)
            {
                _title.text = title ?? string.Empty;
                _title.raycastTarget = false;
            }

            if (_icon)
            {
                _icon.sprite = icon;
                _icon.enabled = icon != null;
                _icon.raycastTarget = false;
            }
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            // Preserve Unity's Disabled, Pressed and Highlighted states.
            // A logically selected sector uses the built-in Selected ColorBlock state
            // whenever Selectable would otherwise display its Normal state.
            if (IsSelected && state == SelectionState.Normal && IsInteractable())
                state = SelectionState.Selected;

            base.DoStateTransition(state, instant);
        }
    }
}