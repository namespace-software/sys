using UnityEngine;
using _Core.UI.RadialMenu;

namespace _Core.Inventory.Integrations
{
    /// <summary>
    /// Positions an icon RectTransform at a radial offset inside a pre-created Radial Menu sector.
    /// </summary>
    [AddComponentMenu("PromVR/Inventory/Radial Menu Icon Position")]
    [DisallowMultipleComponent]
    public sealed class RadialMenuIconPosition : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RadialMenu _radialMenu;
        [SerializeField] private RectTransform _iconRect;

        [Header("Sector")]
        [SerializeField, Min(0)] private int _sectorIndex;
        [Tooltip("Zero uses the number of pre-created Sector Views on the Radial Menu.")]
        [SerializeField, Min(0)] private int _sectorCount;

        [Header("Position")]
        [Tooltip("0 = inner edge, 1 = outer edge. Values outside this range move the icon beyond the sector.")]
        [SerializeField] private float _radialPosition = 1.1f;
        [Tooltip("Additional angle offset in degrees. Positive values follow the menu's direction.")]
        [SerializeField] private float _angleOffset;

        public RadialMenu RadialMenu
        {
            get => _radialMenu;
            set => _radialMenu = value;
        }

        public RectTransform IconRect
        {
            get => _iconRect;
            set => _iconRect = value;
        }

        public int SectorIndex
        {
            get => _sectorIndex;
            set => _sectorIndex = Mathf.Max(0, value);
        }

        public float RadialPosition
        {
            get => _radialPosition;
            set => _radialPosition = value;
        }

        public float AngleOffset
        {
            get => _angleOffset;
            set => _angleOffset = value;
        }

        /// <summary>Calculates and applies the icon position using the current Radial Menu settings.</summary>
        public bool ApplyPosition()
        {
            if (!_radialMenu)
            {
                Debug.LogWarning("Radial Menu reference is not assigned.", this);
                return false;
            }

            if (!_iconRect)
            {
                Debug.LogWarning("Icon Rect reference is not assigned.", this);
                return false;
            }

            int count = _sectorCount > 0 ? _sectorCount : _radialMenu.SectorViews.Count;
            if (count <= 0 || _sectorIndex >= count)
            {
                Debug.LogWarning("Sector Count must be greater than zero and Sector Index must be within its range.", this);
                return false;
            }

            RectTransform menuRect = _radialMenu.transform as RectTransform;
            Transform iconParent = _iconRect.parent;
            if (!menuRect || !iconParent)
            {
                Debug.LogWarning("The Radial Menu and icon must have RectTransform parents.", this);
                return false;
            }

            float sectorAngle = _radialMenu.ArcAngle / count;
            float direction = _radialMenu.Clockwise ? 1f : -1f;
            float angle = _radialMenu.StartAngle +
                          direction * sectorAngle * (_sectorIndex + 0.5f) +
                          direction * _angleOffset;

            float radius = Mathf.LerpUnclamped(
                _radialMenu.InnerRadius,
                _radialMenu.OuterRadius,
                _radialPosition);

            // RadialMenuSectorGraphic uses 0 degrees at the top and rotates clockwise
            // when Clockwise is enabled.
            float radians = angle * Mathf.Deg2Rad;
            Vector2 directionVector = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
            Vector3 menuLocalPosition = menuRect.rect.center + directionVector * radius;
            Vector3 worldPosition = menuRect.TransformPoint(menuLocalPosition);
            Vector3 parentLocalPosition = iconParent.InverseTransformPoint(worldPosition);

            _iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            _iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            _iconRect.anchoredPosition = parentLocalPosition;
            return true;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            _sectorIndex = Mathf.Max(0, _sectorIndex);
            _sectorCount = Mathf.Max(0, _sectorCount);
        }
#endif
    }
}
