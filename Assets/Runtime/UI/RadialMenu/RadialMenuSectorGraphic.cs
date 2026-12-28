using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Generates a ring-sector mesh and filters raycasts to its visible sector.
/// Can be configured in the Inspector or controlled at runtime through SetSector.
/// </summary>
[AddComponentMenu("UI/Radial Menu/Sector Graphic")]
[RequireComponent(typeof(RectTransform))]
public class RadialMenuSectorGraphic : MaskableGraphic, ICanvasRaycastFilter
{
    [Header("Geometry")]
    [SerializeField, Min(0f)] private float _innerRadius = 100f;
    [SerializeField, Min(0f)] private float _outerRadius = 250f;
    [SerializeField] private float _startAngle;
    [SerializeField, Range(0f, 360f)] private float _sweepAngle = 90f;
    [SerializeField] private bool _clockwise = true;

    [Header("Rendering")]
    [SerializeField, Min(0f)] private float _gap = 4f;
    [SerializeField, Min(1)] private int _segmentsPerCircle = 120;

    public float InnerRadius
    {
        get => _innerRadius;
        set { _innerRadius = Mathf.Max(0f, value); _outerRadius = Mathf.Max(_innerRadius, _outerRadius); SetVerticesDirty(); }
    }

    public float OuterRadius
    {
        get => _outerRadius;
        set { _outerRadius = Mathf.Max(_innerRadius, value); SetVerticesDirty(); }
    }

    public float StartAngle
    {
        get => _startAngle;
        set { _startAngle = value; SetVerticesDirty(); }
    }

    public float SweepAngle
    {
        get => _sweepAngle;
        set { _sweepAngle = Mathf.Clamp(value, 0f, 360f); SetVerticesDirty(); }
    }

    public float EndAngle
    {
        get => _startAngle + (_clockwise ? 1f : -1f) * _sweepAngle;
        set { _sweepAngle = Mathf.Clamp(_clockwise ? value - _startAngle : _startAngle - value, 0f, 360f); SetVerticesDirty(); }
    }

    public bool Clockwise
    {
        get => _clockwise;
        set { _clockwise = value; SetVerticesDirty(); }
    }

    public float Gap
    {
        get => _gap;
        set { _gap = Mathf.Max(0f, value); SetVerticesDirty(); }
    }

    public int SegmentsPerCircle
    {
        get => _segmentsPerCircle;
        set { _segmentsPerCircle = Mathf.Max(1, value); SetVerticesDirty(); }
    }

    /// <summary>
    /// Configures this graphic to represent a sector.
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
        _sweepAngle = Mathf.Clamp(sweepAngle, 0f, 360f);
        _clockwise = clockwise;
        _innerRadius = Mathf.Max(0f, innerRadius);
        _outerRadius = Mathf.Max(_innerRadius, outerRadius);
        _gap = Mathf.Max(0f, gap);
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        float innerRadius = Mathf.Max(0f, _innerRadius);
        float outerRadius = Mathf.Max(innerRadius, _outerRadius);

        if (outerRadius <= innerRadius)
            return;

        float innerPadding = GetGapAngle(innerRadius);
        float outerPadding = GetGapAngle(outerRadius);
        float innerSweep = _sweepAngle - innerPadding * 2f;
        float outerSweep = _sweepAngle - outerPadding * 2f;

        if (innerSweep <= 0f || outerSweep <= 0f)
            return;

        float direction = _clockwise ? 1f : -1f;
        float innerStartAngle = _startAngle + direction * innerPadding;
        float outerStartAngle = _startAngle + direction * outerPadding;
        int segments = Mathf.Max(1, Mathf.CeilToInt(
            Mathf.Max(innerSweep, outerSweep) / 360f * _segmentsPerCircle));

        Vector2 center = rectTransform.rect.center;
        Color32 vertexColor = color;

        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            float innerAngle = innerStartAngle + direction * innerSweep * t;
            float outerAngle = outerStartAngle + direction * outerSweep * t;

            Vector2 innerDirection = new Vector2(
                Mathf.Sin(innerAngle * Mathf.Deg2Rad),
                Mathf.Cos(innerAngle * Mathf.Deg2Rad));
            Vector2 outerDirection = new Vector2(
                Mathf.Sin(outerAngle * Mathf.Deg2Rad),
                Mathf.Cos(outerAngle * Mathf.Deg2Rad));

            vh.AddVert(center + innerDirection * innerRadius, vertexColor, Vector2.zero);
            vh.AddVert(center + outerDirection * outerRadius, vertexColor, Vector2.zero);
        }

        for (int i = 0; i < segments; i++)
        {
            int index = i * 2;
            vh.AddTriangle(index, index + 1, index + 2);
            vh.AddTriangle(index + 1, index + 3, index + 2);
        }
    }

    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, screenPoint, eventCamera, out Vector2 localPoint))
            return false;

        Vector2 direction = localPoint - rectTransform.rect.center;
        float distance = direction.magnitude;

        if (distance < _innerRadius || distance > _outerRadius)
            return false;

        float angle = Mathf.Repeat(Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg, 360f);
        float delta = _clockwise
            ? Mathf.Repeat(angle - _startAngle, 360f)
            : Mathf.Repeat(_startAngle - angle, 360f);

        float padding = GetGapAngle(distance);

        return delta >= padding && delta <= _sweepAngle - padding;
    }

    private float GetGapAngle(float radius)
    {
        if (radius <= 0f || _gap <= 0f)
            return 0f;

        float halfGap = Mathf.Min(_gap * 0.5f, radius);
        return Mathf.Asin(halfGap / radius) * Mathf.Rad2Deg;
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
        _sweepAngle = Mathf.Clamp(_sweepAngle, 0f, 360f);
        _gap = Mathf.Max(0f, _gap);
        _segmentsPerCircle = Mathf.Max(1, _segmentsPerCircle);
        SetVerticesDirty();
    }
#endif
}