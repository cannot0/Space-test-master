using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays a password clue UI panel when the player interacts with a terminal/screen.
/// Attach to a terminal object in Room_02 that has a Collider.
/// </summary>
public class PasswordClueDisplay : InteractableBase
{
    [Header("Clue Content")]
    [SerializeField]
    private string clueTitle = "系统日志";

    [SerializeField]
    [TextArea(2, 5)]
    private string clueMessage = "逃生舱启动码：7426\n请在控制台输入以启动逃生程序";

    [Header("UI Style")]
    [SerializeField]
    private Color panelColor = new Color(0.05f, 0.1f, 0.15f, 0.92f);

    [SerializeField]
    private Color titleColor = new Color(0.3f, 0.9f, 1f, 1f);

    [SerializeField]
    private Color textColor = new Color(0.85f, 0.95f, 1f, 1f);

    private GameObject clueCanvas;
    private bool isShowing;

    protected override void OnInteract(GameObject interactor)
    {
        if (isShowing)
        {
            return;
        }

        ShowCluePanel();
    }

    private void ShowCluePanel()
    {
        isShowing = true;

        // Create Canvas
        clueCanvas = new GameObject("ClueCanvas");
        Canvas canvas = clueCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 150;
        clueCanvas.AddComponent<CanvasScaler>();
        clueCanvas.AddComponent<GraphicRaycaster>();

        // Semi-transparent background overlay
        GameObject overlayObj = new GameObject("Overlay");
        overlayObj.transform.SetParent(clueCanvas.transform, false);
        Image overlay = overlayObj.AddComponent<Image>();
        overlay.color = new Color(0, 0, 0, 0.5f);
        RectTransform overlayRT = overlayObj.GetComponent<RectTransform>();
        overlayRT.anchorMin = Vector2.zero;
        overlayRT.anchorMax = Vector2.one;
        overlayRT.offsetMin = Vector2.zero;
        overlayRT.offsetMax = Vector2.zero;

        // Main panel
        GameObject panelObj = new GameObject("CluePanel");
        panelObj.transform.SetParent(clueCanvas.transform, false);
        Image panel = panelObj.AddComponent<Image>();
        panel.color = panelColor;
        RectTransform panelRT = panelObj.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0.25f, 0.25f);
        panelRT.anchorMax = new Vector2(0.75f, 0.75f);
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        // Add border effect via Outline on panel
        Outline panelOutline = panelObj.AddComponent<Outline>();
        panelOutline.effectColor = new Color(0.3f, 0.8f, 1f, 0.4f);
        panelOutline.effectDistance = new Vector2(2, -2);

        // Title text
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panelObj.transform, false);
        Text title = titleObj.AddComponent<Text>();
        title.text = clueTitle;
        title.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        title.fontSize = 28;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = titleColor;
        RectTransform titleRT = titleObj.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0.05f, 0.75f);
        titleRT.anchorMax = new Vector2(0.95f, 0.95f);
        titleRT.offsetMin = Vector2.zero;
        titleRT.offsetMax = Vector2.zero;

        // Message text
        GameObject msgObj = new GameObject("Message");
        msgObj.transform.SetParent(panelObj.transform, false);
        Text msg = msgObj.AddComponent<Text>();
        msg.text = clueMessage;
        msg.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        msg.fontSize = 22;
        msg.alignment = TextAnchor.MiddleCenter;
        msg.color = textColor;
        msg.horizontalOverflow = HorizontalWrapMode.Wrap;
        msg.verticalOverflow = VerticalWrapMode.Truncate;
        RectTransform msgRT = msgObj.GetComponent<RectTransform>();
        msgRT.anchorMin = new Vector2(0.05f, 0.15f);
        msgRT.anchorMax = new Vector2(0.95f, 0.72f);
        msgRT.offsetMin = Vector2.zero;
        msgRT.offsetMax = Vector2.zero;

        // Close hint text
        GameObject hintObj = new GameObject("CloseHint");
        hintObj.transform.SetParent(panelObj.transform, false);
        Text hint = hintObj.AddComponent<Text>();
        hint.text = "按 E 关闭";
        hint.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        hint.fontSize = 16;
        hint.alignment = TextAnchor.MiddleCenter;
        hint.color = new Color(0.5f, 0.6f, 0.7f, 1f);
        RectTransform hintRT = hintObj.GetComponent<RectTransform>();
        hintRT.anchorMin = new Vector2(0.05f, 0.02f);
        hintRT.anchorMax = new Vector2(0.95f, 0.12f);
        hintRT.offsetMin = Vector2.zero;
        hintRT.offsetMax = Vector2.zero;
    }

    private void Update()
    {
        if (!isShowing || clueCanvas == null)
        {
            return;
        }

        // Close on E only
        if (Input.GetKeyDown(KeyCode.E))
        {
            CloseCluePanel();
        }
    }

    private void CloseCluePanel()
    {
        if (clueCanvas != null)
        {
            Destroy(clueCanvas);
        }

        isShowing = false;
    }

    private void OnDisable()
    {
        if (isShowing)
        {
            CloseCluePanel();
        }
    }
}
