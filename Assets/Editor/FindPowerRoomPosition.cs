using UnityEngine;
using UnityEditor;

/// <summary>
/// 查找电力区位置的工具
/// </summary>
public class FindPowerRoomPosition
{
    [MenuItem("Tools/Find Power Room Position")]
    public static void FindPowerRoom()
    {
        Debug.Log("========== 搜索电力区位置 ==========");

        // 搜索所有物体
        GameObject[] allObjects = UnityEngine.Object.FindObjectsOfType<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            string nameLower = obj.name.ToLower();

            // 搜索电力相关物体
            if (nameLower.Contains("power") ||
                nameLower.Contains("generator") ||
                nameLower.Contains("electric") ||
                nameLower.Contains("console"))
            {
                Debug.Log($"找到电力相关物体: {obj.name}");
                Debug.Log($"  位置: {obj.transform.position}");
                Debug.Log($"  层级: {GetHierarchyPath(obj)}");
                Debug.Log("");
            }
        }

        Debug.Log("==================================");
        Debug.Log("请在 Scene 视图中找到电力区的位置");
        Debug.Log("然后告诉我坐标，我帮您重新设置开关位置");
    }

    [MenuItem("Tools/Create Power Room Markers")]
    public static void CreatePowerRoomMarkers()
    {
        // 删除旧的标记
        GameObject oldMarkers = GameObject.Find("PowerRoom_Markers");
        if (oldMarkers != null)
        {
            Object.DestroyImmediate(oldMarkers);
        }

        // 创建标记父物体
        GameObject markers = new GameObject("PowerRoom_Markers");

        // 创建3个标记
        string[] names = { "Marker_A", "Marker_B", "Marker_C" };
        Color[] colors = { Color.red, Color.blue, Color.green };

        for (int i = 0; i < 3; i++)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = names[i];
            marker.transform.localScale = new Vector3(1, 2, 1);
            marker.transform.parent = markers.transform;

            // 设置颜色
            Renderer renderer = marker.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = colors[i];
            }

            // 设置初始位置（场景中心附近）
            marker.transform.position = new Vector3(-3 + i * 3, 1, 35);
        }

        Debug.Log("[Task3] 已创建3个标记物 (Marker_A, Marker_B, Marker_C)");
        Debug.Log("[Task3] 请在 Scene 视图中移动这些标记到电力区的正确位置");
        Debug.Log("[Task3] 标记位置代表开关应该放置的位置");

        EditorUtility.DisplayDialog(
            "标记已创建",
            "已创建3个彩色标记：\n\n" +
            "🔴 Marker_A (红色) - 放到开关A的位置\n" +
            "🔵 Marker_B (蓝色) - 放到开关B的位置\n" +
            "🟢 Marker_C (绿色) - 放到开关C的位置\n\n" +
            "请在 Scene 视图中调整标记位置，\n" +
            "然后告诉我坐标，我帮您移动开关。",
            "确定"
        );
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
