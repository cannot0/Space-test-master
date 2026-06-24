using UnityEngine;
using UnityEditor;

/// <summary>
/// 任务三：自动配置电力区交互
/// 一键创建所有开关和谜题管理器
/// </summary>
public class Task3_AutoSetup
{
    [MenuItem("Tools/Task3 Auto Setup Power Room")]
    public static void SetupPowerRoom()
    {
        // 检查是否已存在
        if (GameObject.Find("PowerPuzzleManager") != null)
        {
            if (!EditorUtility.DisplayDialog("确认", "已存在 PowerPuzzleManager，是否重新创建？", "是", "否"))
            {
                return;
            }
            // 删除旧的
            Object.DestroyImmediate(GameObject.Find("PowerPuzzleManager"));
            Object.DestroyImmediate(GameObject.Find("Switch_A"));
            Object.DestroyImmediate(GameObject.Find("Switch_B"));
            Object.DestroyImmediate(GameObject.Find("Switch_C"));
        }

        Debug.Log("[Task3] 开始自动配置电力区...");

        // 1. 创建 PowerPuzzleManager
        GameObject manager = new GameObject("PowerPuzzleManager");
        manager.transform.position = new Vector3(0, 3, 60);
        PowerSequencePuzzle puzzle = manager.AddComponent<PowerSequencePuzzle>();
        puzzle.puzzleId = "PowerPuzzle";
        puzzle.correctSequence = new string[] { "A", "C", "B" };

        Debug.Log("[Task3] ✓ PowerPuzzleManager 已创建");

        // 2. 创建 Switch_A
        GameObject switchA = CreateSwitch("Switch_A", "A", new Vector3(-3, 1, 60), puzzle);
        Debug.Log("[Task3] ✓ Switch_A 已创建");

        // 3. 创建 Switch_B
        GameObject switchB = CreateSwitch("Switch_B", "B", new Vector3(0, 1, 60), puzzle);
        Debug.Log("[Task3] ✓ Switch_B 已创建");

        // 4. 创建 Switch_C
        GameObject switchC = CreateSwitch("Switch_C", "C", new Vector3(3, 1, 60), puzzle);
        Debug.Log("[Task3] ✓ Switch_C 已创建");

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[Task3] ====== 电力区配置完成！======");
        Debug.Log("[Task3] 正确顺序: A → C → B");

        EditorUtility.DisplayDialog(
            "完成！",
            "电力区配置完成！\n\n" +
            "已创建：\n" +
            "✓ PowerPuzzleManager\n" +
            "✓ Switch_A\n" +
            "✓ Switch_B\n" +
            "✓ Switch_C\n\n" +
            "正确顺序: A → C → B\n\n" +
            "请在 Scene 视图中调整开关位置。",
            "确定"
        );
    }

    [MenuItem("Tools/Task3 Auto Setup Control Room")]
    public static void SetupControlRoom()
    {
        // 检查是否已存在
        if (GameObject.Find("AlarmPuzzleManager") != null)
        {
            if (!EditorUtility.DisplayDialog("确认", "已存在 AlarmPuzzleManager，是否重新创建？", "是", "否"))
            {
                return;
            }
            Object.DestroyImmediate(GameObject.Find("AlarmPuzzleManager"));
            Object.DestroyImmediate(GameObject.Find("Button_Red"));
            Object.DestroyImmediate(GameObject.Find("Button_Blue"));
            Object.DestroyImmediate(GameObject.Find("Button_Yellow"));
            Object.DestroyImmediate(GameObject.Find("Button_Green"));
        }

        Debug.Log("[Task3] 开始自动配置控制区...");

        // 1. 创建 AlarmPuzzleManager
        GameObject manager = new GameObject("AlarmPuzzleManager");
        manager.transform.position = new Vector3(0, 3, 90);
        AlarmSequencePuzzle puzzle = manager.AddComponent<AlarmSequencePuzzle>();
        puzzle.correctSequence = new string[] { "Red", "Blue", "Yellow", "Green" };

        Debug.Log("[Task3] ✓ AlarmPuzzleManager 已创建");

        // 2. 创建四色按钮
        GameObject buttonRed = CreateButton("Button_Red", "Red", Color.red, new Vector3(-3, 1, 90), puzzle);
        Debug.Log("[Task3] ✓ Button_Red 已创建");

        GameObject buttonBlue = CreateButton("Button_Blue", "Blue", Color.blue, new Vector3(-1, 1, 90), puzzle);
        Debug.Log("[Task3] ✓ Button_Blue 已创建");

        GameObject buttonYellow = CreateButton("Button_Yellow", "Yellow", Color.yellow, new Vector3(1, 1, 90), puzzle);
        Debug.Log("[Task3] ✓ Button_Yellow 已创建");

        GameObject buttonGreen = CreateButton("Button_Green", "Green", Color.green, new Vector3(3, 1, 90), puzzle);
        Debug.Log("[Task3] ✓ Button_Green 已创建");

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[Task3] ====== 控制区配置完成！======");
        Debug.Log("[Task3] 正确顺序: Red → Blue → Yellow → Green");

        EditorUtility.DisplayDialog(
            "完成！",
            "控制区配置完成！\n\n" +
            "已创建：\n" +
            "✓ AlarmPuzzleManager\n" +
            "✓ Button_Red\n" +
            "✓ Button_Blue\n" +
            "✓ Button_Yellow\n" +
            "✓ Button_Green\n\n" +
            "正确顺序: Red → Blue → Yellow → Green\n\n" +
            "请在 Scene 视图中调整按钮位置。",
            "确定"
        );
    }

