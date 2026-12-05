using UnityEngine;

/// <summary>
/// Dad's Castle Rescue — the 5 boss kings.
/// FULL 3-D NIGHTMARE EDITION: every boss is now a huge scary 3-D
/// monster — bulging glowing red eyes, needle fangs, horns, claws and
/// a roar — so scary they give you nightmares (the user asked for it!).
/// Every stage ends with a different boss wearing a golden crown.
/// Dad beats a boss with a sword swing (SWORD button / X key) or by
/// jumping on its head. Each hit takes away one heart from the boss.
/// The door / win zone only opens after the boss is defeated AND
/// all 4 golden keys in that stage are collected (see
/// CastleLevelManager — it waits for both).
///
///   Stage 1 — Castle Gardens vs King Frog   (10 hits, hopping)
///   Stage 2 — The Great Hall vs Lion King  (11 hits, prowling)
///   Stage 3 — Tiger Jungle   vs Tiger King (12 hits, fast dashing)
///   Stage 4 — The Castle Moat vs Shark King (13 hits, sliding / splashing)
///   Stage 5 — The Dragon Tower vs Nightmare Dragon King — Strongest of All
///              (20 hits, flying, fire puffs)
/// ALL the animal bosses are now stronger than ever — bigger and
/// faster — and the Nightmare Dragon King is the strongest of all,
/// stronger than anything else. Dad can still beat them all with
/// his sword or by jumping on their heads; the Dragon King swoops
/// low enough for Dad to reach him.
/// </summary>
public class CastleBoss : MonoBehaviour
{
    public enum BossKing
    {
        KingFrog,   // Stage 1 — Castle Gardens
        LionKing,   // Stage 2 — The Great Hall
        TigerKing,  // Stage 3 — Tiger Jungle
        SharkKing,  // Stage 4 — The Castle Moat
        DragonKing  // Stage 5 — The Dragon Tower
    }

    [Header("Which boss is this?")]
    public BossKing king = BossKing.KingFrog;

    [Header("Boss look")]
    public string bossName = "King Frog";
    public bool wearsGoldenCrown = true; // every boss king wears one!

    [Header("Nightmare 3-D look — scary on purpose!")]
    public bool isScary3D = true;
    public Color eyeGlowColor = Color.red; // bulging glowing red eyes
    public bool hasClaws = true;
    public bool hasHorns = false;   // Dragon King: true
    public bool hasWings = false;   // Dragon King: true, torn wings
    public bool hasSpikedMane = false; // Lion King: true
    public int rowsOfTeeth = 1;     // Shark King: 3 rows of razor teeth
    public float scaryScale = 3f;   // huge — much bigger than Dad
    public AudioClip roarClip;      // scary roar when the fight starts

    [Header("Health — hearts shown in the name-and-hearts bar")]
    public int hitsToBeat = 10; // set per boss in Start(): 10 / 11 / 12 / 13 / 20
    public int hitsRemaining;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float hopHeight = 1.5f;      // King Frog
    public float dashSpeed = 6f;        // Tiger King
    public float flyHeight = 3f;        // Dragon King
    public float firePuffEverySeconds = 2f; // Dragon King

    public bool IsDefeated { get; private set; }

    float moveTimer;
    float fireTimer;
    bool movingRight = true;

    void Start()
    {
        // Hits per boss, exactly as the player asked for —
        // the animals are stronger than ever, and the dragon is
        // the strongest of all: Frog 10, Lion 11, Tiger 12,
        // Shark 13, Nightmare Dragon King 20.
        // Scary 3-D traits, exactly as the player asked for:
        // Frog: bulging red eyes + needle teeth. Lion: spiked mane + fangs.
        // Tiger: saber fangs + dash. Shark: 3 rows of razor teeth.
        // Dragon: colossal, flying, horns, torn wings, glowing fire nostrils.
        switch (king)
        {
            case BossKing.KingFrog:  hitsToBeat = 10; bossName = "King Frog";   rowsOfTeeth = 1; moveSpeed = 3f; scaryScale = 3.5f; break;
            case BossKing.LionKing:  hitsToBeat = 11; bossName = "Lion King";   hasSpikedMane = true; rowsOfTeeth = 1; moveSpeed = 3.5f; scaryScale = 3.5f; break;
            case BossKing.TigerKing: hitsToBeat = 12; bossName = "Tiger King";  rowsOfTeeth = 1; dashSpeed = 9f; scaryScale = 4f; break;
            case BossKing.SharkKing: hitsToBeat = 13; bossName = "Shark King";  rowsOfTeeth = 3; moveSpeed = 4f; scaryScale = 4f; break;
            case BossKing.DragonKing: hitsToBeat = 20; bossName = "Nightmare Dragon King — Strongest of All"; hasHorns = true; hasWings = true; rowsOfTeeth = 2; moveSpeed = 5f; scaryScale = 5f; flyHeight = 1.8f; break;
        }
        hitsRemaining = hitsToBeat;
        IsDefeated = false;
        // Make the boss huge in 3-D, and let out a scary roar.
        if (isScary3D) transform.localScale = Vector3.one * scaryScale;
        var roar = GetComponent<AudioSource>();
        if (roar == null) roar = gameObject.AddComponent<AudioSource>();
        if (roarClip != null) roar.PlayOneShot(roarClip);
        UpdateHealthBar();
    }

