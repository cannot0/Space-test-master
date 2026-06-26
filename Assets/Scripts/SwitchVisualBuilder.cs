using UnityEngine;

/// <summary>
/// Builds a sci-fi switch model using Unity primitives.
/// Attach to the same GameObject as SwitchController.
/// Call BuildVisual() to create the switch model.
/// </summary>
public class SwitchVisualBuilder : MonoBehaviour
{
    [Header("Colors")]
    [SerializeField]
    private Color baseColor = new Color(0.15f, 0.15f, 0.18f, 1f);      // Dark gray
    [SerializeField]
    private Color housingColor = new Color(0.2f, 0.2f, 0.22f, 1f);     // Medium gray
    [SerializeField]
    private Color leverColor = new Color(0.8f, 0.15f, 0.1f, 1f);       // Red
    [SerializeField]
    private Color frameColor = new Color(0.3f, 0.3f, 0.35f, 1f);       // Light gray
    [SerializeField]
    private Color indicatorColor = new Color(0.9f, 0.15f, 0.1f, 1f);   // Red accent
    [SerializeField]
    private Color glowColor = new Color(0.9f, 0.2f, 0.1f, 1f);         // Red glow
    [SerializeField]
    private Color labelColor = new Color(1f, 1f, 1f, 1f);              // White

    [Header("Dimensions")]
    [SerializeField]
    private float baseWidth = 0.4f;
    [SerializeField]
    private float baseHeight = 0.02f;
    [SerializeField]
    private float housingWidth = 0.3f;
    [SerializeField]
    private float housingHeight = 0.08f;
    [SerializeField]
    private float leverRadius = 0.04f;
    [SerializeField]
    private float leverHeight = 0.15f;

    [Header("Label")]
    [SerializeField]
    private float labelFontSize = 40;
    [SerializeField]
    private float labelHeight = 0.35f;

    private GameObject leverObject;
    private Renderer leverRenderer;
    private Light indicatorLight;
    private SwitchController switchController;
    private TextMesh labelText;

    private void Awake()
    {
        switchController = GetComponent<SwitchController>();
    }

    /// <summary>
    /// Builds the complete switch visual model.
    /// </summary>
    public void BuildVisual()
    {
        // Remove original mesh (purple cube) from the main object
        RemoveOriginalMesh();

        // Clear existing children
        ClearExistingVisual();

        // Create base plate
        CreateBasePlate();

        // Create housing
        CreateHousing();

        // Create lever (this will be rotated by SwitchController)
        CreateLever();

        // Create frame decorations
        CreateFrameDetails();

        // Create indicator light
        CreateIndicatorLight();

        // Create screws/bolts
        CreateScrews();

        // Create label
        CreateLabel();

        Debug.Log($"[SwitchVisualBuilder] Built switch visual for {gameObject.name}");
    }

    private void ClearExistingVisual()
    {
        // Remove all child objects (but keep the main object)
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
    }

