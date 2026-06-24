using UnityEditor;

public class TEST_MENU
{
    [MenuItem("Tools/TEST")]
    public static void Test()
    {
        EditorUtility.DisplayDialog("测试", "菜单工作正常！", "确定");
    }
}
