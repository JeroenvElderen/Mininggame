using UnityEngine;

public class TileSelector : MonoBehaviour
{
    public Camera cam;

    public Tile HoveredTile { get; private set; }

    private Tile lastTile;

    private void Awake()
    {
        if (!cam)
            cam = Camera.main;
    }

    private void Update()
    {
        UpdateHover();
    }

    private void UpdateHover()
    {
        if (!cam) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 500f))
        {
            Tile tile = hit.collider.GetComponentInParent<Tile>();

            if (tile != lastTile)
            {
                if (lastTile != null)
                    lastTile.SetHover(false);

                if (tile != null)
                    tile.SetHover(true);

                lastTile = tile;
                HoveredTile = tile;
            }
        }
        else
        {
            if (lastTile != null)
                lastTile.SetHover(false);

            lastTile = null;
            HoveredTile = null;
        }
    }
}
