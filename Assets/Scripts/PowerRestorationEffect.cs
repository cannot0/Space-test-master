using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles the visual effect when power is restored.
/// Fades up dim lights, changes alarm lights to normal, shows notification.
/// Attach to the same GameObject as PowerSequencePuzzle or any always-active object.
/// </summary>
public class PowerRestorationEffect : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private PowerSequencePuzzle powerPuzzle;

    [Header("Light Settings")]
    [SerializeField]
    private float fadeDuration = 2f;
    [SerializeField]
    private float targetIntensity = 1.5f;

    [Header("Notification")]
    [SerializeField]
    private string restoreMessage = "⚡ 电力已恢复";
    [SerializeField]
    private float messageDuration = 3f;

    [Header("Disabled Light Groups")]
    [SerializeField]
    private string[] disabledLightGroupNames = new string[] { "Hallway lights" };

    [Header("Corridor Lights")]
    [SerializeField]
    private bool createCorridorLights = true;
    [SerializeField]
    private float corridorLightIntensity = 8f;
    [SerializeField]
    private Color corridorLightColor = new Color(0.9f, 0.95f, 1f, 1f);

    [Header("Room Lights")]
    [SerializeField]
    private bool createRoomLights = true;
    [SerializeField]
    private float roomLightIntensity = 10f;
    [SerializeField]
    private Color roomLightColor = new Color(0.9f, 0.95f, 1f, 1f);
    [SerializeField]
    private float roomLightRange = 300f;

    [Header("Scene Extra Lights")]
    [Tooltip("Scene lights to enable when power is restored")]
    [SerializeField]
    private GameObject[] extraSceneLights;

    // Lights to brighten (dim area lights)
    private LightData[] dimLights;
    // Alarm lights (red spot lights)
    private LightData[] alarmLights;
    // Disabled light groups to activate
    private GameObject[] disabledLightGroups;
    // Created corridor lights
    private System.Collections.Generic.List<Light> createdCorridorLights = new System.Collections.Generic.List<Light>();
    // Created room lights
    private System.Collections.Generic.List<Light> createdRoomLights = new System.Collections.Generic.List<Light>();

    private bool hasRestored;

    private struct LightData
    {
        public Light light;
        public float originalIntensity;
        public Color originalColor;
    }

    private void Start()
    {
        CollectLights();
        CollectDisabledLightGroups();

        if (powerPuzzle != null)
        {
            powerPuzzle.OnPowerPuzzleSolved += OnPowerRestored;
            Debug.Log("[PowerRestoration] Subscribed to OnPowerPuzzleSolved event.");
        }
        else
        {
            Debug.LogWarning("[PowerRestoration] powerPuzzle reference is null!");
        }
    }

    private void Update()
    {
        // Backup: check if puzzle is solved but event didn't fire
        if (!hasRestored && powerPuzzle != null && powerPuzzle.IsSolved)
        {
            Debug.Log("[PowerRestoration] Puzzle solved detected in Update, triggering effects...");
            OnPowerRestored();
        }
    }

    private void OnDestroy()
    {
        if (powerPuzzle != null)
        {
            powerPuzzle.OnPowerPuzzleSolved -= OnPowerRestored;
        }
    }

    private void CollectLights()
    {
        Light[] allLights = FindObjectsOfType<Light>();
        var dimList = new System.Collections.Generic.List<LightData>();
        var alarmList = new System.Collections.Generic.List<LightData>();

        foreach (Light l in allLights)
        {
            // Skip switch indicator lights (children of Switch_A/B/C)
            if (IsSwitchLight(l))
            {
                continue;
            }

            // Dim lights: area lights with very low intensity (< 0.2)
            if (l.type == LightType.Area && l.intensity < 0.2f)
            {
                dimList.Add(new LightData
                {
                    light = l,
                    originalIntensity = l.intensity,
                    originalColor = l.color
                });
            }
            // Alarm lights: red spot/point lights
            else if (l.color.r > 0.8f && l.color.g < 0.2f && l.color.b < 0.2f
                     && (l.type == LightType.Spot || l.type == LightType.Point))
            {
                alarmList.Add(new LightData
                {
                    light = l,
                    originalIntensity = l.intensity,
                    originalColor = l.color
                });
            }
        }

        dimLights = dimList.ToArray();
        alarmLights = alarmList.ToArray();

        Debug.Log($"[PowerRestoration] Found {dimLights.Length} dim lights, {alarmLights.Length} alarm lights.");
    }

    private void CollectDisabledLightGroups()
    {
        var groupList = new System.Collections.Generic.List<GameObject>();

        foreach (string groupName in disabledLightGroupNames)
        {
            // Use Resources.FindObjectsOfTypeAll to find inactive objects too
            Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
            foreach (Transform t in allTransforms)
            {
                if (t.name == groupName)
                {
                    groupList.Add(t.gameObject);
                    Debug.Log($"[PowerRestoration] Found light group: {groupName} (active: {t.gameObject.activeSelf})");
                    break;
                }
            }
        }

        disabledLightGroups = groupList.ToArray();
    }

    private static bool IsSwitchLight(Light l)
    {
        Transform t = l.transform;
        while (t != null)
        {
            if (t.name.StartsWith("Switch_"))
            {
                return true;
            }
            t = t.parent;
        }
        return false;
    }

    private void OnPowerRestored()
    {
        if (hasRestored)
        {
            return;
        }
        hasRestored = true;

        Debug.Log("[PowerRestoration] === POWER RESTORED! ===");

        // Activate disabled light groups (e.g., Hallway lights)
        Debug.Log($"[PowerRestoration] Activating {disabledLightGroups.Length} disabled light groups...");
        ActivateDisabledLightGroups();

        // Create corridor lights near power room
        if (createCorridorLights)
        {
            Debug.Log("[PowerRestoration] Creating corridor lights...");
            CreateCorridorLights();
        }

        // Create room lights
        if (createRoomLights)
        {
            Debug.Log("[PowerRestoration] Creating room lights...");
            CreateRoomLights();
        }

        // Enable extra scene lights
        EnableExtraSceneLights();

        // Start fade coroutine
        Debug.Log("[PowerRestoration] Starting light fade...");
        StartCoroutine(FadeLights());

        // Show notification
        Debug.Log("[PowerRestoration] Showing notification...");
        StartCoroutine(ShowNotification());

        Debug.Log("[PowerRestoration] All effects triggered successfully!");
    }

    private void ActivateDisabledLightGroups()
    {
        foreach (GameObject group in disabledLightGroups)
        {
            if (group != null && !group.activeSelf)
            {
                group.SetActive(true);
                Debug.Log($"[PowerRestoration] Activated light group: {group.name}");
            }
        }
    }

    private void EnableExtraSceneLights()
    {
        if (extraSceneLights == null) return;

        foreach (GameObject lightObj in extraSceneLights)
        {
            if (lightObj != null && !lightObj.activeSelf)
            {
                lightObj.SetActive(true);
                Debug.Log($"[PowerRestoration] Enabled extra scene light: {lightObj.name}");
            }
        }
    }

    private void CreateCorridorLights()
    {
        // Create a parent object for corridor lights
        GameObject corridorParent = new GameObject("PowerRoom_CorridorLights");

        // Corridor_01: (-14.03, -0.29, 61.37) rotated -90° → runs along X axis
        // Corridor_02: (-30.03, -0.29, 71.37) rotated 90° → runs along X axis
        // Place lights at intervals along X axis, ceiling height ~3.5m
        float ceilingY = 3.2f;
        float lightRange = 18f;

        // Corridor_01 lights (z ≈ 61.37, x from -8 to -20)
        Vector3[] corridor1Positions = new Vector3[]
        {
            new Vector3(-8f, ceilingY, 61.37f),
            new Vector3(-12f, ceilingY, 61.37f),
            new Vector3(-16f, ceilingY, 61.37f),
            new Vector3(-20f, ceilingY, 61.37f),
        };

        // Corridor_02 lights (z ≈ 71.37, x from -24 to -36)
        Vector3[] corridor2Positions = new Vector3[]
        {
            new Vector3(-24f, ceilingY, 71.37f),
            new Vector3(-28f, ceilingY, 71.37f),
            new Vector3(-32f, ceilingY, 71.37f),
            new Vector3(-36f, ceilingY, 71.37f),
        };

        // Create all corridor lights
        CreateLightGroup(corridorParent.transform, "Corridor01", corridor1Positions, lightRange);
        CreateLightGroup(corridorParent.transform, "Corridor02", corridor2Positions, lightRange);

        Debug.Log($"[PowerRestoration] Created {corridor1Positions.Length + corridor2Positions.Length} corridor lights.");
    }

    private void CreateRoomLights()
    {
        // Create a parent object for room lights
        GameObject roomParent = new GameObject("PowerRoom_RoomLights");

        // Room_02: 4 lights at corners (diagonal specified, remaining calculated)
        // Diagonal 1: (12.96, 4.825, -24.7)
        // Diagonal 2: (28.305, 5.062, -41.7)
        // Other corners: (12.96, _, -41.7) and (28.305, _, -24.7)
        // Average Y: (4.825 + 5.062) / 2 = 4.9435
        Vector3[] room2Positions = new Vector3[]
        {
            new Vector3(12.96f, 4.825f, -24.7f),
            new Vector3(28.305f, 5.062f, -41.7f),
            new Vector3(12.96f, 4.9435f, -41.7f),
            new Vector3(28.305f, 4.9435f, -24.7f),
        };
        string[] room2Names = new string[]
        {
            "Room_02_DiagonalA",
            "Room_02_DiagonalB",
            "Room_02_CornerC",
            "Room_02_CornerD",
        };

        // Room_03: 5 lights (2 diagonal corners + 2 calculated corners + center)
        // Diagonal 1: (28.382, 6.03, 38.05)
        // Diagonal 2: (9.48, 6.03, 24.59)
        // Other corners: (28.382, _, 24.59) and (9.48, _, 38.05)
        // Center: (19.25, 6.03, 31.94)
        Vector3[] room3Positions = new Vector3[]
        {
            new Vector3(28.382f, 6.03f, 38.05f),
            new Vector3(9.48f, 6.03f, 24.59f),
            new Vector3(28.382f, 6.03f, 24.59f),
            new Vector3(9.48f, 6.03f, 38.05f),
            new Vector3(19.25f, 6.03f, 31.94f),
        };
        string[] room3Names = new string[]
        {
            "Room_03_DiagonalA",
            "Room_03_DiagonalB",
            "Room_03_CornerC",
            "Room_03_CornerD",
            "Room_03_Center",
        };

        // Create all room lights
        CreateRoomLightGroup(roomParent.transform, "Room_02", room2Positions, room2Names);
        CreateRoomLightGroup(roomParent.transform, "Room_03", room3Positions, room3Names);

        Debug.Log($"[PowerRestoration] Created {room2Positions.Length + room3Positions.Length} room lights.");
    }

    private void CreateRoomLightGroup(Transform parent, string groupName, Vector3[] positions, string[] names)
    {
        GameObject group = new GameObject(groupName);
        group.transform.SetParent(parent);

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject lightObj = new GameObject(names[i]);
            lightObj.transform.SetParent(group.transform);
            lightObj.transform.position = positions[i];

            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = roomLightColor;
            light.intensity = roomLightIntensity;
            light.range = roomLightRange;

            createdRoomLights.Add(light);
        }
    }

    private void CreateLightGroup(Transform parent, string groupName, Vector3[] positions, float range)
    {
        GameObject group = new GameObject(groupName);
        group.transform.SetParent(parent);

        foreach (Vector3 pos in positions)
        {
            GameObject lightObj = new GameObject("Light");
            lightObj.transform.SetParent(group.transform);
            lightObj.transform.position = pos;

            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = corridorLightColor;
            light.intensity = corridorLightIntensity;
            light.range = range;

            createdCorridorLights.Add(light);
        }
    }

    private IEnumerator FadeLights()
    {
        float elapsed = 0f;

        // Store target values
        var dimTargets = new float[dimLights.Length];
        for (int i = 0; i < dimLights.Length; i++)
        {
            dimTargets[i] = targetIntensity;
        }

        var alarmTargets = new Color[alarmLights.Length];
        for (int i = 0; i < alarmLights.Length; i++)
        {
            alarmTargets[i] = new Color(1f, 0.95f, 0.8f, 1f); // warm white
        }

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / fadeDuration);

            // Brighten dim lights
            for (int i = 0; i < dimLights.Length; i++)
            {
                if (dimLights[i].light != null)
                {
                    dimLights[i].light.intensity = Mathf.Lerp(dimLights[i].originalIntensity, dimTargets[i], t);
                    dimLights[i].light.color = Color.Lerp(dimLights[i].originalColor, new Color(0.9f, 0.95f, 1f, 1f), t);
                }
            }

            // Change alarm lights to normal
            for (int i = 0; i < alarmLights.Length; i++)
            {
                if (alarmLights[i].light != null)
                {
                    alarmLights[i].light.intensity = Mathf.Lerp(alarmLights[i].originalIntensity, alarmLights[i].originalIntensity * 0.5f, t);
                    alarmLights[i].light.color = Color.Lerp(alarmLights[i].originalColor, alarmTargets[i], t);
                }
            }

            yield return null;
        }

        Debug.Log("[PowerRestoration] Light fade complete.");
    }

    private IEnumerator ShowNotification()
    {
        // Create notification UI
        GameObject canvasObj = new GameObject("PowerRestoreCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // Create background panel
        GameObject panelObj = new GameObject("Panel");
        panelObj.transform.SetParent(canvasObj.transform, false);
        Image panel = panelObj.AddComponent<Image>();
        panel.color = new Color(0, 0, 0, 0.6f);
        RectTransform panelRT = panelObj.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0.3f, 0.7f);
        panelRT.anchorMax = new Vector2(0.7f, 0.85f);
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        // Create text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(panelObj.transform, false);
        Text text = textObj.AddComponent<Text>();
        text.text = restoreMessage;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 32;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(1f, 0.9f, 0.3f, 1f); // golden yellow

        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.8f);
        outline.effectDistance = new Vector2(2, -2);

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
