using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple interaction prompt UI. Attach to a Canvas with a child Text element.
/// Shows "按 E 交互" when looking at an interactable object.
/// </summary>
public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField]
    private InteractionController interactionController;

    [SerializeField]
    private Text promptText;

    [SerializeField]
    private string defaultPrompt = "按 E 交互";

    private GameObject lastTarget;

    private void Update()
    {
        if (interactionController == null || promptText == null)
        {
            return;
        }

        GameObject target = interactionController.GetCurrentTarget();

        if (target != null)
        {
            promptText.text = defaultPrompt;
            promptText.gameObject.SetActive(true);
        }
        else
        {
            promptText.gameObject.SetActive(false);
        }

        lastTarget = target;
    }
}
