using System;
using UnityEngine;

public class SwitchController : InteractableBase
{
    public string switchId;
    public PowerSequencePuzzle powerPuzzle;
    public Transform switchTransform;
    public Vector3 onEulerAngles = new Vector3(-35f, 0f, 0f);
    public Vector3 offEulerAngles = new Vector3(35f, 0f, 0f);
    public bool useCustomVisual = true;

    [Header("Position Override")]
    [Tooltip("If enabled, the switch will be moved to worldPosition on startup")]
    public bool overridePosition = false;
    public Vector3 worldPosition;

    [Header("Default Positions")]
    [SerializeField]
    private Vector3 switchAPosition = new Vector3(16.17f, 3.11f, 23.985f);
    [SerializeField]
    private Vector3 switchBPosition = new Vector3(19.17f, 3.11f, 23.985f);
    [SerializeField]
    private Vector3 switchCPosition = new Vector3(22.17f, 3.11f, 23.985f);

    public bool IsOn { get; private set; }

    public event Action<SwitchController, bool> OnSwitchChanged;

    [ContextMenu("Save Current Position")]
    private void SaveCurrentPosition()
    {
        worldPosition = transform.position;
        overridePosition = true;
        Debug.Log($"[SwitchController] {switchId}: Saved position {worldPosition}");
    }

    private Vector3 GetDefaultPosition()
    {
        if (switchId == "A") return switchAPosition;
        if (switchId == "B") return switchBPosition;
        if (switchId == "C") return switchCPosition;
        return Vector3.zero;
    }

    private Quaternion initialLocalRotation;
    private SwitchVisualBuilder visualBuilder;

    private void Awake()
    {
        // Only apply position if override is enabled
        if (overridePosition)
        {
            transform.position = worldPosition;
        }

        if (switchTransform == null)
        {
            switchTransform = transform;
        }

        initialLocalRotation = switchTransform.localRotation;

        // Setup custom visual if enabled
        if (useCustomVisual)
        {
            SetupCustomVisual();
        }

        ApplyVisualState();
    }

    public void SetState(bool value)
    {
        if (IsOn == value)
        {
            return;
        }

        IsOn = value;
        ApplyVisualState();

        if (OnSwitchChanged != null)
        {
            OnSwitchChanged(this, IsOn);
        }
    }

    public void Toggle()
    {
        SetState(!IsOn);

        if (powerPuzzle == null)
        {
            Debug.LogWarning(
                "SwitchController has no PowerSequencePuzzle reference.",
                this);
            return;
        }

        powerPuzzle.SubmitSwitch(switchId);
    }

    protected override void OnInteract(GameObject interactor)
    {
        Toggle();
    }

    private void SetupCustomVisual()
    {
        // Get or add SwitchVisualBuilder
        visualBuilder = GetComponent<SwitchVisualBuilder>();
        if (visualBuilder == null)
        {
            visualBuilder = gameObject.AddComponent<SwitchVisualBuilder>();
        }

        // Build the visual model
        visualBuilder.BuildVisual();
    }

    private void ApplyVisualState()
    {
        if (switchTransform == null)
        {
            return;
        }

        switchTransform.localRotation = initialLocalRotation *
            Quaternion.Euler(IsOn ? onEulerAngles : offEulerAngles);

        // Update custom visual state
        if (visualBuilder != null)
        {
            visualBuilder.UpdateVisualState(IsOn);
        }
    }
}
