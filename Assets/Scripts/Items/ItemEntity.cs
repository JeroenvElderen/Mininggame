using UnityEngine;

public class ItemEntity : MonoBehaviour
{
    public Tile currentTile;

    [Header("Movement")]
    public float progress;        // 0 → 1 along conveyor
    public float speed = 1f;      // tiles per second

    public void SetTile(Tile tile)
    {
        if (currentTile != null)
            currentTile.item = null;

        currentTile = tile;
        tile.item = this;

        progress = 0f;
        transform.position = tile.transform.position + Vector3.up * 0.25f;
    }
}
