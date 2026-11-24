using UnityEngine;
using UnityEngine.InputSystem;

public class NewGridSystem : MonoBehaviour
{
    public GameObject objectToPlace;
    public float gridSize = 1f;
    public int gridWidth = 20;
    public int gridHeight = 20;
    public Vector2Int spawnCell = new Vector2Int(0, 0);
    public Vector2Int goalCell = new Vector2Int(19, 19);
    public LayerMask groundMask = ~0;   // set to your ground layer in the Inspector

    [Header("Visualization")]
    public bool showGizmos = true;
    public bool showCostHeatmap = true;
    public bool showDistanceLabels = true;
    public int maxVisualCost = 10;      // Cost value that maps to the strongest heat color

    private GameObject ghostObject;
    private GridData grid;
    public FlowField flowField;
    private Vector2Int hoveredCell;
    private bool hasValidHover;
    public string PlacementStatus { get; private set; } = "Move over the battlefield to place a tower.";

    private void Start()
    {
        grid = new GridData(gridWidth, gridHeight);
        flowField = new FlowField(grid);
        flowField.Rebuild(goalCell);
        CreateGhostObject();
    }

    private void Update()
    {
        UpdateGhostPosition();

        if (hasValidHover && Mouse.current.leftButton.wasPressedThisFrame)
            PlaceObject();
    }

    Vector2Int WorldToCell(Vector3 p) =>
        new Vector2Int(Mathf.RoundToInt(p.x / gridSize), Mathf.RoundToInt(p.z / gridSize));

    public Vector3 CellToWorld(Vector2Int c) =>
        new Vector3(c.x * gridSize, 0f, c.y * gridSize);

    public bool IsInBounds(Vector2Int cell) => grid != null && grid.InBounds(cell);

