using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Dad's Castle Rescue — level manager.
/// FULL 3-D NIGHTMARE EDITION (the user asked for 3-D and for all
/// creatures to be scary too): a dark haunted 3-D castle with
/// moonlight, fog, dead trees outside, stone floors, raised castle
/// walls, torch lighting and shadows. A perspective Camera follows
/// Dad in 3-D. Gameplay stays exactly the same as before.
/// 5 stages, 4 golden keys in each stage (20 in all).
/// Every stage ends with a different boss king (see CastleBoss.cs):
///   Stage 1 — Castle Gardens vs King Frog   (10 hits, hopping)
///   Stage 2 — The Great Hall  vs Lion King  (11 hits, prowling)
///   Stage 3 — Tiger Jungle    vs Tiger King (12 hits, fast dashing)
///   Stage 4 — The Castle Moat vs Shark King (13 hits, sliding / splashing)
///   Stage 5 — The Dragon Tower vs Nightmare Dragon King (20 hits, flying, fire puffs)
/// Each boss wears a golden crown and has a name-and-hearts health bar.
/// Dad beats a boss with a sword swing (SWORD button / X key) or by
/// jumping on its head.
/// The door / win zone only opens after the keys are collected AND
/// the boss is defeated. On the top of the Dragon Tower Dad finds
/// light fury waving, and the new ending plays (see EndingSequence.cs):
/// light fury climbs down from the tower, Dad grabs his daughter
/// (she rides on his shoulders), he carries her to the castle front
/// door, the door slides open, they walk out together, and then
/// THE END appears with the "Best Dad in the Whole Kingdom!" trophy.
/// STAGE 5 HEARTS: in Stage 5 (The Dragon Tower) Dad gets 15 hearts
/// instead of 10 — his max health rises to 15, full, when Stage 5
/// loads, and heart pickups and medkits heal up to 15 there.
/// Stages 1-4 stay at 10 hearts.
/// </summary>
public class CastleLevelManager : MonoBehaviour
{
    public static CastleLevelManager Instance { get; private set; }

    [Header("Stages (4 keys in every stage)")]
    public int[] keysPerLevel = { 4, 4, 4, 4, 4 };
    public string[] levelNames = { "Castle Gardens", "The Great Hall", "Tiger Jungle", "The Castle Moat", "The Dragon Tower" };

    [Header("Boss king in each stage")]
    public string[] bossNames = { "King Frog", "Lion King", "Tiger King", "Shark King", "Dragon King" };
    public int[] bossHits = { 10, 11, 12, 13, 20 };

    [Header("Full 3-D haunted castle scene")]
    public bool is3D = true;
    public bool hauntedCastle = true; // moonlight, fog, dead trees, torches
    public Transform cameraFollowTarget; // perspective Camera follows Dad
    public Light moonlight;              // pale moonlight directional light
    public float fogDensity = 0.02f;     // dark fog outside the castle

    [Header("Current stage (0 = Gardens, 1 = Great Hall, 2 = Tiger Jungle, 3 = Moat, 4 = Dragon Tower)")]
    public int levelIndex;

    public int keysCollected;
    public int keysTotal { get { return keysPerLevel[levelIndex]; } }
    public bool bossDefeated;
    public bool doorOpen;
    public bool levelComplete;

    [Header("The ending (Stage 5)")]
    public EndingSequence endingSequence; // plays the new ending — Dad grabs light fury, carries her to the front door, they walk out, THE END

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
        // Full 3-D haunted castle: dark fog, pale moonlight, torch light.
        // In the Unity scene, set this up with a perspective Camera that
        // follows Dad, stone floors, raised castle walls, torch point
        // lights, shadows, and dead trees outside in the fog.
        if (is3D && hauntedCastle)
        {
            RenderSettings.fog = true;
            RenderSettings.fogDensity = fogDensity;
            RenderSettings.fogColor = new Color(0.05f, 0.05f, 0.1f);
            if (moonlight != null) moonlight.color = new Color(0.7f, 0.8f, 1f);
        }
        // STAGE 5 HEARTS: in Stage 5 (The Dragon Tower) Dad gets
        // 15 hearts instead of 10! His max health rises to 15, full,
        // and heart pickups and medkits heal up to 15 there.
        // Stages 1-4 stay at 10 hearts. (All Awakes run before any
        // Start in Unity, so Dad's hearts are already set by now.)
        if (levelIndex == 4)
        {
            DadKnight dad = FindObjectOfType<DadKnight>();
            if (dad != null) dad.SetStageFiveHearts();
        }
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
        // The new ending! Light fury climbs down from the tower,
        // Dad grabs his daughter (she rides on his shoulders), he
        // carries her to the castle front door, the door slides open,
        // they walk out together — and then THE END appears with the
        // "Best Dad in the Whole Kingdom!" trophy.
        if (endingSequence == null) endingSequence = FindObjectOfType<EndingSequence>();
        if (endingSequence != null)
        {
            endingSequence.PlayEnding();
        }
        else
        {
            // No ending sequence in the scene — fall back to the old win screen.
            Debug.Log("Best Dad in the Whole Kingdom! Dad rescued light fury!");
        }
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
