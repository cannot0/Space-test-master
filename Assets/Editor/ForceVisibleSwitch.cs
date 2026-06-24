using UnityEngine;
using UnityEditor;

/// <summary>
/// 强制 Switch_A 可见的工具
/// </summary>
public class ForceVisibleSwitch
{
    [MenuItem("Tools/Force Make Switch A Visible")]
    public static void ForceVisible()
    {
        GameObject switchA = GameObject.Find("Switch_A");

        if (switchA == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到 Switch_A！", "确定");
            return;
        }

        Debug.Log("========== 强制使 Switch_A 可见 ==========");

        // 删除所有子物体
        foreach (Transform child in switchA.transform)
        {
            Object.DestroyImmediate(child.gameObject);
        }

        // 删除 Switch_A 上的 MeshRenderer（如果有）
        MeshRenderer existingRenderer = switchA.GetComponent<MeshRenderer>();
        if (existingRenderer != null)
        {
            Object.DestroyImmediate(existingRenderer);
        }

        // 确保有 BoxCollider
        BoxCollider col = switchA.GetComponent<BoxCollider>();
        if (col == null)
        {
            col = switchA.AddComponent<BoxCollider>();
        }
        col.size = new Vector3(1.5f, 1.5f, 1.5f);

        // 确保有 SwitchController
        SwitchController controller = switchA.GetComponent<SwitchController>();
        if (controller == null)
        {
            controller = switchA.AddComponent<SwitchController>();
        }
        controller.switchId = "A";
        controller.switchTransform = switchA.transform;

        // 引用 PowerPuzzleManager
        GameObject manager = GameObject.Find("PowerPuzzleManager");
        if (manager != null)
        {
            controller.powerPuzzle = manager.GetComponent<PowerSequencePuzzle>();
        }

        // 创建一个大的、明显的开关
        CreateBigVisibleSwitch(switchA);

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("==================================");
        Debug.Log("[Task3] Switch_A 已强制设为可见！");

        EditorUtility.DisplayDialog(
            "完成！",
            "Switch_A 已强制设为可见！\n\n" +
            "现在包含：\n" +
            "✓ 大型红色发光方块\n" +
            "✓ 红色点光源\n" +
            "✓ BoxCollider 碰撞体\n\n" +
            "应该非常明显了！\n" +
            "请在 Scene 和 Game 视图中查看。",
            "确定"
        );
    }

    [MenuItem("Tools/Create Super Visible Switches")]
    public static void CreateSuperVisibleSwitches()
    {
        // 删除旧的开关
        Object.DestroyImmediate(GameObject.Find("Switch_A"));
        Object.DestroyImmediate(GameObject.Find("Switch_B"));
        Object.DestroyImmediate(GameObject.Find("Switch_C"));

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

        // 创建超明显的开关
        CreateSuperVisibleSwitch("Switch_A", "A", new Vector3(16.17f, 3.11f, 23.985f), Color.red, powerPuzzle);
        CreateSuperVisibleSwitch("Switch_B", "B", new Vector3(19.17f, 3.11f, 23.985f), Color.blue, powerPuzzle);
        CreateSuperVisibleSwitch("Switch_C", "C", new Vector3(22.17f, 3.11f, 23.985f), Color.green, powerPuzzle);

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[Task3] 超明显开关已创建！");

        EditorUtility.DisplayDialog(
            "完成！",
            "已创建3个超明显的开关！\n\n" +
            "🔴 Switch_A (红色) - (16.17, 3.11, 23.985)\n" +
            "🔵 Switch_B (蓝色) - (19.17, 3.11, 23.985)\n" +
            "🟢 Switch_C (绿色) - (22.17, 3.11, 23.985)\n\n" +
            "每个开关都是：\n" +
            "✓ 大型发光方块\n" +
            "✓ 强烈的点光源\n" +
            "✓ 鲜艳的颜色\n\n" +
            "绝对能看见！\n" +
            "请在 Game 视图中查看。",
            "确定"
        );
    }

    static void CreateBigVisibleSwitch(GameObject switchObj)
    {
        // 创建一个大的红色发光方块作为主视觉
        GameObject mainBlock = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mainBlock.name = "MainVisual";
        mainBlock.transform.localScale = new Vector3(1, 1, 1);
        mainBlock.transform.localPosition = Vector3.zero;
        mainBlock.transform.parent = switchObj.transform;

        // 设置鲜艳的红色材质
        Renderer renderer = mainBlock.GetComponent<Renderer>();
        if (renderer != null)
        {
            // 使用 Standard Shader 并设置自发光
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = Color.red * 3;
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.red * 3);
            mat.SetFloat("_Glossiness", 0.8f);
            mat.SetFloat("_Metallic", 0.3f);
            renderer.material = mat;
        }

        // 添加强光源
        GameObject lightObj = new GameObject("SuperLight");
        lightObj.transform.position = switchObj.transform.position + Vector3.up * 0.5f;
        lightObj.transform.parent = switchObj.transform;

        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = Color.red;
        light.intensity = 5;
        light.range = 10;

        Debug.Log($"✓ 已创建大型可见方块");
    }

    static void CreateSuperVisibleSwitch(string name, string switchId, Vector3 position, Color color, PowerSequencePuzzle puzzle)
    {
        // 创建主物体
        GameObject switchObj = new GameObject(name);
        switchObj.transform.position = position;

        // 添加 SwitchController
        SwitchController controller = switchObj.AddComponent<SwitchController>();
        controller.switchId = switchId;
        controller.powerPuzzle = puzzle;
        controller.switchTransform = switchObj.transform;

        // 添加 BoxCollider
        BoxCollider col = switchObj.AddComponent<BoxCollider>();
        col.size = new Vector3(2, 2, 2);

        // 创建大的发光方块
        GameObject mainBlock = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mainBlock.name = "GlowingBlock";
        mainBlock.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
        mainBlock.transform.localPosition = Vector3.zero;
        mainBlock.transform.parent = switchObj.transform;

        // 设置超亮材质
        Renderer renderer = mainBlock.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color * 4;
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 4);
            mat.SetFloat("_Glossiness", 0.9f);
            mat.SetFloat("_Metallic", 0.5f);
            renderer.material = mat;
        }

        // 添加强光源
        GameObject lightObj = new GameObject(name + "_SuperLight");
        lightObj.transform.position = switchObj.transform.position + Vector3.up * 1f;
        lightObj.transform.parent = switchObj.transform;

        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = 8;
        light.range = 15;

        Debug.Log($"✓ {name} 已创建，位置: {position}");
    }
}
