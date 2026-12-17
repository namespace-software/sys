using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Core.UI.RadialMenu
{
    [Serializable]
    public sealed class RadialMenuItemSelectedEvent : UnityEvent<RadialMenuItemData> { }

    /// <summary>
    /// Main radial menu UI control. Connects pre-placed sector views with item data.
    /// </summary>
    [AddComponentMenu("UI/Radial Menu/Radial Menu")]
    [DisallowMultipleComponent]
    public sealed class RadialMenu : Selectable
    {
        [Header("References")]
        [SerializeField] private RectTransform _menuRect;
        [SerializeField] private List<RadialMenuSectorView> _sectorViews = new List<RadialMenuSectorView>();

        [Header("Items")]
        [SerializeField] private List<RadialMenuItemData> _items = new List<RadialMenuItemData>();

        [Header("Behaviour")]
        [SerializeField] private bool _closeOnSelection = true;

        [Header("Events")]
        [SerializeField] private UnityEvent<int> _onSelectionChanged = new UnityEvent<int>();
        [SerializeField] private RadialMenuItemSelectedEvent _onItemSelected = new RadialMenuItemSelectedEvent();

        private int _selectedIndex = -1;

        public int SelectedIndex => _selectedIndex;
        public bool IsOpen => _menuRect && _menuRect.gameObject.activeSelf;
        public IReadOnlyList<RadialMenuItemData> Items => _items;
        public IReadOnlyList<RadialMenuSectorView> SectorViews => _sectorViews;
        public RadialMenuItemData SelectedItem =>
            _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex] : null;

        public bool CloseOnSelection
        {
            get => _closeOnSelection;
            set => _closeOnSelection = value;
        }

        public UnityEvent<int> OnSelectionChanged => _onSelectionChanged;
        public RadialMenuItemSelectedEvent OnItemSelected => _onItemSelected;

        public event Action<int> SelectionChanged;
        public event Action<RadialMenuItemData> ItemSelected;

        protected override void Awake()
        {
            base.Awake();

            if (!_menuRect)
                _menuRect = transform as RectTransform;

        }

        protected override void Start()
        {
            base.Start();
            RefreshSectors();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

            if (!_menuRect)
                _menuRect = transform as RectTransform;
        }
#endif

        /// <summary>
        /// Replaces the item list and updates the already assigned sector views.
        /// Does not instantiate, destroy or reposition UI objects.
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

            RefreshSectors();
            ClearSelection();
        }

        /// <summary>
        /// Rebinds the serialized item list to the sector views assigned in the Inspector.
        /// </summary>
        public void RefreshSectors()
        {
            int bindCount = Mathf.Min(_items.Count, _sectorViews.Count);

            for (int i = 0; i < _sectorViews.Count; i++)
            {
                RadialMenuSectorView sector = _sectorViews[i];
                if (!sector)
                    continue;

                if (i < bindCount)
                    sector.Bind(_items[i], this, i);
                else
                    sector.Unbind();
            }

            if (_items.Count != _sectorViews.Count)
            {
                Debug.LogWarning(
                    $"RadialMenu has {_items.Count} items but {_sectorViews.Count} sector views. " +
                    "Assign one pre-placed sector view per item in the Inspector.",
                    this);
            }
        }

        public RadialMenuItemData GetItem(int index)
        {
            return index >= 0 && index < _items.Count ? _items[index] : null;
        }

        public void Open()
        {
            if (!_menuRect)
            {
                Debug.LogError("RadialMenu requires a Menu Rect.", this);
                return;
            }

            _menuRect.gameObject.SetActive(true);
            ClearSelection();
        }

        public void Close()
        {
            if (_menuRect)
                _menuRect.gameObject.SetActive(false);
        }

        public void Toggle()
        {
            if (IsOpen)
                Close();
            else
                Open();
        }

        public void SelectItem(int index)
        {
            if (index < 0 || index >= _items.Count || index >= _sectorViews.Count)
                return;

            SetSelectedIndex(index);
        }

        public void SelectItem(RadialMenuItemData item)
        {
            if (item == null)
                return;

            SelectItem(_items.IndexOf(item));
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

        private void SetSelectedIndex(int index)
        {
            if (_selectedIndex == index)
                return;

            _selectedIndex = index;

            for (int i = 0; i < _sectorViews.Count; i++)
            {
                if (_sectorViews[i])
                    _sectorViews[i].SetSelected(i == _selectedIndex);
            }

            SelectionChanged?.Invoke(_selectedIndex);
            _onSelectionChanged?.Invoke(_selectedIndex);
        }

        private void ClearSelection()
        {
            if (_selectedIndex == -1)
                return;

            _selectedIndex = -1;

            for (int i = 0; i < _sectorViews.Count; i++)
            {
                if (_sectorViews[i])
                    _sectorViews[i].SetSelected(false);
            }

            SelectionChanged?.Invoke(-1);
            _onSelectionChanged?.Invoke(-1);
        }
    }
}
