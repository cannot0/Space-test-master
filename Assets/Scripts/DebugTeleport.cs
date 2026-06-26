using UnityEngine;

/// <summary>
/// Debug cheat: press T to teleport player to a target position.
/// Attach to ANY object in the scene (e.g. Main Camera, GameManager, etc.).
/// Automatically finds the player root at runtime.
/// Disable or remove before release build.
/// </summary>
public class DebugTeleport : MonoBehaviour
{
    [Header("Teleport Target")]
    [SerializeField]
    private Vector3 targetPosition = new Vector3(15.1f, 4.2f, -41.5f);

    [Header("Settings")]
    [SerializeField]
    private KeyCode teleportKey = KeyCode.T;

    private Transform playerRoot;
    private CharacterController characterController;

    private void Update()
    {
        if (Input.GetKeyDown(teleportKey))
        {
            Teleport();
        }
    }

    private void FindPlayer()
    {
        if (playerRoot != null)
        {
            return;
        }

        // Method 1: Find by CharacterController
        CharacterController cc = FindObjectOfType<CharacterController>();
        if (cc != null)
        {
            playerRoot = cc.transform;
            characterController = cc;
            Debug.Log($"[DebugTeleport] Found player via CharacterController: {playerRoot.name}");
            return;
        }

        // Method 2: Find PlayerCamera and go up to root
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            // Walk up to root
            Transform t = mainCam.transform;
            while (t.parent != null)
            {
                t = t.parent;
            }

            playerRoot = t;
            Debug.Log($"[DebugTeleport] Found player via Camera.main root: {playerRoot.name}");
            return;
        }

        // Method 3: Find by name
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null)
        {
            playerRoot = playerObj.transform;
            Debug.Log($"[DebugTeleport] Found player by name: {playerRoot.name}");
        }
    }

    private void Teleport()
    {
        FindPlayer();

        if (playerRoot == null)
        {
            Debug.LogWarning("[DebugTeleport] Could not find player! Press T again after player spawns.");
            return;
        }

        // CharacterController must be disabled before changing position
        if (characterController != null)
        {
            characterController.enabled = false;
        }

        playerRoot.position = targetPosition;

        if (characterController != null)
        {
            characterController.enabled = true;
        }

        Debug.Log($"[DebugTeleport] Teleported '{playerRoot.name}' to {targetPosition}");
    }
}
