using UnityEngine;

public class Miner : Building
{
    public ItemEntity itemPrefab;
    public float productionInterval = 1f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= productionInterval)
        {
            timer = 0f;
            TryProduce();
        }
    }

    private void TryProduce()
    {
        if (!tile) return;

        Tile outputTile = GetOutputTile();
        if (!outputTile) return;
        if (outputTile.item) return;

        ItemEntity item = Instantiate(itemPrefab);
        item.SetTile(outputTile);
    }

    private Tile GetOutputTile()
    {
        Vector3 dir = transform.forward;
        Vector3 nextPos = tile.transform.position + dir;

        Ray ray = new Ray(nextPos + Vector3.up, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 2f))
            return hit.collider.GetComponentInParent<Tile>();

        return null;
    }
}
