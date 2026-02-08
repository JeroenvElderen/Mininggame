using UnityEngine;

public class BuildMenuUI : MonoBehaviour
{
    public GameObject menuRoot;

    void Start()
    {
        CloseMenu();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            ToggleMenu();
        }
    }

    public void ToggleMenu()
    {
        if (menuRoot.activeSelf)
            CloseMenu();
        else
            OpenMenu();
    }

    public void OpenMenu()
    {
        menuRoot.SetActive(true);
        ToolManager.Instance.IsMenuOpen = true;
    }

    public void CloseMenu()
    {
        menuRoot.SetActive(false);
        ToolManager.Instance.IsMenuOpen = false;
    }
}