    [MenuItem("Tools/Task3 Auto Setup Keypad")]
    public static void SetupKeypad()
    {
        // 检查是否已存在
        if (GameObject.Find("EscapeKeypad") != null)
        {
            if (!EditorUtility.DisplayDialog("确认", "已存在密码盘，是否重新创建？", "是", "否"))
            {
                return;
            }
            Object.DestroyImmediate(GameObject.Find("EscapeKeypad"));
            Object.DestroyImmediate(GameObject.Find("EscapeDoor"));
            Object.DestroyImmediate(GameObject.Find("EscapeZone"));
        }

        Debug.Log("[Task3] 开始自动配置逃生舱区...");

        // 1. 创建密码盘
        GameObject keypad = CreateKeypad("EscapeKeypad", new Vector3(0, 1, 148));
        Debug.Log("[Task3] ✓ 密码盘已创建");

        // 2. 创建逃生门
        GameObject door = CreateDoor("EscapeDoor", new Vector3(0, 1.5f, 152));
        Debug.Log("[Task3] ✓ 逃生门已创建");

        // 3. 创建逃脱区域
        GameObject zone = CreateEscapeZone("EscapeZone", new Vector3(0, 0, 160));
        Debug.Log("[Task3] ✓ 逃脱区域已创建");

        // 标记场景已修改
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[Task3] ====== 逃生舱区配置完成！======");
        Debug.Log("[Task3] 密码: 7426");

        EditorUtility.DisplayDialog(
            "完成！",
            "逃生舱区配置完成！\n\n" +
            "已创建：\n" +
            "✓ 密码盘 (EscapeKeypad)\n" +
            "✓ 逃生门 (EscapeDoor)\n" +
            "✓ 逃脱区域 (EscapeZone)\n\n" +
            "密码: 7426\n\n" +
            "请在 Scene 视图中调整位置。",
            "确定"
        );
    }

    [MenuItem("Tools/Task3 Auto Setup All")]
    public static void SetupAll()
    {
        if (EditorUtility.DisplayDialog(
            "一键配置",
            "即将自动配置：\n" +
            "1. 电力区（3个开关）\n" +
            "2. 控制区（4个按钮）\n" +
            "3. 逃生舱区（密码盘、门、区域）\n\n" +
            "是否继续？",
            "是",
            "否"))
        {
            SetupPowerRoom();
            SetupControlRoom();
            SetupKeypad();

            EditorUtility.DisplayDialog(
                "全部完成！",
                "所有区域配置完成！\n\n" +
                "请在 Scene 视图中调整物体位置。",
                "确定"
            );
        }
    }

    // ====== 辅助方法 ======

    static GameObject CreateSwitch(string name, string switchId, Vector3 position, PowerSequencePuzzle puzzle)
    {
        GameObject switchObj = new GameObject(name);
        switchObj.transform.position = position;

        // 创建开关模型
        GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseObj.name = "Base";
        baseObj.transform.localScale = new Vector3(0.5f, 0.3f, 0.3f);
        baseObj.transform.parent = switchObj.transform;

        GameObject handleObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        handleObj.name = "Handle";
        handleObj.transform.localPosition = new Vector3(0, 0.2f, 0);
        handleObj.transform.localScale = new Vector3(0.1f, 0.15f, 0.1f);
        handleObj.transform.parent = switchObj.transform;

        // 添加 SwitchController 脚本
        SwitchController controller = switchObj.AddComponent<SwitchController>();
        controller.switchId = switchId;
        controller.powerPuzzle = puzzle;
        controller.switchTransform = switchObj.transform;

        // 添加碰撞体
        BoxCollider col = switchObj.AddComponent<BoxCollider>();
        col.size = new Vector3(1, 1, 1);

        return switchObj;
    }