    private void RemoveOriginalMesh()
    {
        // Remove the original mesh (purple cube) from the main GameObject
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf != null) DestroyImmediate(mf);

        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null) DestroyImmediate(mr);
    }

    private void CreateBasePlate()
    {
        // Flat base plate
        GameObject basePlate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        basePlate.name = "BasePlate";
        basePlate.transform.SetParent(transform, false);
        basePlate.transform.localPosition = new Vector3(0f, -0.01f, 0f);
        basePlate.transform.localScale = new Vector3(baseWidth, baseHeight, baseWidth);
        ApplyMaterial(basePlate, baseColor);

        // Remove collider on base plate
        DestroyImmediate(basePlate.GetComponent<Collider>());
    }

    private void CreateHousing()
    {
        // Raised housing for the switch mechanism
        GameObject housing = GameObject.CreatePrimitive(PrimitiveType.Cube);
        housing.name = "Housing";
        housing.transform.SetParent(transform, false);
        housing.transform.localPosition = new Vector3(0f, housingHeight / 2f, 0f);
        housing.transform.localScale = new Vector3(housingWidth, housingHeight, housingWidth);
        ApplyMaterial(housing, housingColor);

        // Remove collider on housing
        DestroyImmediate(housing.GetComponent<Collider>());
    }

    private void CreateLever()
    {
        // Lever container (will be rotated)
        leverObject = new GameObject("Lever");
        leverObject.transform.SetParent(transform, false);
        leverObject.transform.localPosition = new Vector3(0f, housingHeight, 0f);

        // Lever shaft (cylinder)
        GameObject shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        shaft.name = "Shaft";
        shaft.transform.SetParent(leverObject.transform, false);
        shaft.transform.localPosition = new Vector3(0f, leverHeight / 2f, 0f);
        shaft.transform.localScale = new Vector3(leverRadius * 2f, leverHeight / 2f, leverRadius * 2f);
        ApplyMaterial(shaft, frameColor);
        DestroyImmediate(shaft.GetComponent<Collider>());

        // Lever knob (sphere at top)
        GameObject knob = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        knob.name = "Knob";
        knob.transform.SetParent(leverObject.transform, false);
        knob.transform.localPosition = new Vector3(0f, leverHeight + 0.02f, 0f);
        knob.transform.localScale = new Vector3(leverRadius * 3f, leverRadius * 3f, leverRadius * 3f);
        leverRenderer = knob.GetComponent<Renderer>();
        ApplyMaterial(knob, leverColor);
        DestroyImmediate(knob.GetComponent<Collider>());

        // Glow ring around knob (use flattened cylinder since Torus is not a built-in primitive)
        GameObject glowRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        glowRing.name = "GlowRing";
        glowRing.transform.SetParent(leverObject.transform, false);
        glowRing.transform.localPosition = new Vector3(0f, leverHeight + 0.02f, 0f);
        glowRing.transform.localScale = new Vector3(0.08f, 0.005f, 0.08f);
        ApplyMaterial(glowRing, glowColor);
        DestroyImmediate(glowRing.GetComponent<Collider>());
    }

    private void CreateFrameDetails()
    {
        // Top frame bar
        GameObject topBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        topBar.name = "TopBar";
        topBar.transform.SetParent(transform, false);
        topBar.transform.localPosition = new Vector3(0f, housingHeight + leverHeight + 0.05f, 0f);
        topBar.transform.localScale = new Vector3(housingWidth * 0.8f, 0.015f, housingWidth * 0.8f);
        ApplyMaterial(topBar, frameColor);
        DestroyImmediate(topBar.GetComponent<Collider>());

        // Side accent strips
        for (int i = 0; i < 4; i++)
        {
            GameObject strip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            strip.name = $"SideStrip_{i}";
            strip.transform.SetParent(transform, false);

            float angle = i * 90f;
            float offset = housingWidth * 0.45f;
            Vector3 pos = new Vector3(
                Mathf.Sin(angle * Mathf.Deg2Rad) * offset,
                housingHeight / 2f,
                Mathf.Cos(angle * Mathf.Deg2Rad) * offset
            );

            strip.transform.localPosition = pos;
            strip.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
            strip.transform.localScale = new Vector3(0.015f, housingHeight * 0.6f, 0.015f);
            ApplyMaterial(strip, indicatorColor);
            DestroyImmediate(strip.GetComponent<Collider>());
        }
    }

    private void CreateIndicatorLight()
    {
        // Small indicator light on the housing
        GameObject indicatorObj = new GameObject("IndicatorLight");
        indicatorObj.transform.SetParent(transform, false);
        indicatorObj.transform.localPosition = new Vector3(
            housingWidth * 0.35f,
            housingHeight + 0.01f,
            housingWidth * 0.35f
        );

        // Indicator mesh (small sphere)
        GameObject indicatorMesh = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        indicatorMesh.name = "IndicatorMesh";
        indicatorMesh.transform.SetParent(indicatorObj.transform, false);
        indicatorMesh.transform.localScale = new Vector3(0.03f, 0.03f, 0.03f);
        ApplyMaterial(indicatorMesh, indicatorColor);
        DestroyImmediate(indicatorMesh.GetComponent<Collider>());

        // Point light for glow effect
        indicatorLight = indicatorObj.AddComponent<Light>();
        indicatorLight.type = LightType.Point;
        indicatorLight.color = indicatorColor;
        indicatorLight.intensity = 2f;
        indicatorLight.range = 0.5f;
    }

    private void CreateScrews()
    {
        // Decorative screws at corners
        Vector3[] screwPositions = new Vector3[]
        {
            new Vector3(-housingWidth * 0.4f, housingHeight * 0.5f, -housingWidth * 0.4f),
            new Vector3(housingWidth * 0.4f, housingHeight * 0.5f, -housingWidth * 0.4f),
            new Vector3(-housingWidth * 0.4f, housingHeight * 0.5f, housingWidth * 0.4f),
            new Vector3(housingWidth * 0.4f, housingHeight * 0.5f, housingWidth * 0.4f),
        };

        foreach (var pos in screwPositions)
        {
            GameObject screw = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            screw.name = "Screw";
            screw.transform.SetParent(transform, false);
            screw.transform.localPosition = pos;
            screw.transform.localScale = new Vector3(0.02f, 0.005f, 0.02f);
            ApplyMaterial(screw, new Color(0.4f, 0.4f, 0.45f, 1f));
            DestroyImmediate(screw.GetComponent<Collider>());
        }
    }

    private void CreateLabel()
    {
        // Determine switch label from switchId
        string switchId = switchController != null ? switchController.switchId : "";
        string label = "开关 " + switchId;

        // Create text object
        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(transform, false);
        textObj.transform.localPosition = new Vector3(0f, housingHeight + leverHeight + labelHeight, 0f);
        textObj.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);

        labelText = textObj.AddComponent<TextMesh>();
        labelText.text = label;
        labelText.fontSize = (int)labelFontSize;
        labelText.characterSize = 0.15f;
        labelText.anchor = TextAnchor.MiddleCenter;
        labelText.alignment = TextAlignment.Center;
        labelText.color = labelColor;
        labelText.fontStyle = FontStyle.Bold;

        // Offset slightly forward so it's visible
        textObj.transform.localPosition += new Vector3(0f, 0f, -0.15f);
    }

    private void ApplyMaterial(GameObject obj, Color color)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            // Use HDRP/Lit shader for HDRP compatibility
            Shader hdrpShader = Shader.Find("HDRP/Lit");
            if (hdrpShader == null)
            {
                hdrpShader = Shader.Find("Standard"); // fallback
            }
            Material mat = new Material(hdrpShader);
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_Color", color);
            mat.SetFloat("_Metallic", 0.7f);
            mat.SetFloat("_Smoothness", 0.8f);
            renderer.material = mat;
        }
    }

    /// <summary>
    /// Updates the lever color based on switch state.
    /// Lever stays red; indicator light changes color.
    /// </summary>
    public void UpdateVisualState(bool isOn)
    {
        // Lever always stays red
        if (leverRenderer != null)
        {
            leverRenderer.material.color = leverColor;
        }

        if (indicatorLight != null)
        {
            indicatorLight.color = isOn ? glowColor : indicatorColor;
            indicatorLight.intensity = isOn ? 3f : 1.5f;
        }
    }
}
