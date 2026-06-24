using UnityEngine;
using UnityEditor;

/// <summary>
/// 修复玩家出生点和门的工具
/// </summary>
public class FixPlayerSpawnAndDoors
{
    [MenuItem("Tools/Find All Doors")]
    public static void FindAllDoors()
    {
        Debug.Log("========== 搜索所有门 ==========");

        GameObject[] allObjects = UnityEngine.Object.FindObjectsOfType<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            string nameLower = obj.name.ToLower();

            // 搜索门相关物体
            if (nameLower.Contains("door") ||
                nameLower.Contains("gate") ||
                nameLower.Contains("exit") ||
                nameLower.Contains("entrance"))
            {
                Debug.Log($"找到门: {obj.name}");
                Debug.Log($"  位置: {obj.transform.position}");
                Debug.Log($"  层级: {GetHierarchyPath(obj)}");
                Debug.Log($"  是否激活: {obj.activeInHierarchy}");
                Debug.Log("");
            }
        }

        Debug.Log("==================================");
    }

    [MenuItem("Tools/Find Player Spawn Point")]
    public static void FindPlayerSpawn()
    {
        Debug.Log("========== 搜索玩家出生点 ==========");

        // 搜索所有包含 spawn 的物体
        GameObject[] allObjects = UnityEngine.Object.FindObjectsOfType<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            string nameLower = obj.name.ToLower();

            if (nameLower.Contains("spawn") ||
                nameLower.Contains("player") ||
                nameLower.Contains("start"))
            {
                Debug.Log($"找到物体: {obj.name}");
                Debug.Log($"  位置: {obj.transform.position}");
                Debug.Log($"  层级: {GetHierarchyPath(obj)}");
                Debug.Log($"  是否激活: {obj.activeInHierarchy}");
                Debug.Log("");
            }
        }

        Debug.Log("==================================");
    }

    [MenuItem("Tools/Move Player to Power Room")]
    public static void MovePlayerToPowerRoom()
    {
        // 查找玩家
        GameObject player = GameObject.Find("FirstPerson-AIO");
        if (player == null)
        {
            // 尝试其他名称
            player = GameObject.Find("Player");
        }

        if (player == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到玩家物体！", "确定");
            return;
        }

        // 设置新位置（电力室附近）
        Vector3 newPosition = new Vector3(16, 3, 24);
        player.transform.position = newPosition;

        Debug.Log($"[Task3] 玩家已移动到电力室: {newPosition}");

        EditorUtility.DisplayDialog(
            "完成！",
            $"玩家已移动到电力室：\n\n" +
            $"位置: (16, 3, 24)\n\n" +
            "请在 Game 视图中查看。",
            "确定"
        );
    }

    [MenuItem("Tools/Open All Doors")]
    public static void OpenAllDoors()
    {
        Debug.Log("========== 打开所有门 ==========");

        GameObject[] allObjects = UnityEngine.Object.FindObjectsOfType<GameObject>();

        int openedCount = 0;

        foreach (GameObject obj in allObjects)
        {
            string nameLower = obj.name.ToLower();

            if (nameLower.Contains("door") ||
                nameLower.Contains("gate"))
            {
                // 检查是否有 DoorController 脚本
                DoorController door = obj.GetComponent<DoorController>();
                if (door != null)
                {
                    Debug.Log($"找到门脚本: {obj.name}");
                    // 尝试打开门
                    door.Open();
                    openedCount++;
                    Debug.Log($"  ✓ 已打开: {obj.name}");
                }
                else
                {
                    // 尝试激活物体
                    if (!obj.activeInHierarchy)
                    {
                        obj.SetActive(true);
                        openedCount++;
                        Debug.Log($"  ✓ 已激活: {obj.name}");
                    }
                }
            }
        }

        Debug.Log($"==================================");
        Debug.Log($"[Task3] 共打开/激活了 {openedCount} 扇门");

        EditorUtility.DisplayDialog(
            "完成！",
            $"已打开 {openedCount} 扇门\n\n" +
            "现在可以自由通行了。",
            "确定"
        );
    }

    [MenuItem("Tools/Disable All Door Colliders")]
    public static void DisableAllDoorColliders()
    {
        Debug.Log("========== 禁用所有门碰撞体 ==========");

        GameObject[] allObjects = UnityEngine.Object.FindObjectsOfType<GameObject>();

        int disabledCount = 0;

        foreach (GameObject obj in allObjects)
        {
            string nameLower = obj.name.ToLower();

            if (nameLower.Contains("door") ||
                nameLower.Contains("gate"))
            {
                // 查找所有碰撞体
                Collider[] colliders = obj.GetComponentsInChildren<Collider>();

                foreach (Collider col in colliders)
                {
                    if (!col.isTrigger)
                    {
                        col.enabled = false;
                        disabledCount++;
                        Debug.Log($"  ✓ 已禁用碰撞体: {obj.name}");
                    }
                }
            }
        }

        Debug.Log($"==================================");
        Debug.Log($"[Task3] 共禁用了 {disabledCount} 个门碰撞体");

        EditorUtility.DisplayDialog(
            "完成！",
            $"已禁用 {disabledCount} 个门碰撞体\n\n" +
            "现在可以穿过所有门了。",
            "确定"
        );
    }

    [MenuItem("Tools/Teleport to Power Room")]
    public static void TeleportToPowerRoom()
    {
        // 尝试使用 PlayerController 传送
        // 如果找不到，直接移动物体

        GameObject player = GameObject.Find("FirstPerson-AIO");
        if (player == null)
        {
            player = GameObject.Find("Player");
        }

        if (player == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到玩家物体！", "确定");
            return;
        }

        // 电力室位置
        Vector3 powerRoomPosition = new Vector3(16, 3, 24);

        // 移动玩家
        player.transform.position = powerRoomPosition;

        Debug.Log($"[Task3] 玩家已传送到电力室: {powerRoomPosition}");

        EditorUtility.DisplayDialog(
            "传送完成！",
            $"玩家已传送到电力室：\n\n" +
            $"位置: (16, 3, 24)\n\n" +
            "请在 Game 视图中查看。",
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
