using UnityEngine;
using UnityEditor;

/// <summary>
/// 显示 Switch_A 详细信息的工具
/// </summary>
public class ShowSwitchAInfo
{
    [MenuItem("Tools/Show Switch A Details")]
    public static void ShowDetails()
    {
        GameObject switchA = GameObject.Find("Switch_A");

        if (switchA == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到 Switch_A！", "确定");
            return;
        }

        Debug.Log("========== Switch_A 详细信息 ==========");
        Debug.Log($"名称: {switchA.name}");
        Debug.Log($"位置: {switchA.transform.position}");
        Debug.Log($"层级: {GetHierarchyPath(switchA)}");
        Debug.Log($"是否激活: {switchA.activeInHierarchy}");
        Debug.Log("");

        // 检查组件
        Debug.Log("--- 组件列表 ---");

        SwitchController controller = switchA.GetComponent<SwitchController>();
        if (controller != null)
        {
            Debug.Log("✓ SwitchController 脚本");
            Debug.Log($"  Switch Id: {controller.switchId}");
            string puzzleStatus = controller.powerPuzzle != null ? "已引用" : "未引用";
            Debug.Log($"  Power Puzzle: {puzzleStatus}");
        }

        BoxCollider collider = switchA.GetComponent<BoxCollider>();
        if (collider != null)
        {
            Debug.Log("✓ BoxCollider 碰撞体");
            Debug.Log($"  Size: {collider.size}");
            Debug.Log($"  Center: {collider.center}");
            Debug.Log($"  Is Trigger: {collider.isTrigger}");
        }

        MeshRenderer renderer = switchA.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            Debug.Log("✓ MeshRenderer 渲染器");
        }
        else
        {
            Debug.Log("✗ MeshRenderer 不存在（这就是看不见的原因！）");
        }

        Debug.Log("");
        Debug.Log("--- 子物体列表 ---");

        // 检查子物体
        foreach (Transform child in switchA.transform)
        {
            Debug.Log($"子物体: {child.name}");
            Debug.Log($"  位置: {child.position}");
            Debug.Log($"  是否激活: {child.gameObject.activeInHierarchy}");

            // 检查子物体的渲染器
            MeshRenderer childRenderer = child.GetComponent<MeshRenderer>();
            if (childRenderer != null)
            {
                Debug.Log($"  ✓ 有 MeshRenderer（可见）");
            }
            else
            {
                Debug.Log($"  ✗ 没有 MeshRenderer（不可见）");
            }
        }

        Debug.Log("==================================");

        // 显示修复建议
        Debug.Log("");
        Debug.Log("========== 修复建议 ==========");

        if (switchA.GetComponent<MeshRenderer>() == null && switchA.transform.childCount == 0)
        {
            Debug.Log("Switch_A 没有渲染组件和子物体！");
            Debug.Log("建议运行: Tools → Create Simple Visible Switches");
        }
        else if (switchA.GetComponent<MeshRenderer>() == null)
        {
            Debug.Log("Switch_A 本身没有渲染组件，但有子物体");
            Debug.Log("请检查子物体是否有 MeshRenderer");
        }
        else
        {
            Debug.Log("Switch_A 应该是可见的");
        }

        Debug.Log("==================================");
    }

    [MenuItem("Tools/Create Visible Switch A Only")]
    public static void CreateVisibleSwitchA()
    {
        // 删除旧的 Switch_A
        Object.DestroyImmediate(GameObject.Find("Switch_A"));

        // 查找或创建 PowerPuzzleManager
        GameObject manager = GameObject.Find("PowerPuzzleManager");
        if (manager == null)
        {
            manager = new GameObject("PowerPuzzleManager");
            manager.transform.position = new Vector3(21, 6, -35);
            PowerSequencePuzzle puzzle = manager.AddComponent<PowerSequencePuzzle>();
            puzzle.puzzleId = "PowerPuzzle";
            puzzle.correctSequence = new string[] { "A", "C", "B" };
        }

        PowerSequencePuzzle powerPuzzle = manager.GetComponent<PowerSequencePuzzle>();

        // 创建可见的 Switch_A
        CreateVisibleSwitch("Switch_A", "A", new Vector3(16.17f, 3.11f, 23.985f), Color.red, powerPuzzle);

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[Task3] 可见的 Switch_A 已创建！");

        EditorUtility.DisplayDialog(
            "完成！",
            "已创建可见的 Switch_A！\n\n" +
            "位置: (16.17, 3.11, 23.985)\n\n" +
            "包含：\n" +
            "✓ 灰色基座\n" +
            "✓ 红色手柄\n" +
            "✓ 红色发光标记\n" +
            "✓ 红色点光源\n" +
            "✓ BoxCollider 碰撞体\n" +
            "✓ SwitchController 脚本\n\n" +
            "请在 Scene 视图中查看。",
            "确定"
        );
    }

    static void CreateVisibleSwitch(string name, string switchId, Vector3 position, Color color, PowerSequencePuzzle puzzle)
    {
        // 创建主物体
        GameObject switchObj = new GameObject(name);
        switchObj.transform.position = position;

        // 添加 SwitchController
        SwitchController controller = switchObj.AddComponent<SwitchController>();
        controller.switchId = switchId;
        controller.powerPuzzle = puzzle;
        controller.switchTransform = switchObj.transform;

        // 添加 BoxCollider（用于交互）
        BoxCollider col = switchObj.AddComponent<BoxCollider>();
        col.size = new Vector3(1.5f, 1.5f, 1.5f);
        col.center = Vector3.zero;

        // 创建基座（灰色方块）
        GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseObj.name = "Base";
        baseObj.transform.localScale = new Vector3(1, 0.5f, 0.5f);
        baseObj.transform.localPosition = Vector3.zero;
        baseObj.transform.parent = switchObj.transform;

        Renderer baseRenderer = baseObj.GetComponent<Renderer>();
        if (baseRenderer != null)
        {
            baseRenderer.material.color = new Color(0.3f, 0.3f, 0.3f);
        }

        // 创建手柄（红色圆柱）
        GameObject handleObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        handleObj.name = "Handle";
        handleObj.transform.localScale = new Vector3(0.2f, 0.4f, 0.2f);
        handleObj.transform.localPosition = new Vector3(0, 0.5f, 0);
        handleObj.transform.parent = switchObj.transform;

        Renderer handleRenderer = handleObj.GetComponent<Renderer>();
        if (handleRenderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color * 3;
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 3);
            handleRenderer.material = mat;
        }

        // 创建标记方块（在顶部，显示开关名称）
        GameObject markerObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        markerObj.name = "Marker";
        markerObj.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        markerObj.transform.localPosition = new Vector3(0, 1f, 0);
        markerObj.transform.parent = switchObj.transform;

        Renderer markerRenderer = markerObj.GetComponent<Renderer>();
        if (markerRenderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color * 2;
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 2);
            markerRenderer.material = mat;
        }

        // 添加点光源
        GameObject lightObj = new GameObject(name + "_Light");
        lightObj.transform.position = switchObj.transform.position + Vector3.up * 1f;
        lightObj.transform.parent = switchObj.transform;

        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = 3;
        light.range = 5;

        Debug.Log($"✓ {name} 已创建，位置: {position}");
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
