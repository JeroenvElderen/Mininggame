using UnityEngine;

public class ToolManager : MonoBehaviour
{
    public static ToolManager Instance;

    public BuildTool currentTool = BuildTool.Conveyor;
    public bool IsMenuOpen;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // ===== UI-safe wrapper methods =====

    public void SelectConveyor()
    {
        SetTool(BuildTool.Conveyor);
    }

    public void SelectMiner()
    {
        SetTool(BuildTool.Miner);
    }

    public void SelectDelete()
    {
        SetTool(BuildTool.Delete);
    }

    // ===== Internal logic =====

    void SetTool(BuildTool tool)
    {
        currentTool = tool;
        Debug.Log("Tool selected: " + tool);
    }
}
