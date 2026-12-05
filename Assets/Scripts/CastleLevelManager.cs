using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Dad's Castle Rescue — level manager.
/// 5 stages, 4 golden keys in each stage (20 in all).
/// Every stage ends with a different boss king (see CastleBoss.cs):
///   Stage 1 — Castle Gardens vs King Frog   (3 hits, hopping)
///   Stage 2 — The Great Hall  vs Lion King  (3 hits, prowling)
///   Stage 3 — Tiger Jungle    vs Tiger King (4 hits, fast dashing)
///   Stage 4 — The Castle Moat vs Shark King (4 hits, sliding / splashing)
///   Stage 5 — The Dragon Tower vs Dragon King (5 hits, flying, fire puffs)
/// Each boss wears a golden crown and has a name-and-hearts health bar.
/// Dad beats a boss with a sword swing (SWORD button / X key) or by
/// jumping on its head.
/// The door / win zone only opens after the keys are collected AND
/// the boss is defeated. On the top of the Dragon Tower Dad finds
/// light fury waving, and the game ends with hugs and a
/// "Best Dad in the Whole Kingdom!" trophy.
/// </summary>
public class CastleLevelManager : MonoBehaviour
{
    public static CastleLevelManager Instance { get; private set; }

    [Header("Stages (4 keys in every stage)")]
    public int[] keysPerLevel = { 4, 4, 4, 4, 4 };
    public string[] levelNames = { "Castle Gardens", "The Great Hall", "Tiger Jungle", "The Castle Moat", "The Dragon Tower" };

    [Header("Boss king in each stage")]
    public string[] bossNames = { "King Frog", "Lion King", "Tiger King", "Shark King", "Dragon King" };
    public int[] bossHits = { 3, 3, 4, 4, 5 };

    [Header("Current stage (0 = Gardens, 1 = Great Hall, 2 = Tiger Jungle, 3 = Moat, 4 = Dragon Tower)")]
    public int levelIndex;

    public int keysCollected;
    public int keysTotal { get { return keysPerLevel[levelIndex]; } }
    public bool bossDefeated;
    public bool doorOpen;
    public bool levelComplete;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        keysCollected = 0;
        bossDefeated = false;
        doorOpen = false;
        levelComplete = false;
    }

    /// <summary>Called by KeyCollector when Dad picks up a golden key.</summary>
    public void CollectKey()
    {
        if (levelComplete) return;
        keysCollected++;
        TryOpenDoor();
    }

    /// <summary>Called by CastleBoss when Dad beats this stage's boss king.</summary>
    public void BossDefeated()
    {
        if (levelComplete) return;
        bossDefeated = true;
        TryOpenDoor();
    }

    /// <summary>
    /// The door / win zone only opens after BOTH are done:
    /// all 4 keys collected AND the boss defeated.
    /// </summary>
    void TryOpenDoor()
    {
        if (keysCollected >= keysTotal && bossDefeated)
        {
            doorOpen = true;
            CompleteLevel();
        }
    }

    void CompleteLevel()
    {
        levelComplete = true;

        if (levelIndex >= 4)
        {
            // The rescue! Light fury is waving at the top of the tower.
            WinGame();
        }
        else
        {
            // Unlock the door up and move Dad to the next stage.
            levelIndex++;
            SceneManager.LoadScene("Level" + (levelIndex + 1));
        }
    }

    void WinGame()
    {
        // Show the win screen: hugs, confetti and the trophy.
        // Hook your win UI up here, e.g. winPanel.SetActive(true).
        Debug.Log("Best Dad in the Whole Kingdom! Dad rescued light fury!");
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public string CurrentLevelName()
    {
        return levelNames[levelIndex];
    }

    public string CurrentBossName()
    {
        return bossNames[levelIndex];
    }

    public int TotalKeysInGame()
    {
        int total = 0;
        foreach (int k in keysPerLevel) total += k;
        return total; // 20
    }
}
