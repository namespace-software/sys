using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace _Core.UI.RadialMenu
{
    [Serializable]
    public sealed class RadialMenuItemSelectedEvent : UnityEvent<RadialMenuItemData> { }

    /// <summary>
    /// Main radial menu control. Owns item data, sector generation and sector layout.
    /// </summary>
    [AddComponentMenu("UI/Radial Menu/Radial Menu")]
    [DisallowMultipleComponent]
    public sealed class RadialMenu : MonoBehaviour
    {
        private const string GeneratedContainerName = "__GeneratedSectors";

        [Header("References")]
        [SerializeField] private RectTransform _menuRect;
        [SerializeField] private RadialMenuSectorView _sectorPrefab;
        [SerializeField] private List<RadialMenuSectorView> _sectorViews = new List<RadialMenuSectorView>();

        [Header("Items")]
        [SerializeField] private List<RadialMenuItemData> _items = new List<RadialMenuItemData>();

        [Header("Sector Layout")]
        [SerializeField] private bool _autoGenerateSectors = true;
        [SerializeField] private float _startAngle;
        [SerializeField, Range(0f, 360f)] private float _arcAngle = 360f;
        [SerializeField] private bool _clockwise = true;
        [SerializeField, Min(0f)] private float _innerRadius = 100f;
        [SerializeField, Min(0f)] private float _outerRadius = 250f;
        [SerializeField, Min(0f)] private float _sectorGap = 4f;

        [Header("Behaviour")]
        [SerializeField] private bool _closeOnSelection = true;

        [Header("Events")]
        [SerializeField] private UnityEvent<int> _onSelectionChanged = new UnityEvent<int>();
        [SerializeField] private RadialMenuItemSelectedEvent _onItemSelected = new RadialMenuItemSelectedEvent();

        private readonly List<RadialMenuSectorView> _generatedSectorViews = new List<RadialMenuSectorView>();
        private Transform _generatedContainer;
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

        public float StartAngle
        {
            get => _startAngle;
            set { _startAngle = value; RefreshSectors(); }
        }

        public float ArcAngle
        {
            get => _arcAngle;
            set { _arcAngle = Mathf.Clamp(value, 0f, 360f); RefreshSectors(); }
        }

        public bool Clockwise
        {
            get => _clockwise;
            set { _clockwise = value; RefreshSectors(); }
        }

        public float InnerRadius
        {
            get => _innerRadius;
            set { _innerRadius = Mathf.Max(0f, value); _outerRadius = Mathf.Max(_innerRadius, _outerRadius); RefreshSectors(); }
        }

        public float OuterRadius
        {
            get => _outerRadius;
            set { _outerRadius = Mathf.Max(_innerRadius, value); RefreshSectors(); }
        }

        public float SectorGap
        {
            get => _sectorGap;
            set { _sectorGap = Mathf.Max(0f, value); RefreshSectors(); }
        }

        public UnityEvent<int> OnSelectionChanged => _onSelectionChanged;
        public RadialMenuItemSelectedEvent OnItemSelected => _onItemSelected;

        public event Action<int> SelectionChanged;
        public event Action<RadialMenuItemData> ItemSelected;

        private void Awake()
        {
            EnsureMenuRect();
            FindGeneratedContainer();
        }

        private void Start()
        {
            RefreshSectors();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_menuRect)
                _menuRect = transform as RectTransform;

            _arcAngle = Mathf.Clamp(_arcAngle, 0f, 360f);
            _innerRadius = Mathf.Max(0f, _innerRadius);
            _outerRadius = Mathf.Max(_innerRadius, _outerRadius);
            _sectorGap = Mathf.Max(0f, _sectorGap);
        }
#endif

        /// <summary>Replaces the item list and updates the sector views.</summary>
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

            ClearSelection();
            RefreshSectors();
        }

        /// <summary>Creates one sector view per item under the menu's generated-sector container.</summary>
        public void GenerateSectors()
        {
            EnsureMenuRect();

            if (!_menuRect)
            {
                Debug.LogError("RadialMenu requires a Menu Rect.", this);
                return;
            }

            if (!_sectorPrefab)
            {
                Debug.LogError("RadialMenu requires a Sector Prefab to generate sectors.", this);
                return;
            }

            ClearGeneratedSectors();
            _sectorViews.Clear();

            Transform container = GetOrCreateGeneratedContainer();

            for (int i = 0; i < _items.Count; i++)
            {
                RadialMenuSectorView sector = Instantiate(_sectorPrefab, container, false);
                sector.name = $"Sector_{i}";
                ConfigureSectorRect(sector.transform as RectTransform);
                _generatedSectorViews.Add(sector);
                _sectorViews.Add(sector);
            }

            BindSectorViews();
        }

        /// <summary>Removes only sectors owned by this menu's generated container.</summary>
        public void ClearGeneratedSectors()
        {
            FindGeneratedContainer();
            _generatedSectorViews.Clear();

            if (_generatedContainer)
            {
                for (int i = 0; i < _generatedContainer.childCount; i++)
                {
                    RadialMenuSectorView sector = _generatedContainer.GetChild(i).GetComponent<RadialMenuSectorView>();
                    if (sector)
                        _sectorViews.Remove(sector);
                }

                GameObject containerObject = _generatedContainer.gameObject;
                _generatedContainer = null;

                if (Application.isPlaying)
                    Destroy(containerObject);
                else
                    DestroyImmediate(containerObject);
            }
        }

        /// <summary>Rebinds data and reapplies geometry. Generates views when auto-generation is enabled.</summary>
        public void RefreshSectors()
        {
            if (_autoGenerateSectors && _sectorPrefab)
            {
                FindGeneratedContainer();
                int generatedCount = _generatedContainer ? _generatedContainer.childCount : 0;

                if (generatedCount != _items.Count || _sectorViews.Count != _items.Count)
                {
                    GenerateSectors();
                    return;
                }
            }
            else if (_autoGenerateSectors && !_sectorPrefab)
            {
                Debug.LogWarning("RadialMenu auto-generation is enabled, but Sector Prefab is not assigned. Using manually assigned sector views.", this);
            }

            BindSectorViews();
        }

        public RadialMenuItemData GetItem(int index)
        {
            return index >= 0 && index < _items.Count ? _items[index] : null;
        }

        public void Open()
        {
            EnsureMenuRect();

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
            if (IsOpen) Close();
            else Open();
        }

        public void SelectItem(int index)
        {
            if (index < 0 || index >= _items.Count || index >= _sectorViews.Count)
                return;

            SetSelectedIndex(index);
        }

        public void SelectItem(RadialMenuItemData item)
        {
            if (item != null)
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

        private void EnsureMenuRect()
        {
            if (!_menuRect)
                _menuRect = transform as RectTransform;
        }

        private void FindGeneratedContainer()
        {
            if (!_menuRect)
                return;

            Transform found = _menuRect.Find(GeneratedContainerName);
            if (found)
            {
                _generatedContainer = found;
                _generatedSectorViews.Clear();

                for (int i = 0; i < found.childCount; i++)
                {
                    RadialMenuSectorView sector = found.GetChild(i).GetComponent<RadialMenuSectorView>();
                    if (sector)
                        _generatedSectorViews.Add(sector);
                }
            }
        }

        private Transform GetOrCreateGeneratedContainer()
        {
            FindGeneratedContainer();
            if (_generatedContainer)
                return _generatedContainer;

            GameObject container = new GameObject(GeneratedContainerName, typeof(RectTransform));
            RectTransform rect = container.GetComponent<RectTransform>();
            rect.SetParent(_menuRect, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            _generatedContainer = rect;
            return _generatedContainer;
        }

        private void BindSectorViews()
        {
            int bindCount = Mathf.Min(_items.Count, _sectorViews.Count);

            for (int i = 0; i < _sectorViews.Count; i++)
            {
                RadialMenuSectorView sector = _sectorViews[i];
                if (!sector)
                    continue;

                if (i < bindCount)
                {
                    ConfigureSectorGeometry(sector, i, _items.Count);
                    sector.Bind(_items[i], this, i);
                }
                else
                {
                    sector.Unbind();
                }
            }

            if (_items.Count != _sectorViews.Count)
            {
                Debug.LogWarning(
                    $"RadialMenu has {_items.Count} items but {_sectorViews.Count} sector views. " +
                    "Assign one view per item or enable auto-generation and assign a Sector Prefab.",
                    this);
            }
        }

        private void ConfigureSectorGeometry(RadialMenuSectorView sector, int index, int count)
        {
            RadialMenuSectorGraphic graphic = sector.GetComponent<RadialMenuSectorGraphic>();
            if (!graphic)
            {
                Debug.LogWarning($"Sector view '{sector.name}' has no RadialMenuSectorGraphic component.", sector);
                return;
            }

            if (count <= 0)
                return;

            float sectorAngle = _arcAngle / count;
            float direction = _clockwise ? 1f : -1f;
            float sectorStartAngle = _startAngle + direction * sectorAngle * index;

            graphic.SetSector(sectorStartAngle, sectorAngle, _clockwise, _innerRadius, _outerRadius, _sectorGap);

            float middleAngle = sectorStartAngle + direction * sectorAngle * 0.5f;
            float middleRadius = (_innerRadius + _outerRadius) * 0.5f;
            Vector2 contentPosition = new Vector2(
                Mathf.Sin(middleAngle * Mathf.Deg2Rad),
                Mathf.Cos(middleAngle * Mathf.Deg2Rad)) * middleRadius;

            sector.SetContentPosition(contentPosition);
        }

        private static void ConfigureSectorRect(RectTransform rect)
        {
            if (!rect)
                return;

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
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