using UnityEngine;

public class ConveyorVisual : MonoBehaviour
{
    public GameObject straight;
    public GameObject corner;
    public GameObject tJunction; // can be null for now
    public GameObject cross;     // can be null for now

    void SetActiveSafe(GameObject go, bool on)
    {
        if (go != null) go.SetActive(on);
    }

    void DisableAll()
    {
        SetActiveSafe(straight, false);
        SetActiveSafe(corner, false);
        SetActiveSafe(tJunction, false);
        SetActiveSafe(cross, false);
    }

    public void UpdateVisual(bool up, bool right, bool down, bool left)
    {
        DisableAll();

        int connections =
            (up ? 1 : 0) +
            (right ? 1 : 0) +
            (down ? 1 : 0) +
            (left ? 1 : 0);

        if (connections <= 1)
        {
            SetActiveSafe(straight, true);
            transform.localRotation = Quaternion.identity;
            return;
        }

        if (connections == 2 && ((up && down) || (left && right)))
        {
            SetActiveSafe(straight, true);
            transform.localRotation = up ? Quaternion.identity : Quaternion.Euler(0, 90, 0);
            return;
        }

        if (connections == 2)
        {
            SetActiveSafe(corner, true);

            if (up && right) transform.localRotation = Quaternion.Euler(0, 0, 0);
            else if (right && down) transform.localRotation = Quaternion.Euler(0, 90, 0);
            else if (down && left) transform.localRotation = Quaternion.Euler(0, 180, 0);
            else if (left && up) transform.localRotation = Quaternion.Euler(0, 270, 0);

            return;
        }

        if (connections == 3)
        {
            // If you haven't made a TJunctionVisual yet, fall back to straight (so it won't crash)
            if (tJunction == null)
            {
                SetActiveSafe(straight, true);
                transform.localRotation = Quaternion.identity;
                return;
            }

            SetActiveSafe(tJunction, true);

            if (!up) transform.localRotation = Quaternion.Euler(0, 180, 0);
            else if (!right) transform.localRotation = Quaternion.Euler(0, 270, 0);
            else if (!down) transform.localRotation = Quaternion.identity;
            else if (!left) transform.localRotation = Quaternion.Euler(0, 90, 0);

            return;
        }

        // connections == 4
        if (cross == null)
        {
            // fallback if you don't have CrossVisual yet
            SetActiveSafe(straight, true);
            transform.localRotation = Quaternion.identity;
            return;
        }

        SetActiveSafe(cross, true);
        transform.localRotation = Quaternion.identity;
    }
}
