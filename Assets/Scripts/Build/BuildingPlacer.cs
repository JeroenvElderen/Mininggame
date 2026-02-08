using UnityEngine;

public class BuildingPlacer : MonoBehaviour
{
    [Header("References")]
    public GridManager grid;
    public GameObject conveyorPrefab;

    Tile pressTile;
    Tile lastTile;

    void Update()
    {
        if (ToolManager.Instance.IsMenuOpen)
            return;

        if (ToolManager.Instance.currentTool != BuildTool.Conveyor)
            return;

        // Mouse down
        if (Input.GetMouseButtonDown(0))
        {
            pressTile = GetTileUnderMouse();
            lastTile = pressTile;
        }

        // Drag
        if (Input.GetMouseButton(0))
        {
            Tile current = GetTileUnderMouse();
            if (current != null && current != lastTile)
            {
                PlaceStep(lastTile, current);
                lastTile = current;
            }
        }

        // Mouse up
        if (Input.GetMouseButtonUp(0))
        {
            if (pressTile != null && pressTile == lastTile)
                PlaceSingle(pressTile);

            pressTile = null;
            lastTile = null;
        }
    }

    // =========================
    // Placement
    // =========================

    void PlaceStep(Tile from, Tile to)
    {
        if (to == null || to.HasBuilding)
            return;

        Vector3 dir = GetDirection(from, to);
        SpawnConveyor(to, dir);

        RefreshNeighbors(to);
        RefreshNeighbors(from);
    }

    void PlaceSingle(Tile tile)
    {
        if (tile == null || tile.HasBuilding)
            return;

        SpawnConveyor(tile, Vector3.forward);
        RefreshNeighbors(tile);
    }

    void SpawnConveyor(Tile tile, Vector3 dir)
    {
        Vector3 pos = tile.transform.position + Vector3.up * 0.5f;

        GameObject obj = Instantiate(conveyorPrefab, pos, Quaternion.LookRotation(dir));
        Conveyor conveyor = obj.GetComponent<Conveyor>();

        conveyor.tile = tile;
        conveyor.SetDirection(dir);
        tile.building = conveyor;

        conveyor.RefreshVisual(grid);
    }

    // =========================
    // Helpers
    // =========================

    Vector3 GetDirection(Tile from, Tile to)
    {
        int dx = to.x - from.x;
        int dz = to.z - from.z;

        if (Mathf.Abs(dx) > Mathf.Abs(dz))
            return dx > 0 ? Vector3.right : Vector3.left;
        else
            return dz > 0 ? Vector3.forward : Vector3.back;
    }

    void RefreshNeighbors(Tile tile)
    {
        TryRefresh(tile.x + 1, tile.z);
        TryRefresh(tile.x - 1, tile.z);
        TryRefresh(tile.x, tile.z + 1);
        TryRefresh(tile.x, tile.z - 1);
    }

    void TryRefresh(int x, int z)
    {
        Tile t = grid.GetTile(x, z);
        if (t != null && t.building is Conveyor c)
            c.RefreshVisual(grid);
    }

    Tile GetTileUnderMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            return hit.collider.GetComponent<Tile>();

        return null;
    }
}
