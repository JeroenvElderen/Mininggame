using UnityEngine;

public class FactoryTick : MonoBehaviour
{
    public GridManager grid;

    void Update()
    {
        float dt = Time.deltaTime;

        foreach (Tile tile in grid.AllTiles)
        {
            if (tile.HasBuilding && tile.building is Conveyor conveyor)
            {
                if (tile.HasItem)
                {
                    conveyor.MoveItem(tile.item, grid, dt);
                }
            }
        }
    }
}
