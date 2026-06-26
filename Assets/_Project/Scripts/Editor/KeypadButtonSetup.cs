using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor工具：自动给KeypadButton添加3D模型
/// 使用方法：选中Keypad物体，然后点击菜单 Tools > Setup Keypad Buttons With 3D Model
/// </summary>
public class KeypadButtonSetup : Editor
{
    [MenuItem("Tools/Setup Keypad Buttons With 3D Model")]
    static void SetupKeypadButtons()
    {
        // 查找Keypad物体
        GameObject keypad = GameObject.Find("Keypad");
        if (keypad == null)
        {
            EditorUtility.DisplayDialog("错误", "找不到Keypad物体！请确保Keypad存在于场景中。", "确定");
            return;
        }

        // 创建按钮材质
        Material btnMaterial = CreateButtonMaterial();

        // 遍历所有子物体
        int count = 0;
        foreach (Transform child in keypad.transform)
        {
            // 检查是否是按钮（名字以Btn_开头）
            if (child.name.StartsWith("Btn_"))
            {
                SetupSingleButton(child.gameObject, btnMaterial);
                count++;
            }
        }

        // 保存更改
        EditorUtility.SetDirty(keypad);

        EditorUtility.DisplayDialog("完成", $"已成功设置 {count} 个按钮的3D模型！\n\n按钮现在应该可见了。", "确定");
    }

    static void SetupSingleButton(GameObject button, Material material)
    {
        // 添加Mesh Filter（如果没有）
        MeshFilter meshFilter = button.GetComponent<MeshFilter>();
        if (meshFilter == null)
        {
            meshFilter = button.AddComponent<MeshFilter>();
        }
        meshFilter.sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

        // 添加Mesh Renderer（如果没有）
        MeshRenderer meshRenderer = button.GetComponent<MeshRenderer>();
        if (meshRenderer == null)
        {
            meshRenderer = button.AddComponent<MeshRenderer>();
        }
        meshRenderer.sharedMaterial = material;

        // 调整Scale为扁平按钮形状
        button.transform.localScale = new Vector3(1f, 1f, 0.2f);

        // 标记为已修改
        EditorUtility.SetDirty(button);
    }

    static Material CreateButtonMaterial()
    {
        // 检查是否已存在材质
        string materialPath = "Assets/_Project/Materials/Btn_Material.mat";
        Material existingMaterial = AssetDatabase.LoadAssetAtPath<Material>(materialPath);

        if (existingMaterial != null)
        {
            return existingMaterial;
        }

        // 创建新材质
        Material material = new Material(Shader.Find("HDRP/Lit"));
        material.color = new Color(0.2f, 0.25f, 0.3f, 1f); // 深蓝灰色

        // 确保目录存在
        string directory = "Assets/_Project/Materials";
        if (!AssetDatabase.IsValidFolder(directory))
        {
            AssetDatabase.CreateFolder("Assets/_Project", "Materials");
        }

        // 保存材质
        AssetDatabase.CreateAsset(material, materialPath);
        AssetDatabase.SaveAssets();

        return material;
    }

    [MenuItem("Tools/Setup Keypad Buttons With 3D Model", true)]
    static bool ValidateSetupKeypadButtons()
    {
        // 只在场景中有Keypad时启用菜单项
        return GameObject.Find("Keypad") != null;
    }
}
