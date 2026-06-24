using UnityEngine;
using UnityEditor;

/// <summary>
/// 查找玩家位置的工具
/// </summary>
public class FindPlayerPosition
{
    [MenuItem("Tools/Find Player Position")]
    public static void FindPlayer()
    {
        // 搜索所有物体
        GameObject[] allObjects = UnityEngine.Object.FindObjectsOfType<GameObject>();

        Debug.Log("========== 搜索玩家位置 ==========");

        foreach (GameObject obj in allObjects)
        {
            // 检查是否包含 Player
            if (obj.name.ToLower().Contains("player"))
            {
                Debug.Log($"找到物体: {obj.name}");
                Debug.Log($"  位置: {obj.transform.position}");
                Debug.Log($"  层级: {GetHierarchyPath(obj)}");
            }

            // 检查是否包含 Spawn
            if (obj.name.ToLower().Contains("spawn"))
            {
                Debug.Log($"找到出生点: {obj.name}");
                Debug.Log($"  位置: {obj.transform.position}");
            }
        }

        Debug.Log("==================================");
        Debug.Log("请在 Scene 视图中查看，或在 Hierarchy 中找到 Player 物体");
    }

    [MenuItem("Tools/Show Scene Bounds")]
    public static void ShowSceneBounds()
    {
        // 搜索所有渲染器来确定场景范围
        Renderer[] renderers = UnityEngine.Object.FindObjectsOfType<Renderer>();

        if (renderers.Length == 0)
        {
            Debug.Log("未找到任何渲染器");
            return;
        }

        Bounds bounds = renderers[0].bounds;
        foreach (Renderer r in renderers)
        {
            bounds.Encapsulate(r.bounds);
        }

        Debug.Log("========== 场景范围 ==========");
        Debug.Log($"最小角: {bounds.min}");
        Debug.Log($"最大角: {bounds.max}");
        Debug.Log($"中心: {bounds.center}");
        Debug.Log($"大小: {bounds.size}");
        Debug.Log("==============================");
        Debug.Log("建议开关位置应在场景范围内");
    }

    static string GetHierarchyPath(GameObject obj)
    {
        string path = obj.name;
        Transform parent = obj.transform.parent;
        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }
        return path;
    }
}
