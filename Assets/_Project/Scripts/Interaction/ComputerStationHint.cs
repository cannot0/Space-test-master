using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 电脑终端交互提示：显示电力恢复开关顺序
/// 挂载到 prop_computerStation_B 上
/// </summary>
public class ComputerStationHint : InteractableBase
{
    [Header("提示内容")]
    [SerializeField]
    private string hintText = "⚡ 系统日志：电力恢复需要按顺序启动开关\n\n顺序：A → C → B";

    [SerializeField]
    private float displayDuration = 5f;

    [Header("UI 样式")]
    [SerializeField]
    private Color backgroundColor = new Color(0f, 0f, 0f, 0.75f);

    [SerializeField]
    private Color textColor = new Color(0.3f, 1f, 0.5f, 1f); // 绿色终端风格

    [SerializeField]
    private int fontSize = 28;

    private GameObject hintCanvas;
    private bool isShowing;

    protected override void OnInteract(GameObject interactor)
    {
        if (!isShowing)
        {
            StartCoroutine(ShowHint());
        }
    }

    private IEnumerator ShowHint()
    {
        isShowing = true;

        // 创建 Canvas
        hintCanvas = new GameObject("ComputerHintCanvas");
        Canvas canvas = hintCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;
        hintCanvas.AddComponent<CanvasScaler>();
        hintCanvas.AddComponent<GraphicRaycaster>();

        // 背景面板
        GameObject panelObj = new GameObject("Panel");
        panelObj.transform.SetParent(hintCanvas.transform, false);
        Image panel = panelObj.AddComponent<Image>();
        panel.color = backgroundColor;
        RectTransform panelRT = panelObj.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0.2f, 0.3f);
        panelRT.anchorMax = new Vector2(0.8f, 0.7f);
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        // 标题文本
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panelObj.transform, false);
        Text title = titleObj.AddComponent<Text>();
        title.text = "终端 - 电力系统";
        title.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        title.fontSize = 32;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = new Color(0.5f, 0.8f, 1f, 1f); // 蓝色标题
        RectTransform titleRT = titleObj.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0f, 0.7f);
        titleRT.anchorMax = new Vector2(1f, 1f);
        titleRT.offsetMin = new Vector2(20f, 0f);
        titleRT.offsetMax = new Vector2(-20f, -10f);

        // 分隔线
        GameObject lineObj = new GameObject("Line");
        lineObj.transform.SetParent(panelObj.transform, false);
        Image line = lineObj.AddComponent<Image>();
        line.color = new Color(0.5f, 0.8f, 1f, 0.5f);
        RectTransform lineRT = lineObj.GetComponent<RectTransform>();
        lineRT.anchorMin = new Vector2(0.1f, 0.65f);
        lineRT.anchorMax = new Vector2(0.9f, 0.66f);
        lineRT.offsetMin = Vector2.zero;
        lineRT.offsetMax = Vector2.zero;

        // 提示文本
        GameObject textObj = new GameObject("HintText");
        textObj.transform.SetParent(panelObj.transform, false);
        Text text = textObj.AddComponent<Text>();
        text.text = hintText;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = textColor;
        text.lineSpacing = 1.5f;
        RectTransform textRT = textObj.GetComponent<RectTransform>();
        textRT.anchorMin = new Vector2(0.05f, 0.05f);
        textRT.anchorMax = new Vector2(0.95f, 0.62f);
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;

        // 等待显示时间
        yield return new WaitForSeconds(displayDuration);

        // 淡出效果
        float fadeTime = 0.8f;
        float elapsed = 0f;
        Color panelStart = panel.color;
        Color titleStart = title.color;
        Color textStart = text.color;
        Color lineStart = line.color;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeTime;

            if (panel != null)
                panel.color = Color.Lerp(panelStart, new Color(panelStart.r, panelStart.g, panelStart.b, 0f), t);
            if (title != null)
                title.color = Color.Lerp(titleStart, new Color(titleStart.r, titleStart.g, titleStart.b, 0f), t);
            if (text != null)
                text.color = Color.Lerp(textStart, new Color(textStart.r, textStart.g, textStart.b, 0f), t);
            if (line != null)
                line.color = Color.Lerp(lineStart, new Color(lineStart.r, lineStart.g, lineStart.b, 0f), t);

            yield return null;
        }

        if (hintCanvas != null)
        {
            Destroy(hintCanvas);
        }

        isShowing = false;
    }

    private void OnDestroy()
    {
        if (hintCanvas != null)
        {
            Destroy(hintCanvas);
        }
    }
}
