using System;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(PolygonCollider2D))]
public class MagnetRadarView : MonoBehaviour
{
    private const int ArcSegments = 20;
    private static readonly int ColorProperty = Shader.PropertyToID("_Color");

    [SerializeField, Range(1f, 180f)] private float angle = 80f;
    [SerializeField, Min(0.05f)] private float range = 1.8f;
    [SerializeField, Min(0.001f)] private float lineWidth = 0.021f;
    [SerializeField] private Color radarColor = new Color(0.35f, 0.95f, 1f);
    [SerializeField] private LineRenderer outline;
    [SerializeField] private LineRenderer innerArc;

    private Mesh mesh;
    private MeshRenderer fill;
    private MaterialPropertyBlock tint;
    private Vector3 drawnScale;
    private bool redraw = true;

    private void OnEnable()
    {
        fill = GetComponent<MeshRenderer>();
        tint = new MaterialPropertyBlock();
        Draw();
        SetAppearance(!Application.IsPlaying(gameObject), 0.52f);
    }

    private void OnValidate()
    {
        redraw = true;
    }

    private void Update()
    {
        if (redraw || drawnScale != transform.lossyScale)
            Draw();
    }

    private void Draw()
    {
        drawnScale = transform.lossyScale;
        if (Mathf.Abs(drawnScale.x) < 0.0001f || Mathf.Abs(drawnScale.y) < 0.0001f)
            return;

        redraw = false;
        var points = new Vector2[ArcSegments + 2];
        var vertices = new Vector3[points.Length];
        var colors = new Color[points.Length];
        var indices = new int[ArcSegments * 3];
        var border = new Vector3[points.Length + 1];
        var inner = new Vector3[ArcSegments + 1];
        Array.Fill(colors, Color.white);

        for (int i = 0; i <= ArcSegments; i++)
        {
            float radians = Mathf.Lerp(-angle / 2f, angle / 2f, (float)i / ArcSegments) * Mathf.Deg2Rad;
            // Match world range even when the train has a scaled parent.
            points[i + 1] = new Vector2(Mathf.Sin(radians) / drawnScale.x,
                Mathf.Cos(radians) / drawnScale.y) * range;
            border[i + 1] = vertices[i + 1] = points[i + 1];
            inner[i] = vertices[i + 1] * 0.5f;
        }

        for (int i = 0; i < ArcSegments; i++)
        {
            indices[i * 3] = 0;
            indices[i * 3 + 1] = i + 1;
            indices[i * 3 + 2] = i + 2;
        }

        if (mesh == null)
        {
            mesh = new Mesh { name = "Magnet radar", hideFlags = HideFlags.HideAndDontSave };
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.colors = colors;
        mesh.triangles = indices;

        DrawLine(outline, border, lineWidth);
        DrawLine(innerArc, inner, lineWidth * 0.7f);
        GetComponent<PolygonCollider2D>().SetPath(0, points);
    }

    public void SetAppearance(bool visible, float opacity)
    {
        fill.enabled = visible;
        Color color = radarColor;
        color.a = opacity * 0.235f;
        tint.SetColor(ColorProperty, color);
        fill.SetPropertyBlock(tint);

        color.a = opacity * 0.88f;
        ShowLine(outline, visible, color);
        color.a *= 0.51f;
        ShowLine(innerArc, visible, color);
    }

    private static void DrawLine(LineRenderer line, Vector3[] points, float width)
    {
        if (line == null)
            return;
        line.positionCount = points.Length;
        line.SetPositions(points);
        line.widthMultiplier = width;
    }

    private static void ShowLine(LineRenderer line, bool visible, Color color)
    {
        if (line == null)
            return;
        line.enabled = visible;
        line.startColor = color;
        line.endColor = color;
    }

    private void OnDisable()
    {
        if (fill != null)
            SetAppearance(false, 0f);
        if (mesh == null)
            return;

        GetComponent<MeshFilter>().sharedMesh = null;
        if (Application.IsPlaying(gameObject))
            Destroy(mesh);
        else
            DestroyImmediate(mesh);
        mesh = null;
    }
}
