using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Size")]
    public int width = 20;
    public int height = 20;
    public float tileSize = 1f;

    [Header("Prefabs")]
    public GameObject groundTilePrefab;

    // Internal grid storage
    private Tile[,] tiles;

    // Public access for FactoryTick
    public IEnumerable<Tile> AllTiles
    {
        get
        {
            foreach (Tile tile in tiles)
                yield return tile;
        }
    }

    void Start()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        tiles = new Tile[width, height];

        float xOffset = (width * tileSize - tileSize) / 2f;
        float zOffset = (height * tileSize - tileSize) / 2f;

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 pos = new Vector3(
                    x * tileSize - xOffset,
                    0f,
                    z * tileSize - zOffset
                );

                GameObject tileObj = Instantiate(
                    groundTilePrefab,
                    pos,
                    Quaternion.identity,
                    transform
                );

                Tile tile = tileObj.GetComponent<Tile>();
                tile.x = x;
                tile.z = z;

                tiles[x, z] = tile;
            }
        }
    }

    // =========================
    // Tile Lookup Helpers
    // =========================

    public Tile GetTileAt(int x, int z)
    {
        if (x < 0 || z < 0 || x >= width || z >= height)
            return null;

        return tiles[x, z];
    }

    public Tile GetNeighbor(Tile tile, Vector3 direction)
    {
        int dx = Mathf.RoundToInt(direction.x);
        int dz = Mathf.RoundToInt(direction.z);

        return GetTileAt(tile.x + dx, tile.z + dz);
    }
}
