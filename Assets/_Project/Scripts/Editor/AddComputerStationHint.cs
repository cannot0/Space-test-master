using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// 为 prop_computerStation_B 添加交互提示功能
/// </summary>
public class AddComputerStationHint
{
    [MenuItem("Tools/Add Computer Station Hint")]
    public static void AddHint()
    {
        // 查找 prop_computerStation_B
        GameObject computer = GameObject.Find("prop_computerStation_B");
        if (computer == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到 prop_computerStation_B！\n请确保场景中有该物体。", "确定");
            return;
        }

        // 检查是否已有该组件
        ComputerStationHint existing = computer.GetComponent<ComputerStationHint>();
        if (existing != null)
        {
            EditorUtility.DisplayDialog("提示", "prop_computerStation_B 已经有 ComputerStationHint 组件了。", "确定");
            return;
        }

        // 添加碰撞体（如果没有的话）
        BoxCollider col = computer.GetComponent<BoxCollider>();
        if (col == null)
        {
            col = computer.AddComponent<BoxCollider>();
            col.size = new Vector3(1.5f, 1.5f, 1.5f);
            col.center = new Vector3(0f, 0.5f, 0f);
            Debug.Log("[ComputerStationHint] 已添加 BoxCollider");
        }

        // 添加 ComputerStationHint 组件
        ComputerStationHint hint = computer.AddComponent<ComputerStationHint>();
        hint.promptText = "查看终端";

        // 标记场景已修改
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        Debug.Log("[ComputerStationHint] 已为 prop_computerStation_B 添加交互提示功能！");

        EditorUtility.DisplayDialog(
            "完成！",
            "已为 prop_computerStation_B 添加交互提示功能！\n\n" +
            "✓ ComputerStationHint 组件\n" +
            "✓ BoxCollider 碰撞体\n\n" +
            "玩家靠近后按 E 交互，显示开关顺序：A → C → B",
            "确定"
        );
    }
}
