using UnityEngine;
using UnityEngine.UI;

namespace _Core.UI.RadialMenu
{
    /// <summary>
    /// Places direct child RectTransforms evenly around a circle.
    /// Works like a built-in Unity LayoutGroup and updates when children change.
    /// </summary>
    [AddComponentMenu("Layout/Radial Layout Group")]
    public sealed class RadialLayoutGroup : LayoutGroup
    {
        [SerializeField, Min(0f)] private float _radius = 180f;
        [SerializeField, Min(0f)] private float _childWidth = 100f;
        [SerializeField, Min(0f)] private float _childHeight = 100f;
        [SerializeField] private float _startAngle;
        [SerializeField] private bool _clockwise = true;
        [SerializeField] private bool _rotateChildren;

        private DrivenRectTransformTracker _tracker;

        public float Radius
        {
            get => _radius;
            set { if (Mathf.Approximately(_radius, value)) return; _radius = Mathf.Max(0f, value); MarkLayoutDirty(); }
        }

        public float ChildWidth
        {
            get => _childWidth;
            set { if (Mathf.Approximately(_childWidth, value)) return; _childWidth = Mathf.Max(0f, value); MarkLayoutDirty(); }
        }

        public float ChildHeight
        {
            get => _childHeight;
            set { if (Mathf.Approximately(_childHeight, value)) return; _childHeight = Mathf.Max(0f, value); MarkLayoutDirty(); }
        }

        public float StartAngle
        {
            get => _startAngle;
            set { if (Mathf.Approximately(_startAngle, value)) return; _startAngle = value; MarkLayoutDirty(); }
        }

        public bool Clockwise
        {
            get => _clockwise;
            set { if (_clockwise == value) return; _clockwise = value; MarkLayoutDirty(); }
        }

        public bool RotateChildren
        {
            get => _rotateChildren;
            set { if (_rotateChildren == value) return; _rotateChildren = value; MarkLayoutDirty(); }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            MarkLayoutDirty();
        }

        protected override void OnDisable()
        {
            _tracker.Clear();
            base.OnDisable();
        }

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            float diameter = _radius * 2f;
            SetLayoutInputForAxis(diameter, diameter, -1f, 0);
        }

        public override void CalculateLayoutInputVertical()
        {
            float diameter = _radius * 2f;
            SetLayoutInputForAxis(diameter, diameter, -1f, 1);
        }

        public override void SetLayoutHorizontal()
        {
            _tracker.Clear();

            int childCount = rectTransform.childCount;
            int itemCount = 0;
            for (int i = 0; i < childCount; i++)
            {
                RectTransform child = rectTransform.GetChild(i) as RectTransform;
                if (child && !IsIgnored(child))
                    itemCount++;
            }

            if (itemCount == 0)
                return;

            int itemIndex = 0;
            float angleStep = 360f / itemCount;
            for (int i = 0; i < childCount; i++)
            {
                RectTransform child = rectTransform.GetChild(i) as RectTransform;
                if (!child || IsIgnored(child))
                    continue;

                float direction = _clockwise ? 1f : -1f;
                float angle = (_startAngle + angleStep * itemIndex * direction) * Mathf.Deg2Rad;
                Vector2 position = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * _radius;

                _tracker.Add(this, child,
                    DrivenTransformProperties.Anchors |
                    DrivenTransformProperties.AnchoredPosition |
                    DrivenTransformProperties.SizeDelta |
                    DrivenTransformProperties.Rotation);

                child.anchorMin = child.anchorMax = new Vector2(0.5f, 0.5f);
                child.pivot = new Vector2(0.5f, 0.5f);
                child.anchoredPosition = position;
                child.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _childWidth);
                child.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _childHeight);
                child.localRotation = _rotateChildren
                    ? Quaternion.Euler(0f, 0f, -angle)
                    : Quaternion.identity;

                itemIndex++;
            }
        }

        public override void SetLayoutVertical()
        {
        }

        protected override void OnTransformChildrenChanged()
        {
            base.OnTransformChildrenChanged();
            MarkLayoutDirty();
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            if (isActiveAndEnabled)
                MarkLayoutDirty();
        }

        protected override void OnValidate()
        {
            base.OnValidate();
            _radius = Mathf.Max(0f, _radius);
            _childWidth = Mathf.Max(0f, _childWidth);
            _childHeight = Mathf.Max(0f, _childHeight);
            MarkLayoutDirty();
        }

        private bool IsIgnored(RectTransform child)
        {
            LayoutElement element = child.GetComponent<LayoutElement>();
            return element && element.ignoreLayout;
        }

        private void MarkLayoutDirty()
        {
            if (isActiveAndEnabled && rectTransform)
                LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
        }
    }
}