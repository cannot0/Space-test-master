using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



/* InteractionController
 *
 *This controller is attached to the player gameObject camera.
 *The controller works by shooting rays from the player on gameObjects to determin if they are interactable or not.
 *Supports old Interactables, InteractionHandler, and new IInteractable systems.
 *Automatically creates interaction prompt UI.
*/
public class InteractionController : MonoBehaviour
{

    [SerializeField]
    private float minInteractionDistance;

    [SerializeField]
    private GameObject rayOrigin;

    [SerializeField]
    private string promptMessage = "按 E 交互";


    private Ray ray;

    private bool isInteractable;

    private Interactables interact;

    // New interaction system support
    private IInteractable currentNewTarget;

    // InteractionHandler support
    private InteractionHandler currentHandlerTarget;

    // Prompt UI
    private Text promptText;


    /// <summary>
    /// Returns the current interactable target GameObject (for UI prompt display).
    /// </summary>
    public GameObject GetCurrentTarget()
    {
        if (isInteractable && interact != null)
        {
            return interact.gameObject;
        }
        if (currentNewTarget != null)
        {
            MonoBehaviour mb = currentNewTarget as MonoBehaviour;
            return mb != null ? mb.gameObject : null;
        }
        if (currentHandlerTarget != null)
        {
            MonoBehaviour mb = currentHandlerTarget as MonoBehaviour;
            return mb != null ? mb.gameObject : null;
        }
        return null;
    }


    private void Start()
    {
        CreatePromptUI();
    }

    void Update()
    {
        CheckRaycast();
        UpdatePromptUI();

        if (isInteractable)
        {

            if (Input.GetKeyDown(KeyCode.E))
            {
               if(interact.gameObject.tag == "InteractiveObject")interact.Activate();
               if(interact.gameObject.tag == "Clue")interact.Read();
               if(interact.gameObject.tag == "test") Debug.Log("TEST");

            }

        }
        else if (currentNewTarget != null)
        {
            // New IInteractable interaction system
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (currentNewTarget.CanInteract())
                {
                    currentNewTarget.Interact(gameObject);
                }
            }
        }
        else if (currentHandlerTarget != null)
        {
            // InteractionHandler system (doors, switches, etc.)
            if (Input.GetKeyDown(KeyCode.E))
            {
                currentHandlerTarget.Activate();
            }
        }

    }

    private void CreatePromptUI()
    {
        // Create Canvas
        GameObject canvasObj = new GameObject("InteractionPromptCanvas");
        canvasObj.transform.SetParent(transform, false);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // Create Text
        GameObject textObj = new GameObject("PromptText");
        textObj.transform.SetParent(canvasObj.transform, false);
        promptText = textObj.AddComponent<Text>();
        promptText.text = promptMessage;
        promptText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        promptText.fontSize = 28;
        promptText.alignment = TextAnchor.MiddleCenter;
        promptText.color = Color.white;

        // Add outline for readability
        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.8f);
        outline.effectDistance = new Vector2(2, -2);

        // Position at bottom center
        RectTransform rt = promptText.rectTransform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0, -120f);
        rt.sizeDelta = new Vector2(400, 50);

        // Start hidden
        promptText.gameObject.SetActive(false);
    }

    private void UpdatePromptUI()
    {
        if (promptText == null)
        {
            return;
        }

        GameObject target = GetCurrentTarget();
        promptText.gameObject.SetActive(target != null);
    }

    private void CheckRaycast()
    {
        ray = new Ray(rayOrigin.transform.position, rayOrigin.transform.forward);

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {


            if (hit.distance < minInteractionDistance)
            {
                // Try old Interactables system first
                interact = hit.transform.gameObject.GetComponent<Interactables>();

                if (interact != null)
                {

                   // Debug.Log(interact.GetInteractionMessage());

                    isInteractable = true;
                    currentNewTarget = null;
                    currentHandlerTarget = null;

                }
                else
                {
                    isInteractable = false;

                    // Try InteractionHandler system - search hit object and parents
                    currentHandlerTarget = FindInteractionHandler(hit.transform);

                    if (currentHandlerTarget == null)
                    {
                        // Try new IInteractable system - search hit object and parents
                        currentNewTarget = FindNewInteractable(hit.transform);
                    }
                    else
                    {
                        currentNewTarget = null;
                    }
                }
            }
            else
            {
                isInteractable = false;
                currentNewTarget = null;
                currentHandlerTarget = null;
            }
        }
        else
        {
            isInteractable = false;
            currentNewTarget = null;
            currentHandlerTarget = null;
        }


    }

    private static InteractionHandler FindInteractionHandler(Transform target)
    {
        while (target != null)
        {
            MonoBehaviour[] behaviours = target.GetComponents<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] == null || !behaviours[i].isActiveAndEnabled)
                {
                    continue;
                }

                InteractionHandler candidate = behaviours[i] as InteractionHandler;
                if (candidate != null)
                {
                    return candidate;
                }
            }
            target = target.parent;
        }
        return null;
    }

    private static IInteractable FindNewInteractable(Transform target)
    {
        while (target != null)
        {
            MonoBehaviour[] behaviours = target.GetComponents<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] == null || !behaviours[i].isActiveAndEnabled)
                {
                    continue;
                }

                IInteractable candidate = behaviours[i] as IInteractable;
                if (candidate != null)
                {
                    return candidate;
                }
            }
            target = target.parent;
        }
        return null;
    }

}