    void UpdateGhostPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        hasValidHover = false;
        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f, groundMask))
        {
            PlacementStatus = "Move over the battlefield to place a tower.";
            return;
        }

        Vector2Int cell = WorldToCell(hit.point);
        if (!grid.InBounds(cell))
        {
            PlacementStatus = "Outside the battlefield grid.";
            return;
        }

        hoveredCell = cell;
        hasValidHover = true;
        ghostObject.transform.position = CellToWorld(cell);

        bool blocked = grid.IsBlocked(cell) || cell == spawnCell || cell == goalCell;
        bool isBarricade = GameManager.Instance != null && GameManager.Instance.SelectedTowerType == TowerType.Barricade;
        PlacementStatus = blocked
            ? "Red: occupied, spawn, or headquarters cell."
            : isBarricade
                ? "Orange: valid barricade. Zombies will reroute around it."
                : "White: valid tower placement.";
        SetGhostColor(blocked ? Color.red : isBarricade ? new Color(0.8f, 0.35f, 0.08f, 0.55f) : new Color(1f, 1f, 1f, 0.5f));
    }

    void PlaceObject()
    {
        Vector2Int cell = hoveredCell;
        if (grid.IsBlocked(cell) || cell == spawnCell || cell == goalCell) return;
        if (GameManager.Instance == null || !GameManager.Instance.TrySpend(GameManager.Instance.SelectedTowerCost))
        {
            GameManager.Instance?.ShowHint("Not enough supplies.");
            return;
        }

        bool isBarricade = GameManager.Instance.SelectedTowerType == TowerType.Barricade;

        // Any blocking placement rebuilds the shared flow field. Every enemy reads
        // the new direction map on its next update, so it immediately reroutes.
        grid.SetCell(cell, isBarricade ? CellType.Barricade : CellType.Tower);
        flowField.Rebuild(goalCell);

        if (!flowField.IsReachable(spawnCell))
        {
            grid.SetCell(cell, CellType.Empty);
            flowField.Rebuild(goalCell);
            GameManager.Instance.Refund(GameManager.Instance.SelectedTowerCost);
            GameManager.Instance.ShowHint("That placement would block every route.");
            return;
        }

        if (isBarricade)
        {
            CreateBarricadeVisual(cell);
            GameManager.Instance.ShowHint("Barricade deployed. Enemy paths updated.");
        }
        else
        {
            GameObject tower = Instantiate(objectToPlace, CellToWorld(cell), Quaternion.identity);
            Tower placedTower = tower.AddComponent<Tower>();
            placedTower.Configure(GameManager.Instance.SelectedTowerType);
        }
    }

    private void CreateBarricadeVisual(Vector2Int cell)
    {
        GameObject barricade = new GameObject("Barricade");
        barricade.transform.position = CellToWorld(cell);

        for (int i = -1; i <= 1; i++)
        {
            GameObject plank = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plank.name = "Wooden Plank";
            plank.transform.SetParent(barricade.transform);
            plank.transform.localPosition = new Vector3(0f, 0.22f + (i + 1) * 0.25f, 0f);
            plank.transform.localRotation = Quaternion.Euler(0f, 0f, i * 5f);
            plank.transform.localScale = new Vector3(0.9f, 0.18f, 0.16f);
            plank.GetComponent<Renderer>().material.color = new Color(0.32f, 0.16f, 0.06f);
            Destroy(plank.GetComponent<Collider>());
        }
    }

    void CreateGhostObject()
    {
        if (ghostObject == null)
        {
            ghostObject = Instantiate(objectToPlace);
            ghostObject.GetComponent<Collider>().enabled = false; // Disable collider for the ghost object
        }

        Renderer[] renderers = ghostObject.GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            Material material = renderer.material;
            Color color = material.color;
            color.a = 0.5f; // Set alpha to 50% for transparency
            material.color = color;

            material.SetFloat("_Mode", 2); // Set rendering mode to transparent
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.DisableKeyword("_ALPHATEST_ON");
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = 3000;
        }
    }

    void SetGhostColor(Color color)
    {
        Renderer[] renderers = ghostObject.GetComponentsInChildren<Renderer>();

        foreach(Renderer renderer in renderers)
        {
            Material mat = renderer.material;
            mat.color = color;
        }
    }

    //Visualization for demonstrations purposes (Completely Generated)

    private void OnDrawGizmos()
    {
        if (!showGizmos || grid == null || flowField == null) return;

        for (int x = 0; x < grid.width; x++)
        {
            for (int y = 0; y < grid.height; y++)
            {
                var cell = new Vector2Int(x, y);
                Vector3 center = CellToWorld(cell) + Vector3.up * 0.05f;
                int cost = grid.GetCost(cell);

                // Cost heatmap tile
                if (showCostHeatmap && !grid.IsBlocked(cell) && cost > 1)
                {
                    float t = Mathf.Clamp01((float)(cost - 1) / Mathf.Max(1, maxVisualCost - 1));
                    // Transitions from soft amber (low-mid cost) to deep crimson (high cost)
                    Color heatColor = Color.Lerp(new Color(1f, 0.75f, 0.1f, 0.35f), new Color(0.85f, 0.15f, 0.1f, 0.65f), t);
                    Gizmos.color = heatColor;
                    Gizmos.DrawCube(center, new Vector3(gridSize * 0.92f, 0.01f, gridSize * 0.92f));
                }

                // Cell grid outlines
                if (cell == spawnCell)
                    Gizmos.color = Color.green;
                else if (cell == goalCell)
                    Gizmos.color = Color.blue;
                else if (grid.IsBlocked(cell))
                {
                    Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
                    Gizmos.DrawCube(center, new Vector3(gridSize * 0.92f, 0.01f, gridSize * 0.92f));
                    Gizmos.color = Color.red;
                }
                else if (cost > 1 && showCostHeatmap)
                {
                    float t = Mathf.Clamp01((float)(cost - 1) / Mathf.Max(1, maxVisualCost - 1));
                    Gizmos.color = Color.Lerp(new Color(1f, 0.75f, 0.1f, 0.8f), new Color(1f, 0.3f, 0.2f, 0.9f), t);
                }
                else
                {
                    Gizmos.color = new Color(1f, 1f, 1f, 0.15f);
                }

                Gizmos.DrawWireCube(center, new Vector3(gridSize, 0.01f, gridSize));

                // Flow arrows
                if (grid.IsBlocked(cell) || !flowField.IsReachable(cell)) continue;

                Vector2Int dir = flowField.GetDirection(cell);
                if (dir != Vector2Int.zero)
                {
                    Vector3 d = new Vector3(dir.x, 0f, dir.y) * gridSize * 0.35f;
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawLine(center - d, center + d);
                    Gizmos.DrawSphere(center + d, gridSize * 0.07f);   // dot marks the arrow head
                }

#if UNITY_EDITOR
                if (showDistanceLabels)
                {
                    int dist = flowField.GetDistance(cell);
                    string label = cost > 1 ? $"{dist}\n(c:{cost})" : dist.ToString();
                    UnityEditor.Handles.Label(center + Vector3.up * 0.12f, label);
                }
#endif
            }
        }
    }
}