    void Update()
    {
        if (IsDefeated) return;
        moveTimer += Time.deltaTime;

        switch (king)
        {
            case BossKing.KingFrog:
                Hop(); // big hops back and forth
                break;
            case BossKing.LionKing:
                Prowl(); // slow, proud prowling
                break;
            case BossKing.TigerKing:
                Dash(); // fast dashes, then a pause
                break;
            case BossKing.SharkKing:
                SlideAndSplash(); // slides along the moat, splashing
                break;
            case BossKing.DragonKing:
                Fly(); // flies up high, puffs little fires
                fireTimer += Time.deltaTime;
                if (fireTimer >= firePuffEverySeconds)
                {
                    fireTimer = 0f;
                    FirePuff();
                }
                break;
        }
    }

    void Hop()
    {
        // Hop every second: up, then sideways.
        if (moveTimer >= 1f)
        {
            moveTimer = 0f;
            movingRight = !movingRight;
            transform.position += Vector3.up * hopHeight;
            transform.position += (movingRight ? Vector3.right : Vector3.left) * moveSpeed * 0.5f;
        }
    }

    void Prowl()
    {
        transform.position += (movingRight ? Vector3.right : Vector3.left) * moveSpeed * Time.deltaTime;
        if (moveTimer >= 3f) { moveTimer = 0f; movingRight = !movingRight; }
    }

    void Dash()
    {
        // Dash fast for 1 second, rest for 1 second, then turn around.
        float phase = moveTimer % 2f;
        if (phase < 1f)
            transform.position += (movingRight ? Vector3.right : Vector3.left) * dashSpeed * Time.deltaTime;
        else if (moveTimer >= 4f)
        {
            moveTimer = 0f;
            movingRight = !movingRight;
        }
    }

    void SlideAndSplash()
    {
        transform.position += (movingRight ? Vector3.right : Vector3.left) * moveSpeed * 1.5f * Time.deltaTime;
        if (moveTimer >= 2f)
        {
            moveTimer = 0f;
            movingRight = !movingRight;
            Debug.Log(bossName + " splashes!"); // splash in the moat
        }
    }

    void Fly()
    {
        // The Nightmare Dragon King is huge and fast, but he swoops
        // LOW — down to about Dad's height — so Dad can still reach
        // him with sword swings and jump-on-head stomps.
        float y = flyHeight + Mathf.Sin(Time.time) * 0.5f;
        transform.position = new Vector3(
            transform.position.x + (movingRight ? moveSpeed : -moveSpeed) * Time.deltaTime,
            y, transform.position.z);
        if (moveTimer >= 3f) { moveTimer = 0f; movingRight = !movingRight; }
    }

    void FirePuff()
    {
        // Little friendly fire puffs — they warn Dad, they do not hurt
        // him on their own. Hook a puff prefab up here in the scene.
        Debug.Log(bossName + " puffs a little fire!");
    }

    /// <summary>Called when Dad's sword swing (SWORD button / X key) hits the boss.</summary>
    public void SwordHit()
    {
        TakeHit();
    }

    /// <summary>Called when Dad jumps on the boss's head.</summary>
    public void Stomp()
    {
        TakeHit();
    }

    void TakeHit()
    {
        if (IsDefeated) return;
        hitsRemaining--;
        UpdateHealthBar();

        if (hitsRemaining <= 0)
        {
            IsDefeated = true;
            Debug.Log(bossName + " is defeated! The crown falls off!");
            // Tell the level manager: this stage's boss is beaten.
            // The door only opens when the keys are collected too.
            if (CastleLevelManager.Instance != null)
                CastleLevelManager.Instance.BossDefeated();
        }
    }

    /// <summary>Name-and-hearts health bar, e.g. "King Frog ♥♥♥".</summary>
    public string HealthBarText()
    {
        string hearts = "";
        for (int i = 0; i < hitsRemaining; i++) hearts += "♥";
        return bossName + " " + hearts;
    }

    void UpdateHealthBar()
    {
        // Hook your health-bar UI up here, e.g. bossHealthText.text = HealthBarText();
        Debug.Log(HealthBarText());
    }
}

