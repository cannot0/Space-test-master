using UnityEngine;
using UnityEditor;

/// <summary>
/// 任务三：简单布置脚本
/// 放在 Assets/Editor 文件夹下确保被识别
/// </summary>
public class Task3_SimpleSetup
{
    [MenuItem("Tools/Task3 Simple Setup")]
    public static void ShowWindow()
    {
        EditorUtility.DisplayDialog(
            "任务三：场景布置",
            "即将自动布置场景！\n\n" +
            "布置内容：\n" +
            "- 出生舱\n" +
            "- 走廊\n" +
            "- 电力区 (3个开关)\n" +
            "- 控制区 (4个按钮)\n" +
            "- 线索区\n" +
            "- 逃生舱区\n\n" +
            "是否继续？",
            "是",
            "否"
        );

        // 创建场景布置
        SetupScene();

        EditorUtility.DisplayDialog(
            "完成",
            "场景布置已完成！\n\n" +
            "请在 Hierarchy 中查看 'Task3_RouteManager'\n" +
            "然后在 Scene 视图中调整物体位置。",
            "确定"
        );
    }

    [MenuItem("Tools/Task3 Clean All")]
    public static void CleanAll()
    {
        if (EditorUtility.DisplayDialog("确认", "是否清理所有任务三物体？", "是", "否"))
        {
            GameObject routeManager = GameObject.Find("Task3_RouteManager");
            if (routeManager != null)
            {
                Object.DestroyImmediate(routeManager);
                EditorUtility.DisplayDialog("完成", "已清理所有任务三物体", "确定");
            }
            else
            {
                EditorUtility.DisplayDialog("提示", "未找到任务三物体", "确定");
            }
        }
    }

    static void SetupScene()
    {
        // 创建路由管理器
        GameObject routeManager = new GameObject("Task3_RouteManager");

        // 1. 出生舱
        GameObject spawnPoint = new GameObject("SpawnPoint");
        spawnPoint.transform.parent = routeManager.transform;
        spawnPoint.transform.position = Vector3.zero;

        GameObject spawnMarker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        spawnMarker.name = "PlayerSpawnPoint";
        spawnMarker.transform.position = new Vector3(0, 0.05f, 0);
        spawnMarker.transform.localScale = new Vector3(2, 0.1f, 2);
        spawnMarker.transform.parent = spawnPoint.transform;

        // 2. 走廊
        GameObject corridor = new GameObject("Corridor");
        corridor.transform.parent = routeManager.transform;

        for (int i = 0; i < 3; i++)
        {
            GameObject sign = new GameObject("DirectionSign_" + (i + 1));
            sign.transform.position = new Vector3(0, 2.5f, 10 + i * 15);
            sign.transform.parent = corridor.transform;

            GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "Board";
            board.transform.localScale = new Vector3(2, 1, 0.1f);
            board.transform.parent = sign.transform;
        }

        // 3. 电力区
        GameObject powerRoom = new GameObject("PowerRoom");
        powerRoom.transform.position = new Vector3(0, 0, 60);
        powerRoom.transform.parent = routeManager.transform;

        string[] switchNames = { "Switch_A", "Switch_B", "Switch_C" };
        Vector3[] switchPos = {
            new Vector3(-3, 1, 60),
            new Vector3(0, 1, 60),
            new Vector3(3, 1, 60)
        };

        for (int i = 0; i < 3; i++)
        {
            GameObject switchObj = new GameObject(switchNames[i]);
            switchObj.transform.position = switchPos[i];
            switchObj.transform.parent = powerRoom.transform;

            GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseObj.name = "Base";
            baseObj.transform.localScale = new Vector3(0.5f, 0.3f, 0.3f);
            baseObj.transform.parent = switchObj.transform;
        }

        GameObject powerCore = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        powerCore.name = "PowerCore";
        powerCore.transform.position = new Vector3(0, 1.5f, 65);
        powerCore.transform.localScale = new Vector3(1, 2, 1);
        powerCore.transform.parent = powerRoom.transform;

        // 4. 控制区
        GameObject controlRoom = new GameObject("ControlRoom");
        controlRoom.transform.position = new Vector3(0, 0, 90);
        controlRoom.transform.parent = routeManager.transform;

        string[] buttonNames = { "Button_Red", "Button_Blue", "Button_Yellow", "Button_Green" };
        Color[] buttonColors = { Color.red, Color.blue, Color.yellow, Color.green };
        Vector3[] buttonPos = {
            new Vector3(-3, 1, 90),
            new Vector3(-1, 1, 90),
            new Vector3(1, 1, 90),
            new Vector3(3, 1, 90)
        };

        for (int i = 0; i < 4; i++)
        {
            GameObject button = new GameObject(buttonNames[i]);
            button.transform.position = buttonPos[i];
            button.transform.parent = controlRoom.transform;

            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "ButtonMesh";
            sphere.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            sphere.transform.parent = button.transform;
        }

        GameObject console = GameObject.CreatePrimitive(PrimitiveType.Cube);
        console.name = "AlarmConsole";
        console.transform.position = new Vector3(0, 1, 92);
        console.transform.localScale = new Vector3(3, 2, 0.5f);
        console.transform.parent = controlRoom.transform;

        // 5. 线索区
        GameObject clueArea = new GameObject("ClueArea");
        clueArea.transform.position = new Vector3(0, 0, 120);
        clueArea.transform.parent = routeManager.transform;

        GameObject terminal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        terminal.name = "CrewTerminal";
        terminal.transform.position = new Vector3(0, 1, 120);
        terminal.transform.localScale = new Vector3(1.5f, 2, 0.5f);
        terminal.transform.parent = clueArea.transform;

        // 6. 逃生舱区
        GameObject escapePodArea = new GameObject("EscapePodArea");
        escapePodArea.transform.position = new Vector3(0, 0, 150);
        escapePodArea.transform.parent = routeManager.transform;

        // 密码盘
        GameObject keypad = new GameObject("Keypad");
        keypad.transform.position = new Vector3(0, 1, 148);
        keypad.transform.parent = escapePodArea.transform;

        GameObject keypadBody = GameObject.CreatePrimitive(PrimitiveType.Cube);
        keypadBody.name = "Body";
        keypadBody.transform.localScale = new Vector3(0.8f, 1, 0.2f);
        keypadBody.transform.parent = keypad.transform;

        // 逃生门
        GameObject door = new GameObject("EscapeDoor");
        door.transform.position = new Vector3(0, 1.5f, 152);
        door.transform.parent = escapePodArea.transform;

        GameObject doorPanel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        doorPanel.name = "DoorPanel";
        doorPanel.transform.localScale = new Vector3(2, 3, 0.3f);
        doorPanel.transform.parent = door.transform;

        // 逃脱区域
        GameObject escapeZone = new GameObject("EscapeZone");
        escapeZone.transform.position = new Vector3(0, 0, 160);
        escapeZone.transform.parent = escapePodArea.transform;

        GameObject trigger = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trigger.name = "Trigger";
        trigger.transform.localScale = new Vector3(4, 3, 4);
        trigger.transform.parent = escapeZone.transform;

        // 终点灯光
        GameObject finalLight = new GameObject("FinalLight");
        finalLight.transform.position = new Vector3(0, 3, 160);
        finalLight.transform.parent = escapePodArea.transform;

        Light light = finalLight.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = Color.green;
        light.intensity = 2;
        light.range = 10;

        Debug.Log("[Task3] 场景布置完成！");
    }
}
