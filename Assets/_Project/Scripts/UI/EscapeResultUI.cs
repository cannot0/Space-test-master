using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Shows the escape result UI when the game reaches Success or Failed state.
/// Displays score, time, and a return-to-menu button.
/// Attach to any always-active GameObject in the scene.
/// </summary>
public class EscapeResultUI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField]
    private float showDelay = 1.5f;

    [SerializeField]
    private string menuSceneName = "menu";

    [Header("Style")]
    [SerializeField]
    private Color successTitleColor = new Color(0.3f, 1f, 0.5f, 1f);

    [SerializeField]
    private Color failTitleColor = new Color(1f, 0.3f, 0.3f, 1f);

    [SerializeField]
    private Color panelColor = new Color(0.05f, 0.08f, 0.12f, 0.95f);

    private GameObject resultCanvas;
    private bool hasShown;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += OnGameStateChanged;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;
        }
    }

    private void OnGameStateChanged(GameState newState)
    {
        if (hasShown)
        {
            return;
        }

        if (newState == GameState.Success || newState == GameState.Failed)
        {
            hasShown = true;
            StartCoroutine(ShowResultDelayed(newState));
        }
    }

    private IEnumerator ShowResultDelayed(GameState state)
    {
        yield return new WaitForSeconds(showDelay);
        ShowResultPanel(state);
    }

    private void ShowResultPanel(GameState state)
    {
        bool isSuccess = state == GameState.Success;

        // Create Canvas
        resultCanvas = new GameObject("ResultCanvas");
        Canvas canvas = resultCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;
        CanvasScaler scaler = resultCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        resultCanvas.AddComponent<GraphicRaycaster>();

        // Full overlay background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(resultCanvas.transform, false);
        Image bg = bgObj.AddComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.7f);
        RectTransform bgRT = bgObj.GetComponent<RectTransform>();
        bgRT.anchorMin = Vector2.zero;
        bgRT.anchorMax = Vector2.one;
        bgRT.offsetMin = Vector2.zero;
        bgRT.offsetMax = Vector2.zero;

        // Main panel
        GameObject panelObj = new GameObject("ResultPanel");
        panelObj.transform.SetParent(resultCanvas.transform, false);
        Image panel = panelObj.AddComponent<Image>();
        panel.color = panelColor;
        RectTransform panelRT = panelObj.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0.3f, 0.2f);
        panelRT.anchorMax = new Vector2(0.7f, 0.8f);
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        Outline panelOutline = panelObj.AddComponent<Outline>();
        panelOutline.effectColor = isSuccess
            ? new Color(0.2f, 0.8f, 0.3f, 0.4f)
            : new Color(0.8f, 0.2f, 0.2f, 0.4f);
        panelOutline.effectDistance = new Vector2(3, -3);

        // Title
        string titleText = isSuccess ? "逃脱成功" : "逃脱失败";
        Color titleColor = isSuccess ? successTitleColor : failTitleColor;
        CreateText(panelObj.transform, "Title", titleText, 42, FontStyle.Bold,
            titleColor, new Vector2(0.05f, 0.78f), new Vector2(0.95f, 0.95f));

        // Result details
        string details = GetResultDetails(isSuccess);
        CreateText(panelObj.transform, "Details", details, 24, FontStyle.Normal,
            new Color(0.8f, 0.9f, 1f, 1f), new Vector2(0.08f, 0.3f), new Vector2(0.92f, 0.75f));

        // Return button
        CreateReturnButton(panelObj.transform);
    }

    private string GetResultDetails(bool isSuccess)
    {
        if (ResultManager.Instance != null && !string.IsNullOrEmpty(ResultManager.Instance.LastResultText))
        {
            return ResultManager.Instance.LastResultText;
        }

        if (GameManager.Instance == null)
        {
            return string.Empty;
        }

        string status = isSuccess ? "逃脱成功" : "逃脱失败";
        string reason = isSuccess ? string.Empty : "\n" + GameManager.Instance.LastFailReason;
        return string.Format("{0}{1}\n完成谜题：{2}/3", status, reason, GameManager.Instance.SolvedPuzzleCount);
    }

    private void CreateReturnButton(Transform parent)
    {
        GameObject btnObj = new GameObject("ReturnButton");
        btnObj.transform.SetParent(parent, false);
        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.15f, 0.25f, 0.35f, 1f);
        RectTransform btnRT = btnObj.GetComponent<RectTransform>();
        btnRT.anchorMin = new Vector2(0.3f, 0.05f);
        btnRT.anchorMax = new Vector2(0.7f, 0.18f);
        btnRT.offsetMin = Vector2.zero;
        btnRT.offsetMax = Vector2.zero;

        // Button text
        GameObject btnTextObj = new GameObject("Text");
        btnTextObj.transform.SetParent(btnObj.transform, false);
        Text btnText = btnTextObj.AddComponent<Text>();
        btnText.text = "返回主菜单";
        btnText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        btnText.fontSize = 26;
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.color = new Color(0.9f, 0.95f, 1f, 1f);
        RectTransform btnTextRT = btnTextObj.GetComponent<RectTransform>();
        btnTextRT.anchorMin = Vector2.zero;
        btnTextRT.anchorMax = Vector2.one;
        btnTextRT.offsetMin = Vector2.zero;
        btnTextRT.offsetMax = Vector2.zero;

        // Button component
        Button button = btnObj.AddComponent<Button>();
        button.targetGraphic = btnImage;
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(0.2f, 0.35f, 0.5f, 1f);
        colors.pressedColor = new Color(0.1f, 0.15f, 0.25f, 1f);
        button.colors = colors;
        button.onClick.AddListener(OnReturnClicked);
    }

    private Text CreateText(Transform parent, string name, string content,
        int fontSize, FontStyle style, Color color, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Text text = obj.AddComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        Outline outline = obj.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.6f);
        outline.effectDistance = new Vector2(1, -1);

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        return text;
    }

    private void OnReturnClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
