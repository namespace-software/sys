
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class RadialMenuSectorGraphic : MaskableGraphic, ICanvasRaycastFilter
{
    [Header("Geometry")]
    [SerializeField, Min(0f)] private float _innerRadius = 100f;
    [SerializeField, Min(0f)] private float _outerRadius = 250f;

    [Header("Angles")]
    [SerializeField] private float _startAngle;
    [SerializeField] private float _endAngle = 90f;
    [SerializeField] private bool _clockwise = true;

    [Header("Appearance")]
    [SerializeField, Min(0f)] private float _gap = 4f;
    [SerializeField, Min(1)] private int _segmentsPerCircle = 120;

    /// <summary>
    /// Configures this graphic to represent one sector in a radial menu.
    /// Gap is measured in canvas units, not degrees.
    /// </summary>
    public void SetSector(
        float startAngle,
        float sweepAngle,
        bool clockwise,
        float innerRadius,
        float outerRadius,
        float gap)
    {
        _startAngle = startAngle;
        _endAngle = startAngle + (clockwise ? 1f : -1f) * Mathf.Clamp(sweepAngle, 0f, 360f);
        _clockwise = clockwise;
        _innerRadius = Mathf.Max(0f, innerRadius);
        _outerRadius = Mathf.Max(_innerRadius, outerRadius);
        _gap = Mathf.Max(0f, gap);

        SetVerticesDirty();
    }

    public float InnerRadius
    {
        get => _innerRadius;
        set
        {
            _innerRadius = Mathf.Max(0f, value);
            SetVerticesDirty();
        }
    }

    public float OuterRadius
    {
        get => _outerRadius;
        set
        {
            _outerRadius = Mathf.Max(0f, value);
            SetVerticesDirty();
        }
    }

    public float StartAngle
    {
        get => _startAngle;
        set
        {
            _startAngle = value;
            SetVerticesDirty();
        }
    }

    public float EndAngle
    {
        get => _endAngle;
        set
        {
            _endAngle = value;
            SetVerticesDirty();
        }
    }

    public bool Clockwise
    {
        get => _clockwise;
        set
        {
            _clockwise = value;
            SetVerticesDirty();
        }
    }

    public float Gap
    {
        get => _gap;
        set
        {
            _gap = Mathf.Max(0f, value);
            SetVerticesDirty();
        }
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        float innerRadius = Mathf.Max(0f, _innerRadius);
        float outerRadius = Mathf.Max(innerRadius, _outerRadius);

        if (outerRadius <= innerRadius)
            return;

        float angleRange = GetAngleRange();

        float innerPadding = GetGapAngle(innerRadius);
        float outerPadding = GetGapAngle(outerRadius);

        float sweepAngle = angleRange - innerPadding - outerPadding;

        if (sweepAngle <= 0f)
            return;

        float direction = _clockwise ? 1f : -1f;
        float startAngle = _startAngle + direction * innerPadding;

        int segments = Mathf.Max(
            1,
            Mathf.CeilToInt(
                sweepAngle / 360f * _segmentsPerCircle
            )
        );

        Vector2 center = rectTransform.rect.center;
        Color32 vertexColor = color;

        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            float angle = startAngle + direction * sweepAngle * t;

            Vector2 directionVector = new Vector2(
                Mathf.Sin(angle * Mathf.Deg2Rad),
                Mathf.Cos(angle * Mathf.Deg2Rad)
            );

            Vector2 innerPoint = center + directionVector * innerRadius;
            Vector2 outerPoint = center + directionVector * outerRadius;

            vh.AddVert(innerPoint, vertexColor, Vector2.zero);
            vh.AddVert(outerPoint, vertexColor, Vector2.zero);
        }

        for (int i = 0; i < segments; i++)
        {
            int index = i * 2;

            vh.AddTriangle(index, index + 1, index + 2);
            vh.AddTriangle(index + 1, index + 3, index + 2);
        }
    }

    public bool IsRaycastLocationValid(
        Vector2 screenPoint,
        Camera eventCamera)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform,
                screenPoint,
                eventCamera,
                out Vector2 localPoint))
        {
            return false;
        }

        Vector2 center = rectTransform.rect.center;
        Vector2 direction = localPoint - center;

        float distance = direction.magnitude;

        if (distance < _innerRadius || distance > _outerRadius)
            return false;

        float angle = Mathf.Repeat(
            Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg,
            360f
        );

        float angleRange = GetAngleRange();

        float delta = _clockwise
            ? Mathf.Repeat(angle - _startAngle, 360f)
            : Mathf.Repeat(_startAngle - angle, 360f);

        float startPadding = GetGapAngle(_innerRadius);
        float endPadding = GetGapAngle(_outerRadius);

        return delta >= startPadding &&
               delta <= angleRange - endPadding;
    }

    private float GetGapAngle(float radius)
    {
        if (radius <= 0f || _gap <= 0f)
            return 0f;

        float halfGap = Mathf.Min(_gap * 0.5f, radius);

        return Mathf.Asin(halfGap / radius) * Mathf.Rad2Deg;
    }

    private float GetAngleRange()
    {
        float difference = _clockwise
            ? _endAngle - _startAngle
            : _startAngle - _endAngle;

        if (Mathf.Abs(difference) >= 359.999f)
            return 360f;

        return Mathf.Repeat(difference, 360f);
    }

    protected override void OnRectTransformDimensionsChange()
    {
        base.OnRectTransformDimensionsChange();
        SetVerticesDirty();
    }

#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();

        _innerRadius = Mathf.Max(0f, _innerRadius);
        _outerRadius = Mathf.Max(_innerRadius, _outerRadius);
        _gap = Mathf.Max(0f, _gap);
        _segmentsPerCircle = Mathf.Max(1, _segmentsPerCircle);

        SetVerticesDirty();
    }
#endif
}