    static GameObject CreateButton(string name, string buttonColor, Color color, Vector3 position, AlarmSequencePuzzle puzzle)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.position = position;

        // 创建按钮模型
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = "ButtonMesh";
        sphere.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        sphere.transform.parent = buttonObj.transform;

        // 设置颜色
        Renderer renderer = sphere.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = color;
        }

        // 添加 ButtonController 脚本
        ButtonController controller = buttonObj.AddComponent<ButtonController>();
        controller.buttonId = buttonColor;
        controller.alarmPuzzle = puzzle;

        // 添加碰撞体
        BoxCollider col = buttonObj.AddComponent<BoxCollider>();
        col.size = new Vector3(1, 1, 1);

        return buttonObj;
    }

    static GameObject CreateKeypad(string name, Vector3 position)
    {
        GameObject keypadObj = new GameObject(name);
        keypadObj.transform.position = position;

        // 创建密码盘主体
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.transform.localScale = new Vector3(0.8f, 1, 0.2f);
        body.transform.parent = keypadObj.transform;

        // 创建数字按键
        for (int i = 0; i < 10; i++)
        {
            GameObject key = GameObject.CreatePrimitive(PrimitiveType.Cube);
            key.name = "Key_" + i;
            float row = i / 3;
            float colIndex = i % 3;
            key.transform.localPosition = new Vector3(-0.2f + colIndex * 0.2f, 0.3f - row * 0.2f, -0.11f);
            key.transform.localScale = new Vector3(0.15f, 0.15f, 0.05f);
            key.transform.parent = keypadObj.transform;
        }

        // 创建 Submit 按钮
        GameObject submit = GameObject.CreatePrimitive(PrimitiveType.Cube);
        submit.name = "Submit";
        submit.transform.localPosition = new Vector3(0, -0.3f, -0.11f);
        submit.transform.localScale = new Vector3(0.5f, 0.15f, 0.05f);
        submit.transform.parent = keypadObj.transform;

        // 添加 KeypadController 脚本
        KeypadController controller = keypadObj.AddComponent<KeypadController>();
        controller.correctCode = "7426";

        // 添加碰撞体
        BoxCollider boxCol = keypadObj.AddComponent<BoxCollider>();
        boxCol.size = new Vector3(1, 1, 1);

        return keypadObj;
    }

    static GameObject CreateDoor(string name, Vector3 position)
    {
        GameObject doorObj = new GameObject(name);
        doorObj.transform.position = position;

        // 创建门框
        GameObject frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        frame.name = "DoorFrame";
        frame.transform.localScale = new Vector3(2, 3, 0.3f);
        frame.transform.parent = doorObj.transform;

        // 创建门板
        GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = "DoorPanel";
        panel.transform.localScale = new Vector3(1.8f, 2.8f, 0.1f);
        panel.transform.localPosition = new Vector3(0, 0, 0.1f);
        panel.transform.parent = doorObj.transform;

        // 添加 DoorController 脚本
        DoorController controller = doorObj.AddComponent<DoorController>();

        return doorObj;
    }

    static GameObject CreateEscapeZone(string name, Vector3 position)
    {
        GameObject zoneObj = new GameObject(name);
        zoneObj.transform.position = position;

        // 创建触发区域
        GameObject trigger = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trigger.name = "Trigger";
        trigger.transform.localScale = new Vector3(4, 3, 4);
        Renderer renderer = trigger.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = new Color(0, 1, 0, 0.3f);
        }

        // 删除默认碰撞体，添加触发器
        Object.DestroyImmediate(trigger.GetComponent<BoxCollider>());
        BoxCollider col = trigger.AddComponent<BoxCollider>();
        col.isTrigger = true;
        trigger.transform.parent = zoneObj.transform;

        // 添加 EscapeZoneTrigger 脚本
        EscapeZoneTrigger zoneTrigger = zoneObj.AddComponent<EscapeZoneTrigger>();

        return zoneObj;
    }
}
