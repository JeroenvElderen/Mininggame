using UnityEngine;

public class Tile : MonoBehaviour
{
    public int x;
    public int z;

    public GridManager grid;

    public Building building;
    public ItemEntity item;

    public bool HasBuilding => building != null;

    Renderer rend;
    Color baseColor;
    public Color selectedColor = Color.yellow;
    public Color hoverColor = Color.cyan;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    public void SetSelected(bool selected)
    {
        rend.material.color = selected ? selectedColor : baseColor;
    }

    public void SetHover(bool hover)
    {
        rend.material.color = hover ? hoverColor : baseColor;
    }
}
