using UnityEngine;

/// <summary>
/// 运行时自动为 prop_computerStation_B 添加交互功能
/// 挂载到场景中任意始终激活的物体上（如 PowerPuzzleManager）
/// </summary>
public class ComputerStationSetup : MonoBehaviour
{
    [SerializeField]
    private string targetObjectName = "prop_computerStation_B";

    [SerializeField]
    private string hintMessage = "⚡ 系统日志：电力恢复需要按顺序启动开关\n\n顺序：A → C → B";

    private void Awake()
    {
        GameObject target = GameObject.Find(targetObjectName);
        if (target == null)
        {
            Debug.LogWarning($"[ComputerStationSetup] 未找到 {targetObjectName}");
            return;
        }

        // 添加交互提示组件
        ComputerStationHint hint = target.GetComponent<ComputerStationHint>();
        if (hint == null)
        {
            hint = target.AddComponent<ComputerStationHint>();
            Debug.Log($"[ComputerStationSetup] 已添加 ComputerStationHint 到 {targetObjectName}");
        }

        // 确保有碰撞体（射线检测需要）
        Collider col = target.GetComponent<Collider>();
        if (col == null)
        {
            // 遍历子物体查找碰撞体
            Collider childCol = target.GetComponentInChildren<Collider>();
            if (childCol == null)
            {
                BoxCollider box = target.AddComponent<BoxCollider>();
                // 根据 Renderer 计算合适的碰撞体大小
                Renderer rend = target.GetComponentInChildren<Renderer>();
                if (rend != null)
                {
                    Bounds bounds = rend.bounds;
                    // 转换为本地坐标
                    box.center = target.transform.InverseTransformPoint(bounds.center);
                    box.size = target.transform.InverseTransformVector(bounds.size);
                    // 稍微放大一点方便交互
                    box.size = box.size * 1.2f;
                }
                else
                {
                    box.size = new Vector3(1f, 1f, 1f);
                    box.center = new Vector3(0f, 0.5f, 0f);
                }
                Debug.Log($"[ComputerStationSetup] 已添加 BoxCollider 到 {targetObjectName}");
            }
        }

        Debug.Log("[ComputerStationSetup] 电脑终端交互设置完成！");
    }
}
