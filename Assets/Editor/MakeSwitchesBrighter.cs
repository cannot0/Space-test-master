using UnityEngine;
using UnityEditor;

/// <summary>
/// 让开关更亮的工具
/// </summary>
public class MakeSwitchesBrighter
{
    [MenuItem("Tools/Make All Switches Brighter")]
    public static void MakeAllBrighter()
    {
        GameObject switchA = GameObject.Find("Switch_A");
        GameObject switchB = GameObject.Find("Switch_B");
        GameObject switchC = GameObject.Find("Switch_C");

        if (switchA == null || switchB == null || switchC == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到开关物体！请先运行 Task3 Auto Setup Power Room", "确定");
            return;
        }

        // 为每个开关添加灯光
        AddLightToSwitch(switchA, Color.red, "Switch_A_Light");
        AddLightToSwitch(switchB, Color.blue, "Switch_B_Light");
        AddLightToSwitch(switchC, Color.green, "Switch_C_Light");

        // 让开关颜色更亮
        MakeSwitchColorBrighter(switchA, Color.red);
        MakeSwitchColorBrighter(switchB, Color.blue);
        MakeSwitchColorBrighter(switchC, Color.green);

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[Task3] ====== 开关已变亮！======");
        Debug.Log("[Task3] 为每个开关添加了点光源和更亮的颜色");

        EditorUtility.DisplayDialog(
            "完成！",
            "开关已变亮！\n\n" +
            "已添加：\n" +
            "✓ 每个开关上方有红色/蓝色/绿色点光源\n" +
            "✓ 开关颜色更鲜艳\n\n" +
            "请在 Scene 视图中查看效果。",
            "确定"
        );
    }

    [MenuItem("Tools/Make Switch A Brighter Only")]
    public static void MakeOnlyABrighter()
    {
        GameObject switchA = GameObject.Find("Switch_A");

        if (switchA == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到 Switch_A！", "确定");
            return;
        }

        // 为 Switch_A 添加灯光
        AddLightToSwitch(switchA, Color.red, "Switch_A_Light");

        // 让 Switch_A 颜色更亮
        MakeSwitchColorBrighter(switchA, Color.red);

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[Task3] Switch_A 已变亮！");

        EditorUtility.DisplayDialog(
            "完成！",
            "Switch_A 已变亮！\n\n" +
            "已添加：\n" +
            "✓ 红色点光源\n" +
            "✓ 更鲜艳的红色\n\n" +
            "请在 Scene 视图中查看效果。",
            "确定"
        );
    }

    [MenuItem("Tools/Add Glowing Effect to Switches")]
    public static void AddGlowingEffect()
    {
        GameObject switchA = GameObject.Find("Switch_A");
        GameObject switchB = GameObject.Find("Switch_B");
        GameObject switchC = GameObject.Find("Switch_C");

        if (switchA == null || switchB == null || switchC == null)
        {
            EditorUtility.DisplayDialog("错误", "未找到开关物体！", "确定");
            return;
        }

        // 为每个开关添加发光效果
        AddGlowingEffectToSwitch(switchA, Color.red, "Switch_A");
        AddGlowingEffectToSwitch(switchB, Color.blue, "Switch_B");
        AddGlowingEffectToSwitch(switchC, Color.green, "Switch_C");

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[Task3] 已为开关添加发光效果！");

        EditorUtility.DisplayDialog(
            "完成！",
            "已为开关添加发光效果！\n\n" +
            "每个开关现在都有：\n" +
            "✓ 发光材质\n" +
            "✓ 周围灯光\n" +
            "✓ 更醒目的外观\n\n" +
            "请在 Game 视图中查看效果。",
            "确定"
        );
    }

    static void AddLightToSwitch(GameObject switchObj, Color lightColor, string lightName)
    {
        // 检查是否已有灯光
        Transform existingLight = switchObj.transform.Find(lightName);
        if (existingLight != null)
        {
            Object.DestroyImmediate(existingLight.gameObject);
        }

        // 创建灯光
        GameObject lightObj = new GameObject(lightName);
        lightObj.transform.position = switchObj.transform.position + Vector3.up * 0.5f;
        lightObj.transform.parent = switchObj.transform;

        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = lightColor;
        light.intensity = 2;  // 增加强度
        light.range = 3;      // 增加范围
    }

    static void MakeSwitchColorBrighter(GameObject switchObj, Color brightColor)
    {
        // 查找所有渲染器
        Renderer[] renderers = switchObj.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            // 创建新的亮色材质
            Material brightMat = new Material(Shader.Find("Standard"));
            brightMat.color = brightColor * 2;  // 使颜色更亮

            // 设置自发光
            brightMat.EnableKeyword("_EMISSION");
            brightMat.SetColor("_EmissionColor", brightColor * 2);

            // 应用材质
            renderer.material = brightMat;
        }
    }

    static void AddGlowingEffectToSwitch(GameObject switchObj, Color glowColor, string switchName)
    {
        // 添加灯光
        AddLightToSwitch(switchObj, glowColor, switchName + "_Glow");

        // 查找并修改材质
        Renderer[] renderers = switchObj.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            // 创建发光材质
            Material glowMat = new Material(Shader.Find("Standard"));
            glowMat.color = glowColor * 3;  // 更亮的颜色

            // 启用自发光
            glowMat.EnableKeyword("_EMISSION");
            glowMat.SetColor("_EmissionColor", glowColor * 3);

            // 设置平滑度
            glowMat.SetFloat("_Glossiness", 0.9f);
            glowMat.SetFloat("_Metallic", 0.5f);

            // 应用材质
            renderer.material = glowMat;
        }
    }
}
