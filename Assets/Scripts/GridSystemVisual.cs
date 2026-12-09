using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using InputMouse = UnityEngine.InputSystem.Mouse;

[DisallowMultipleComponent]
[DefaultExecutionOrder(10000)]
public class GridSystemVisual : MonoBehaviour
{
    [SerializeField] private GridSystemComponent gridSystemComponent;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private Material gridMaterial;
    [SerializeField] private LayerMask groundLayerMask = 1 << 6;
    [SerializeField] private bool gridVisible = true;
    [SerializeField] private Color gridColor = Color.white;
    [SerializeField, Range(0f, 1f)] private float opacity = .18f;
    [SerializeField] private Color highlightColor = new Color(.4f, .85f, 1f);
    [SerializeField, Range(0f, 1f)] private float highlightOpacity = .65f;
    [SerializeField, Min(.001f)] private float lineWidth = .025f;
    [SerializeField, Range(.02f, .45f)] private float cornerLength = .18f;
    [SerializeField, Min(.001f)] private float surfaceOffset = .03f;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private GridSystem gridSystem;
    private Mesh gridMesh;
    private Mesh highlightMesh;
    private MeshRenderer gridRenderer;
    private MeshRenderer highlightRenderer;
    private Transform highlightTransform;
    private GameObject visualRoot;
    private MaterialPropertyBlock properties;

    private void Start()
    {
        if (gridSystemComponent == null || worldCamera == null || gridMaterial == null)
        {
            Debug.LogError("GridSystemVisual needs a grid, world camera and grid material.", this);
            enabled = false;
            return;
        }

        gridSystem = gridSystemComponent.GetGridSystem();
        properties = new MaterialPropertyBlock();
        // World-space geometry deliberately ignores the owner's transform, just like GridSystem.
        visualRoot = new GameObject("Grid Visuals (Runtime)");
        gridMesh = BuildMesh(false);
        highlightMesh = BuildMesh(true);
        gridRenderer = CreateRenderer("Grid Corners", gridMesh);
        highlightRenderer = CreateRenderer("Mouse Cell", highlightMesh);
        highlightTransform = highlightRenderer.transform;
        highlightRenderer.enabled = false;
        ApplyAppearance();
    }

    // Run after the camera brain so hover uses the camera's final rendered pose.
    private void LateUpdate()
    {
        if (gridRenderer == null) return;
        ApplyAppearance();
        highlightRenderer.enabled = false;
        InputMouse mouse = InputMouse.current;
        if (!gridVisible || mouse == null || !Application.isFocused) return;

        Vector2 pointer = mouse.position.ReadValue();
        if (!worldCamera.pixelRect.Contains(pointer)) return;
        Ray ray = worldCamera.ScreenPointToRay(pointer);
        if (!Physics.Raycast(ray, out RaycastHit hit, worldCamera.farClipPlane,
            groundLayerMask, QueryTriggerInteraction.Ignore)) return;

        GridPosition position = gridSystem.GetGridPosition(hit.point);
        if (!gridSystem.IsValidGridPosition(position)) return;
        highlightTransform.position = gridSystem.GetWorldPosition(position.x, position.z);
        highlightRenderer.enabled = true;
    }

    private void ApplyAppearance()
    {
        gridRenderer.enabled = gridVisible;
        Color color = gridColor;
        color.a *= opacity;
        properties.SetColor(BaseColor, color);
        gridRenderer.SetPropertyBlock(properties);
        color = highlightColor;
        color.a *= highlightOpacity;
        properties.SetColor(BaseColor, color);
        highlightRenderer.SetPropertyBlock(properties);
    }

    private MeshRenderer CreateRenderer(string objectName, Mesh mesh)
    {
        GameObject visual = new GameObject(objectName, typeof(MeshFilter), typeof(MeshRenderer));
        visual.layer = 2; // Ignore Raycast; no colliders are added either.
        visual.transform.SetParent(visualRoot.transform, false);
        visual.GetComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = visual.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = gridMaterial;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        return renderer;
    }

    private Mesh BuildMesh(bool highlight)
    {
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        int width = highlight ? 1 : gridSystem.GetWidth();
        int height = highlight ? 1 : gridSystem.GetHeight();
        float halfSize = gridSystem.GetCellSize() * .48f;
        float thickness = Mathf.Min(lineWidth, gridSystem.GetCellSize() * .1f);
        float length = highlight ? halfSize * 2f : gridSystem.GetCellSize() * cornerLength;

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 center = gridSystem.GetWorldPosition(x, z) + Vector3.up * surfaceOffset;
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        // A full outline only needs one horizontal and one vertical edge per corner pair.
                        if (!highlight || sx == -1)
                        {
                            float startX = sx < 0 ? -halfSize : halfSize - length;
                            float startZ = sz < 0 ? -halfSize : halfSize - thickness;
                            AddQuad(vertices, triangles, center, startX, startZ, length, thickness);
                        }
                        if (!highlight || sz == -1)
                        {
                            float startX = sx < 0 ? -halfSize : halfSize - thickness;
                            float startZ = sz < 0 ? -halfSize : halfSize - length;
                            AddQuad(vertices, triangles, center, startX, startZ, thickness, length);
                        }
                    }
                }
            }
        }

        Mesh mesh = new Mesh { name = highlight ? "Grid Hover Outline" : "Grid Corner Markers" };
        if (vertices.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void AddQuad(List<Vector3> vertices, List<int> triangles,
        Vector3 center, float x, float z, float width, float height)
    {
        int index = vertices.Count;
        vertices.Add(center + new Vector3(x, 0f, z));
        vertices.Add(center + new Vector3(x, 0f, z + height));
        vertices.Add(center + new Vector3(x + width, 0f, z + height));
        vertices.Add(center + new Vector3(x + width, 0f, z));
        triangles.Add(index); triangles.Add(index + 1); triangles.Add(index + 2);
        triangles.Add(index); triangles.Add(index + 2); triangles.Add(index + 3);
    }

    private void OnEnable()
    {
        if (visualRoot != null) visualRoot.SetActive(true);
    }

    private void OnDisable()
    {
        if (visualRoot != null) visualRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        if (visualRoot != null) Destroy(visualRoot);
        if (gridMesh != null) Destroy(gridMesh);
        if (highlightMesh != null) Destroy(highlightMesh);
    }
}
