using UnityEngine;
using UnityEditor;

/// <summary>
/// 设置 Switch_A 位置的工具
/// </summary>
public class SetSwitchAPosition
{
    [MenuItem("Tools/Set Switch A to Correct Position")]
    public static void SetPosition()
    {
        GameObject switchA = GameObject.Find("Switch_A");

        if (switchA == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到 Switch_A！", "确定");
            return;
        }

        // 设置位置
        Vector3 newPosition = new Vector3(16.17f, 3.11f, 23.985f);
        switchA.transform.position = newPosition;

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log($"[Task3] Switch_A 位置已设置: {newPosition}");

        EditorUtility.DisplayDialog(
            "完成！",
            $"Switch_A 位置已设置为：\n\n" +
            $"X: 16.17\n" +
            $"Y: 3.11\n" +
            $"Z: 23.985\n\n" +
            "请在 Scene 视图中查看。",
            "确定"
        );
    }

    [MenuItem("Tools/Set All Switches Relative to A")]
    public static void SetAllSwitchesRelative()
    {
        GameObject switchA = GameObject.Find("Switch_A");
        GameObject switchB = GameObject.Find("Switch_B");
        GameObject switchC = GameObject.Find("Switch_C");

        if (switchA == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到 Switch_A！", "确定");
            return;
        }

        // 设置 Switch_A 位置
        Vector3 posA = new Vector3(16.17f, 3.11f, 23.985f);
        switchA.transform.position = posA;

        // 设置 Switch_B 位置（A 右边 3 个单位）
        if (switchB != null)
        {
            Vector3 posB = posA + Vector3.right * 3;
            switchB.transform.position = posB;
            Debug.Log($"[Task3] Switch_B 位置已设置: {posB}");
        }

        // 设置 Switch_C 位置（A 右边 6 个单位）
        if (switchC != null)
        {
            Vector3 posC = posA + Vector3.right * 6;
            switchC.transform.position = posC;
            Debug.Log($"[Task3] Switch_C 位置已设置: {posC}");
        }

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log($"[Task3] 所有开关位置已设置！");

        EditorUtility.DisplayDialog(
            "完成！",
            $"所有开关位置已设置：\n\n" +
            $"Switch_A: (16.17, 3.11, 23.985)\n" +
            $"Switch_B: ({16.17 + 3}, 3.11, 23.985)\n" +
            $"Switch_C: ({16.17 + 6}, 3.11, 23.985)\n\n" +
            "请在 Scene 视图中查看。",
            "确定"
        );
    }
}
