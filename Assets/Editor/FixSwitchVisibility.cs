using UnityEngine;
using UnityEditor;

/// <summary>
/// 修复开关可见性的工具
/// </summary>
public class FixSwitchVisibility
{
    [MenuItem("Tools/Fix Switch Visibility")]
    public static void FixVisibility()
    {
        Debug.Log("========== 修复开关可见性 ==========");

        GameObject switchA = GameObject.Find("Switch_A");
        GameObject switchB = GameObject.Find("Switch_B");
        GameObject switchC = GameObject.Find("Switch_C");

        if (switchA == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到 Switch_A！", "确定");
            return;
        }

        // 修复 Switch_A
        FixSingleSwitch(switchA, Color.red, "Switch_A");

        // 修复 Switch_B
        if (switchB != null)
            FixSingleSwitch(switchB, Color.blue, "Switch_B");

        // 修复 Switch_C
        if (switchC != null)
            FixSingleSwitch(switchC, Color.green, "Switch_C");

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("==================================");
        Debug.Log("[Task3] 开关可见性已修复！");

        EditorUtility.DisplayDialog(
            "完成！",
            "开关可见性已修复！\n\n" +
            "已为每个开关创建：\n" +
            "✓ 基座 (Base) - 灰色方块\n" +
            "✓ 手柄 (Handle) - 彩色圆柱\n" +
            "✓ 彩色点光源\n" +
            "✓ 发光材质\n\n" +
            "请在 Scene 视图中查看。",
            "确定"
        );
    }

    [MenuItem("Tools/Create Simple Visible Switches")]
    public static void CreateSimpleVisibleSwitches()
    {
        Debug.Log("========== 创建可见开关 ==========");

        // 删除旧的开关
        Object.DestroyImmediate(GameObject.Find("Switch_A"));
        Object.DestroyImmediate(GameObject.Find("Switch_B"));
        Object.DestroyImmediate(GameObject.Find("Switch_C"));

        // 查找 PowerPuzzleManager
        GameObject manager = GameObject.Find("PowerPuzzleManager");
        if (manager == null)
        {
            // 创建 PowerPuzzleManager
            manager = new GameObject("PowerPuzzleManager");
            manager.transform.position = new Vector3(21, 6, -35);
            PowerSequencePuzzle puzzle = manager.AddComponent<PowerSequencePuzzle>();
            puzzle.puzzleId = "PowerPuzzle";
            puzzle.correctSequence = new string[] { "A", "C", "B" };
        }

        PowerSequencePuzzle powerPuzzle = manager.GetComponent<PowerSequencePuzzle>();

        // 创建新的可见开关
        CreateVisibleSwitch("Switch_A", "A", new Vector3(18, 4, -35), Color.red, powerPuzzle);
        CreateVisibleSwitch("Switch_B", "B", new Vector3(21, 4, -35), Color.blue, powerPuzzle);
        CreateVisibleSwitch("Switch_C", "C", new Vector3(24, 4, -35), Color.green, powerPuzzle);

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("==================================");
        Debug.Log("[Task3] 可见开关已创建！");

        EditorUtility.DisplayDialog(
            "完成！",
            "已创建3个可见开关：\n\n" +
            "🔴 Switch_A (红色) - 位置 (18, 4, -35)\n" +
            "🔵 Switch_B (蓝色) - 位置 (21, 4, -35)\n" +
            "🟢 Switch_C (绿色) - 位置 (24, 4, -35)\n\n" +
            "每个开关都有：\n" +
            "✓ 灰色基座\n" +
            "✓ 彩色手柄\n" +
            "✓ 点光源\n" +
            "✓ 发光效果\n\n" +
            "请在 Scene 视图中查看。",
            "确定"
        );
    }

    static void FixSingleSwitch(GameObject switchObj, Color color, string name)
    {
        Debug.Log($"修复 {name}...");

        // 检查是否有子物体
        Transform baseTransform = switchObj.transform.Find("Base");
        Transform handleTransform = switchObj.transform.Find("Handle");

        // 如果没有子物体，创建它们
        if (baseTransform == null)
        {
            GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseObj.name = "Base";
            baseObj.transform.localScale = new Vector3(1, 0.5f, 0.5f);
            baseObj.transform.localPosition = Vector3.zero;
            baseObj.transform.parent = switchObj.transform;

            // 设置灰色
            Renderer baseRenderer = baseObj.GetComponent<Renderer>();
            if (baseRenderer != null)
            {
                baseRenderer.material.color = Color.gray;
            }
        }

        if (handleTransform == null)
        {
            GameObject handleObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            handleObj.name = "Handle";
            handleObj.transform.localScale = new Vector3(0.2f, 0.3f, 0.2f);
            handleObj.transform.localPosition = new Vector3(0, 0.4f, 0);
            handleObj.transform.parent = switchObj.transform;

            // 设置彩色
            Renderer handleRenderer = handleObj.GetComponent<Renderer>();
            if (handleRenderer != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = color * 2;
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * 2);
                handleRenderer.material = mat;
            }
        }

        // 确保 Switch_A 有 MeshRenderer（用于显示名称）
        MeshRenderer switchRenderer = switchObj.GetComponent<MeshRenderer>();
        if (switchRenderer == null)
        {
            // 添加一个小型立方体作为主物体
            GameObject mainObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mainObj.name = "MainBody";
            mainObj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            mainObj.transform.localPosition = new Vector3(0, 0.8f, 0);
            mainObj.transform.parent = switchObj.transform;

            // 设置半透明
            Renderer mainRenderer = mainObj.GetComponent<Renderer>();
            if (mainRenderer != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = new Color(color.r, color.g, color.b, 0.3f);
                mainRenderer.material = mat;
            }
        }

        // 添加点光源
        Transform lightTransform = switchObj.transform.Find(name + "_Light");
        if (lightTransform == null)
        {
            GameObject lightObj = new GameObject(name + "_Light");
            lightObj.transform.position = switchObj.transform.position + Vector3.up * 0.5f;
            lightObj.transform.parent = switchObj.transform;

            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = 2;
            light.range = 3;
        }

        Debug.Log($"  ✓ {name} 已修复");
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

        // 添加 BoxCollider
        BoxCollider col = switchObj.AddComponent<BoxCollider>();
        col.size = new Vector3(1.5f, 1.5f, 1.5f);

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

        // 创建手柄（彩色圆柱）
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

        Debug.Log($"  ✓ {name} 已创建，位置: {position}");
    }
}
