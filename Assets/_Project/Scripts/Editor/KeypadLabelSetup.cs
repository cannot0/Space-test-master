using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor工具：自动给KeypadButton添加数字标签
/// 使用方法：选中Keypad物体，然后点击菜单 Tools > Setup Keypad Labels
/// </summary>
public class KeypadLabelSetup : Editor
{
    [MenuItem("Tools/Setup Keypad Labels")]
    static void SetupLabels()
    {
        // 查找Keypad物体
        GameObject keypad = GameObject.Find("Keypad");
        if (keypad == null)
        {
            EditorUtility.DisplayDialog("错误", "找不到Keypad物体！请确保Keypad存在于场景中。", "确定");
            return;
        }

        int count = 0;

        // 遍历所有子物体
        foreach (Transform child in keypad.transform)
        {
            // 检查是否是按钮（名字以Btn_开头）
            if (child.name.StartsWith("Btn_"))
            {
                KeypadButton btn = child.GetComponent<KeypadButton>();
                if (btn != null)
                {
                    SetupLabel(child.gameObject, btn.digit);
                    count++;
                }
            }
        }

        EditorUtility.SetDirty(keypad);
        EditorUtility.DisplayDialog("完成", $"已成功给 {count} 个按钮添加数字标签！", "确定");
    }

    static void SetupLabel(GameObject button, string digitText)
    {
        // 检查是否已有Label子物体，先删除旧的
        Transform existingLabel = button.transform.Find("Label");
        if (existingLabel != null)
        {
            DestroyImmediate(existingLabel.gameObject);
        }

        // 创建Label子物体
        GameObject label = new GameObject("Label");
        label.transform.SetParent(button.transform);
        label.transform.localPosition = new Vector3(0, 0, -0.15f); // 突出按钮表面
        label.transform.localRotation = Quaternion.Euler(0, 180, 0); // 旋转180度让文字正向显示
        label.transform.localScale = Vector3.one;

        // 添加TextMesh组件
        TextMesh textMesh = label.AddComponent<TextMesh>();
        textMesh.text = digitText;
        textMesh.fontSize = 64;
        textMesh.characterSize = 0.1f;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = Color.black;

        // 尝试设置字体（使用默认字体）
        textMesh.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        EditorUtility.SetDirty(label);
    }

    [MenuItem("Tools/Setup Keypad Labels", true)]
    static bool ValidateSetupLabels()
    {
        return GameObject.Find("Keypad") != null;
    }
}
