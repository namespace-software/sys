using UnityEngine;
using _Core.UI.RadialMenu;

namespace _Core.Inventory.Integrations
{

    [AddComponentMenu("PromVR/Inventory/Radial Menu Icon Position")]
    [DisallowMultipleComponent]
    /// <summary>Calculates and applies an icon position inside a preconfigured radial menu sector.</summary>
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

        /// <summary>Gets or sets the radial menu used to calculate the sector geometry.</summary>
        public RadialMenu RadialMenu
        {
            get => _radialMenu;
            set => _radialMenu = value;
        }

        /// <summary>Gets or sets the RectTransform whose position is calculated.</summary>
        public RectTransform IconRect
        {
            get => _iconRect;
            set => _iconRect = value;
        }

        /// <summary>Gets or sets the zero-based index of the sector containing the icon.</summary>
        public int SectorIndex
        {
            get => _sectorIndex;
            set => _sectorIndex = Mathf.Max(0, value);
        }

        /// <summary>Gets or sets the normalized radial position. Values outside zero to one are allowed.</summary>
        public float RadialPosition
        {
            get => _radialPosition;
            set => _radialPosition = value;
        }

        /// <summary>Gets or sets an additional angular offset in degrees.</summary>
        public float AngleOffset
        {
            get => _angleOffset;
            set => _angleOffset = value;
        }

        /// <summary>Calculates and applies the icon position using the configured menu and sector values.</summary>
        /// <returns><see langword="true"/> when a valid position was calculated and applied.</returns>
        public bool ApplyPosition()
        {
            if (!_radialMenu)
            {

                return false;
            }

            if (!_iconRect)
            {

                return false;
            }

            int count = _sectorCount > 0 ? _sectorCount : _radialMenu.SectorViews.Count;
            if (count <= 0 || _sectorIndex >= count)
            {

                return false;
            }

            RectTransform menuRect = _radialMenu.transform as RectTransform;
            Transform iconParent = _iconRect.parent;
            if (!menuRect || !iconParent)
            {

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
