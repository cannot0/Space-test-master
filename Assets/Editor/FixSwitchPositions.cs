using UnityEngine;
using UnityEditor;

/// <summary>
/// 修复开关位置的工具
/// </summary>
public class FixSwitchPositions
{
    [MenuItem("Tools/Fix Switch Positions to Power Room")]
    public static void FixPositions()
    {
        // 查找开关
        GameObject switchA = GameObject.Find("Switch_A");
        GameObject switchB = GameObject.Find("Switch_B");
        GameObject switchC = GameObject.Find("Switch_C");
        GameObject manager = GameObject.Find("PowerPuzzleManager");

        if (switchA == null || switchB == null || switchC == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到开关物体！请先运行 Task3 Auto Setup Power Room", "确定");
            return;
        }

        // 设置新的位置（基于电力区位置 x=21, z=-35）
        Vector3 newPosA = new Vector3(18, 4, -35);
        Vector3 newPosB = new Vector3(21, 4, -35);
        Vector3 newPosC = new Vector3(24, 4, -35);

        switchA.transform.position = newPosA;
        switchB.transform.position = newPosB;
        switchC.transform.position = newPosC;

        // 移动 PowerPuzzleManager
        if (manager != null)
        {
            manager.transform.position = new Vector3(21, 6, -35);
        }

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[Task3] ====== 开关位置已修复！======");
        Debug.Log($"[Task3] Switch_A: {newPosA}");
        Debug.Log($"[Task3] Switch_B: {newPosB}");
        Debug.Log($"[Task3] Switch_C: {newPosC}");
        Debug.Log("[Task3] 电力区位置: x≈21, z≈-35");

        EditorUtility.DisplayDialog(
            "位置已修复！",
            "开关位置已更新到电力区：\n\n" +
            $"Switch_A: {newPosA}\n" +
            $"Switch_B: {newPosB}\n" +
            $"Switch_C: {newPosC}\n\n" +
            "请在 Scene 视图中查看效果。\n" +
            "如果位置仍不对，请手动调整。",
            "确定"
        );
    }

    [MenuItem("Tools/Set Switch Custom Position")]
    public static void SetCustomPosition()
    {
        // 弹出窗口让用户输入位置
        // 这里简化为使用默认位置
        EditorUtility.DisplayDialog(
            "自定义位置",
            "请在 Scene 视图中手动选择开关，\n" +
            "然后在 Inspector 中修改 Position 值。\n\n" +
            "推荐位置（基于电力区）：\n" +
            "Switch_A: x=18, y=4, z=-35\n" +
            "Switch_B: x=21, y=4, z=-35\n" +
            "Switch_C: x=24, y=4, z=-35",
            "确定"
        );
    }
}
