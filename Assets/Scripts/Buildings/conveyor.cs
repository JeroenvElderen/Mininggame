using UnityEngine;

public class Conveyor : Building
{
    // Direction this conveyor outputs to (grid-aligned)
    public Vector3 forward = Vector3.forward;

    // Visual handler (auto-found if not assigned)
    public ConveyorVisual visual;

    void Awake()
    {
        if (visual == null)
            visual = GetComponentInChildren<ConveyorVisual>();
    }

    public void SetDirection(Vector3 dir)
    {
        forward = dir;
        transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
    }

    // Called by FactoryTick
    public override void Tick()
    {
        if (tile == null || tile.item == null)
            return;

        int dx = Mathf.RoundToInt(forward.x);
        int dz = Mathf.RoundToInt(forward.z);

        Tile next = tile.grid.GetTile(tile.x + dx, tile.z + dz);
        if (next == null || next.item != null)
            return;

        next.item = tile.item;
        tile.item.currentTile = next;
        tile.item = null;
    }

    public void RefreshVisual(GridManager grid)
    {
        if (visual == null) return;

        bool up = grid.HasConveyor(tile, Vector3.forward);
        bool down = grid.HasConveyor(tile, Vector3.back);
        bool left = grid.HasConveyor(tile, Vector3.left);
        bool right = grid.HasConveyor(tile, Vector3.right);

        // UpdateVisual(up, right, down, left)
        visual.UpdateVisual(up, right, down, left);
    }

    public void MoveItem(ItemEntity item, GridManager grid, float deltaTime)
    {
        item.progress += item.speed * deltaTime;

        Vector3 start = tile.transform.position;
        Vector3 end = start + forward;

        item.transform.position = Vector3.Lerp(
            start,
            end,
            item.progress
        );

        if (item.progress >= 1f)
        {
            Tile next = grid.GetTileAt(
                tile.x + (int)forward.x,
                tile.z + (int)forward.z
            );

            if (next != null && !next.HasItem)
            {
                item.SetTile(next);
            }
            else
            {
                // Jam: stop at end
                item.progress = 1f;
            }
        }
    }

}
