using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the escape pod state. Listens to KeypadController for password solution,
/// then enables the EscapeZoneTrigger and shows an unlock notification.
/// Attach to the escape pod object or a manager object in Room_02.
/// </summary>
public class EscapePodController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private KeypadController keypad;

    [SerializeField]
    private EscapeZoneTrigger escapeZone;

    [Header("Notification")]
    [SerializeField]
    private string unlockMessage = "⚡ 逃生舱已解锁\n前往逃生舱区域撤离";

    [SerializeField]
    private float messageDuration = 4f;

    [Header("Visual Feedback")]
    [SerializeField]
    private Light statusLight;

    [SerializeField]
    private Color lockedColor = new Color(1f, 0.2f, 0.1f, 1f);

    [SerializeField]
    private Color unlockedColor = new Color(0.1f, 1f, 0.3f, 1f);

    private bool isUnlocked;

    private void Start()
    {
        // Ensure escape zone starts disabled
        if (escapeZone != null)
        {
            escapeZone.enabled = false;
        }

        // Set initial light color
        if (statusLight != null)
        {
            statusLight.color = lockedColor;
        }

        // Subscribe to keypad solved event
        if (keypad != null)
        {
            keypad.OnSolved += OnPasswordSolved;
        }
    }

    private void OnDestroy()
    {
        if (keypad != null)
        {
            keypad.OnSolved -= OnPasswordSolved;
        }
    }

    private void OnPasswordSolved()
    {
        if (isUnlocked)
        {
            return;
        }

        isUnlocked = true;
        Debug.Log("[EscapePod] Password solved, unlocking escape zone.");

        // Enable the escape zone trigger
        if (escapeZone != null)
        {
            escapeZone.enabled = true;
        }

        // Update visual state
        if (statusLight != null)
        {
            statusLight.color = unlockedColor;
        }

        // Show notification
        StartCoroutine(ShowUnlockNotification());
    }

    private IEnumerator ShowUnlockNotification()
    {
        // Create notification UI (same pattern as PowerRestorationEffect)
        GameObject canvasObj = new GameObject("EscapeUnlockCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // Background panel
        GameObject panelObj = new GameObject("Panel");
        panelObj.transform.SetParent(canvasObj.transform, false);
        Image panel = panelObj.AddComponent<Image>();
        panel.color = new Color(0, 0.05f, 0.1f, 0.7f);
        RectTransform panelRT = panelObj.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0.25f, 0.65f);
        panelRT.anchorMax = new Vector2(0.75f, 0.85f);
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        // Add subtle border
        Outline panelOutline = panelObj.AddComponent<Outline>();
        panelOutline.effectColor = new Color(0.2f, 0.8f, 0.3f, 0.5f);
        panelOutline.effectDistance = new Vector2(2, -2);

        // Text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(panelObj.transform, false);
        Text text = textObj.AddComponent<Text>();
        text.text = unlockMessage;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 30;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(0.3f, 1f, 0.5f, 1f);

        Outline textOutline = textObj.AddComponent<Outline>();
        textOutline.effectColor = new Color(0, 0, 0, 0.8f);
        textOutline.effectDistance = new Vector2(2, -2);

        RectTransform textRT = textObj.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;

        // Wait then fade out
        yield return new WaitForSeconds(messageDuration);

        float fadeTime = 1f;
        float elapsed = 0f;
        Color panelStart = panel.color;
        Color textStart = text.color;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeTime;
            panel.color = Color.Lerp(panelStart, new Color(panelStart.r, panelStart.g, panelStart.b, 0f), t);
            text.color = Color.Lerp(textStart, new Color(textStart.r, textStart.g, textStart.b, 0f), t);
            yield return null;
        }

        Destroy(canvasObj);
    }
}
