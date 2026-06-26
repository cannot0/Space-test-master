using UnityEngine;

/// <summary>
/// Bridges the old Puzzle/AlarmPuzzle system with GameManager.
/// Attach to the same object that has AlarmPuzzle (e.g. AlarmController).
/// When the old puzzle completes, this calls GameManager.SolvePuzzle() to register it.
/// </summary>
public class GameManagerPuzzleBridge : MonoBehaviour
{
    [Header("Puzzle ID to register with GameManager")]
    [SerializeField]
    private string puzzleId = "AlarmPuzzle";

    private Puzzle puzzle;
    private bool hasRegistered;

    private void Start()
    {
        puzzle = GetComponent<Puzzle>();

        Debug.Log($"[Bridge] Start on '{gameObject.name}', puzzleId='{puzzleId}'");
        Debug.Log($"[Bridge] Puzzle component found: {puzzle != null}");
        Debug.Log($"[Bridge] GameManager.Instance exists: {GameManager.Instance != null}");

        if (puzzle != null)
        {
            Debug.Log($"[Bridge] Puzzle.solved at Start: {puzzle.solved}");
        }
    }

    private void Update()
    {
        if (hasRegistered)
        {
            return;
        }

        if (puzzle == null)
        {
            return;
        }

        // Check if the old puzzle system marked this as solved
        if (puzzle.solved)
        {
            Debug.Log($"[Bridge] Detected puzzle.solved == true, attempting to register '{puzzleId}'");
            RegisterWithGameManager();
        }
    }

    /// <summary>
    /// Call this manually from other scripts if automatic detection doesn't work.
    /// </summary>
    public void ForceRegister()
    {
        Debug.Log($"[Bridge] ForceRegister called for '{puzzleId}'");
        RegisterWithGameManager();
    }

    private void RegisterWithGameManager()
    {
        if (hasRegistered)
        {
            Debug.Log($"[Bridge] Already registered, skipping.");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("[Bridge] GameManager.Instance is null! Is there a GameManager in the scene?");
            return;
        }

        Debug.Log($"[Bridge] GameManager state: {GameManager.Instance.CurrentGameState}");
        Debug.Log($"[Bridge] PowerPuzzle solved: {GameManager.Instance.IsPuzzleSolved("PowerPuzzle")}");
        Debug.Log($"[Bridge] AlarmPuzzle solved: {GameManager.Instance.IsPuzzleSolved("AlarmPuzzle")}");
        Debug.Log($"[Bridge] PasswordPuzzle solved: {GameManager.Instance.IsPuzzleSolved("PasswordPuzzle")}");

        if (GameManager.Instance.IsPuzzleSolved(puzzleId))
        {
            hasRegistered = true;
            Debug.Log($"[Bridge] '{puzzleId}' already registered with GameManager.");
            return;
        }

        GameManager.Instance.SolvePuzzle(puzzleId);

        if (GameManager.Instance.IsPuzzleSolved(puzzleId))
        {
            hasRegistered = true;
            Debug.Log($"[Bridge] SUCCESS: Registered '{puzzleId}' with GameManager.");
        }
        else
        {
            Debug.LogError(
                $"[Bridge] FAILED: GameManager rejected '{puzzleId}'. " +
                $"GameState={GameManager.Instance.CurrentGameState}, " +
                $"PowerSolved={GameManager.Instance.IsPuzzleSolved("PowerPuzzle")}, " +
                $"AlarmSolved={GameManager.Instance.IsPuzzleSolved("AlarmPuzzle")}");
        }
    }
}
