using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace _Core.UI.RadialMenu
{
    [Serializable]
    public sealed class RadialMenuItemSelectedEvent : UnityEvent<RadialMenuItemData> { }

    /// <summary>
    /// Reusable radial menu for selecting an entry by pointing from its center.
    /// Mouse input is handled internally; other input devices can call SetSelectionDirection.
    /// </summary>
    public sealed class RadialMenu : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform _menuRect;
        [SerializeField] private RectTransform _itemsContainer;
        [SerializeField] private RadialMenuItemView _itemPrefab;

        [Header("Layout")]
        [SerializeField, Min(0f)] private float _radius = 180f;
        [SerializeField] private float _startAngle;
        [SerializeField, Min(0f)] private float _deadZone = 25f;

        [Header("Input")]
        [SerializeField] private bool _confirmOnMouseClick = true;
        [SerializeField] private bool _closeOnSelection = true;
        [SerializeField] private bool _closeOnRightClick = true;

        [Header("Events")]
        [SerializeField] private UnityEvent<int> _onSelectionChanged;
        [SerializeField] private RadialMenuItemSelectedEvent _onItemSelected;

        private readonly List<RadialMenuItemData> _items = new List<RadialMenuItemData>();
        private readonly List<RadialMenuItemView> _views = new List<RadialMenuItemView>();
        private int _selectedIndex = -1;

        public int SelectedIndex => _selectedIndex;
        public RadialMenuItemData SelectedItem =>
            _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex] : null;

        public event Action<int> SelectionChanged;
        public event Action<RadialMenuItemData> ItemSelected;

        private void Awake()
        {
            if (!_menuRect)
                _menuRect = transform as RectTransform;

            if (_menuRect && _menuRect.gameObject == gameObject)
                _menuRect.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!isActiveAndEnabled || !_menuRect || !_menuRect.gameObject.activeInHierarchy)
                return;

            Camera eventCamera = GetEventCamera();
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _menuRect, Input.mousePosition, eventCamera, out Vector2 localPoint))
            {
                SetSelectionDirection(localPoint);
            }

            if (_closeOnRightClick && Input.GetMouseButtonDown(1))
            {
                Close();
                return;
            }

            if (_confirmOnMouseClick && Input.GetMouseButtonDown(0))
                ConfirmSelection();
        }

        /// <summary>
        /// Replaces the menu entries. Call before Open or while the menu is open.
        /// </summary>
        public void SetItems(IReadOnlyList<RadialMenuItemData> items)
        {
            _items.Clear();
            if (items != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i] != null)
                        _items.Add(items[i]);
                }
            }

            Rebuild();
            ClearSelection();
        }

        /// <summary>
        /// Shows the menu and clears the previous selection.
        /// </summary>
        public void Open()
        {
            if (!_menuRect)
                _menuRect = transform as RectTransform;

            if (!_menuRect)
            {
                Debug.LogError("RadialMenu requires a RectTransform.", this);
                return;
            }

            _menuRect.gameObject.SetActive(true);
            ClearSelection();
        }

        /// <summary>
        /// Hides the menu.
        /// </summary>
        public void Close()
        {
            if (_menuRect)
                _menuRect.gameObject.SetActive(false);
        }

        public void Toggle()
        {
            if (_menuRect && _menuRect.gameObject.activeSelf)
                Close();
            else
                Open();
        }

        /// <summary>
        /// Updates selection from a direction relative to the menu center.
        /// Use this from a gamepad stick or VR pointer adapter.
        /// </summary>
        public void SetSelectionDirection(Vector2 direction)
        {
            if (_items.Count == 0 || direction.sqrMagnitude <= _deadZone * _deadZone)
            {
                ClearSelection();
                return;
            }

            float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
            float sectorAngle = 360f / _items.Count;
            int index = Mathf.RoundToInt(Mathf.DeltaAngle(_startAngle, angle) / sectorAngle);
            index = (index % _items.Count + _items.Count) % _items.Count;
            SetSelectedIndex(index);
        }

        public void ConfirmSelection()
        {
            RadialMenuItemData item = SelectedItem;
            if (item == null)
                return;

            ItemSelected?.Invoke(item);
            _onItemSelected?.Invoke(item);

            if (_closeOnSelection)
                Close();
        }

        private void Rebuild()
        {
            if (!_itemsContainer || !_itemPrefab)
                return;

            for (int i = _itemsContainer.childCount - 1; i >= 0; i--)
                Destroy(_itemsContainer.GetChild(i).gameObject);

            _views.Clear();

            if (_items.Count == 0)
                return;

            float sectorAngle = 360f / _items.Count;
            for (int i = 0; i < _items.Count; i++)
            {
                RadialMenuItemView view = Instantiate(_itemPrefab, _itemsContainer);
                view.Bind(_items[i]);

                float angle = (_startAngle + sectorAngle * i) * Mathf.Deg2Rad;
                RectTransform rect = view.transform as RectTransform;
                if (rect)
                    rect.anchoredPosition = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * _radius;

                _views.Add(view);
            }
        }

        private void SetSelectedIndex(int index)
        {
            if (_selectedIndex == index)
                return;

            _selectedIndex = index;
            for (int i = 0; i < _views.Count; i++)
            {
                if (_views[i])
                    _views[i].SetSelected(i == _selectedIndex);
            }

            SelectionChanged?.Invoke(_selectedIndex);
            _onSelectionChanged?.Invoke(_selectedIndex);
        }

        private void ClearSelection()
        {
            if (_selectedIndex == -1)
                return;

            _selectedIndex = -1;
            for (int i = 0; i < _views.Count; i++)
            {
                if (_views[i])
                    _views[i].SetSelected(false);
            }

            SelectionChanged?.Invoke(-1);
            _onSelectionChanged?.Invoke(-1);
        }

        private Camera GetEventCamera()
        {
            Canvas canvas = _menuRect ? _menuRect.GetComponentInParent<Canvas>() : null;
            if (!canvas || canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                return null;

            return canvas.worldCamera;
        }
    }
}
