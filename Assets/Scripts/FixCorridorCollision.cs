using UnityEngine;

/// <summary>
/// Fixes collision gaps at corridor corners by adding Box Colliders to Floor_Angle and Door objects.
/// Attach to any always-active GameObject.
/// </summary>
public class FixCorridorCollision : MonoBehaviour
{
    [Header("Box Collider Settings")]
    [SerializeField]
    private Vector3 boxSize = new Vector3(5f, 0.3f, 5f);
    [SerializeField]
    private Vector3 boxOffset = new Vector3(0f, -0.15f, 0f);

    private void Start()
    {
        FixFloorAngles();
        FixFloorNormals();
        FixDoorColliders();
    }

    private void FixFloorAngles()
    {
        // Find all Floor_Angle objects in the scene
        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        int fixedCount = 0;

        foreach (Transform t in allTransforms)
        {
            if (t.name.StartsWith("Floor_Angle"))
            {
                // Check if this object already has a BoxCollider
                BoxCollider existingBox = t.GetComponent<BoxCollider>();
                if (existingBox != null)
                {
                    continue; // Already has a BoxCollider, skip
                }

                // Add BoxCollider to fill the gap
                BoxCollider box = t.gameObject.AddComponent<BoxCollider>();
                box.size = boxSize;
                box.center = boxOffset;
                fixedCount++;

                Debug.Log($"[FixCorridorCollision] Added BoxCollider to: {t.name} at {t.position}");
            }
        }

        Debug.Log($"[FixCorridorCollision] Fixed {fixedCount} Floor_Angle objects.");

        // Remove any BoxColliders we previously added to Wall_Door objects
        RemoveWallDoorColliders();
    }

    private void RemoveWallDoorColliders()
    {
        // Remove the large BoxColliders we added to Wall_Door objects
        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        int removedCount = 0;

        foreach (Transform t in allTransforms)
        {
            if (t.name.StartsWith("Wall_Door"))
            {
                BoxCollider box = t.GetComponent<BoxCollider>();
                if (box != null && box.size.x > 5f) // Only remove large colliders we added
                {
                    Destroy(box);
                    removedCount++;
                    Debug.Log($"[FixCorridorCollision] Removed large BoxCollider from: {t.name}");
                }
            }
        }

        if (removedCount > 0)
        {
            Debug.Log($"[FixCorridorCollision] Removed {removedCount} large Wall_Door colliders.");
        }
    }

    private void FixFloorNormals()
    {
        // Find all MeshRenderers and check if they're on Floor objects
        MeshRenderer[] renderers = FindObjectsOfType<MeshRenderer>();
        int fixedCount = 0;

        foreach (MeshRenderer renderer in renderers)
        {
            GameObject obj = renderer.gameObject;
            string objName = obj.name;

            // Check if this is a floor object
            if (!objName.Contains("Floor"))
            {
                continue;
            }

            // Check and fix existing BoxColliders
            BoxCollider existingBox = obj.GetComponent<BoxCollider>();
            if (existingBox != null)
            {
                // Only fix disabled collider - don't modify size
                if (!existingBox.enabled)
                {
                    existingBox.enabled = true;
                    fixedCount++;
                    Debug.Log($"[FixCorridorCollision] Enabled BoxCollider on: {objName} (size: {existingBox.size})");
                }
            }
            else
            {
                // No collider at all - add one
                if (objName.Contains("Normal") || objName.Contains("Angle"))
                {
                    BoxCollider box = obj.AddComponent<BoxCollider>();
                    box.size = new Vector3(10f, 0.3f, 10f);
                    box.center = new Vector3(0f, -0.15f, 0f);
                    fixedCount++;
                    Debug.Log($"[FixCorridorCollision] Added BoxCollider to: {objName}");
                }
            }
        }

        Debug.Log($"[FixCorridorCollision] Fixed {fixedCount} floor objects.");
    }

    private void FixDoorColliders()
    {
        // Find all objects with DoorControl script
        DoorControl[] doorControls = FindObjectsOfType<DoorControl>();
        int fixedCount = 0;

        foreach (DoorControl door in doorControls)
        {
            // Check if this object already has a collider
            Collider existingCollider = door.GetComponent<Collider>();
            if (existingCollider != null)
            {
                continue; // Already has a collider, skip
            }

            // Add BoxCollider to the door object
            BoxCollider box = door.gameObject.AddComponent<BoxCollider>();
            box.size = new Vector3(3f, 4f, 1f); // Width, Height, Depth
            box.center = new Vector3(0f, 2f, 0f); // Center at door height
            fixedCount++;

            Debug.Log($"[FixCorridorCollision] Added BoxCollider to door: {door.name} at {door.transform.position}");
        }

        Debug.Log($"[FixCorridorCollision] Fixed {fixedCount} door objects.");
    }
}
