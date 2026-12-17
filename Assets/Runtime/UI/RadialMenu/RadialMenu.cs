using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace _Core.UI.RadialMenu
{
    [Serializable]
    public sealed class RadialMenuItemSelectedEvent : UnityEvent<RadialMenuItemData> { }

    /// <summary>
    /// Reusable radial menu controlled through Unity UI pointer events.
    /// Compatible with HVRUIPointer and other EventSystem-based UI pointers.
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

        [Header("Behaviour")]
        [SerializeField] private bool _closeOnSelection = true;

        [Header("Events")]
        [SerializeField] private UnityEvent<int> _onSelectionChanged;
        [SerializeField] private RadialMenuItemSelectedEvent _onItemSelected;

        private readonly List<RadialMenuItemData> _items = new List<RadialMenuItemData>();
        private readonly List<RadialMenuItemView> _views = new List<RadialMenuItemView>();
        private int _selectedIndex = -1;

        public int SelectedIndex => _selectedIndex;
        public bool IsOpen => _menuRect && _menuRect.gameObject.activeSelf;
        public bool CloseOnSelection
        {
            get => _closeOnSelection;
            set => _closeOnSelection = value;
        }
        public RadialMenuItemData SelectedItem =>
            _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex] : null;

        public event Action<int> SelectionChanged;
        public event Action<RadialMenuItemData> ItemSelected;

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
        /// Selects an entry. Called by RadialMenuItemView when a UI pointer hovers it.
        /// </summary>
        internal void SelectItem(int index)
        {
            if (index < 0 || index >= _items.Count)
                return;

            SetSelectedIndex(index);
        }

        /// <summary>
        /// Confirms the currently highlighted entry.
        /// </summary>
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
                view.Bind(_items[i], this, i);

                if (!_itemsContainer.GetComponent<RadialLayoutGroup>())
                {
                    float angle = (_startAngle + sectorAngle * i) * Mathf.Deg2Rad;
                    RectTransform rect = view.transform as RectTransform;
                    if (rect)
                        rect.anchoredPosition = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * _radius;
                }

                _views.Add(view);
            }

            if (_itemsContainer.GetComponent<RadialLayoutGroup>())
                LayoutRebuilder.ForceRebuildLayoutImmediate(_itemsContainer);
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
    }
}