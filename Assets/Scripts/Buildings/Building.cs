using UnityEngine;

public abstract class Building : MonoBehaviour
{
    public Tile tile;

    // Allow subclasses (Conveyor, etc.) to tick.
    // Default does nothing.
    public virtual void Tick() { }
}
