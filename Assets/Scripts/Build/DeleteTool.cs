using UnityEngine;

public class DeleteTool : MonoBehaviour
{
    public TileSelector selector;

    void Update()
    {
        if (ToolManager.Instance.currentTool != BuildTool.Delete)
            return;

        if (!Input.GetMouseButtonDown(0))
            return;

        Tile tile = selector.HoveredTile;
        if (tile == null || !tile.HasBuilding)
            return;

        Destroy(tile.building.gameObject);
        tile.building = null;
    }
}
