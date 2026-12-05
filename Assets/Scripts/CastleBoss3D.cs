// CastleBoss3D.cs
// Dad's Castle Rescue — FULL 3-D NIGHTMARE EDITION.
// All 5 boss kings are now huge scary 3-D monsters. The user asked for
// them to be so scary they give you nightmares, so each boss is big,
// dark, crowned, clawed, and roaring — but still friendly to play
// against: Dad beats them with his sword (SWORD button / X key) or by
// jumping on their head. No boss is unbeatable.
//
// Bosses (hit points match the web version):
//   Stage 1 — King Frog, 3 hits, bulging red eyes, needle teeth, huge hops
//   Stage 2 — Lion King, 3 hits, spiked mane, fangs, prowling pounce
//   Stage 3 — Tiger King, 4 hits, saber fangs, fast dash
//   Stage 4 — Shark King, 4 hits, three rows of razor teeth, sliding splash
//   Stage 5 — Dragon King, 5 hits, colossal, flying, horns, torn wings,
//              glowing fire nostrils
//
// 3-D setup notes (see CastleLevelManager.cs for the scene):
//   * Bosses are built from 3-D primitives (spheres, boxes, cones) with
//     dark materials, glowing red emissive eyes, and a golden crown.
//   * Use a perspective Camera with a follow script, stone floors,
//     raised castle walls, torch point lights, and a moonlight
//     directional light. Fog + dead trees outside make the castle
//     feel haunted, while the inside stays readable for a young player.

using UnityEngine;
using UnityEngine.UI;

public class CastleBoss3D : MonoBehaviour
{
    public enum BossKind { Frog, Lion, Tiger, Shark, Dragon }

    [Header("Which boss is this?")]
    public BossKind kind = BossKind.Frog;

    [Header("Nightmare look")]
    public string bossName = "King Frog";
    public int maxHits = 3;                 // 3 / 3 / 4 / 4 / 5
    public Color bodyColor = new Color(0.12f, 0.35f, 0.12f);
    public Color eyeGlowColor = Color.red;  // bulging glowing red eyes
    public float bossScale = 3f;            // huge — much bigger than Dad
    public bool hasHorns = false;
    public bool hasWings = false;
    public bool hasSpikedMane = false;
    public int rowsOfTeeth = 1;             // Shark King: 3

    [Header("Fight")]
    public int hitsLeft;
    public float moveSpeed = 2f;
    public float attackCooldown = 2f;
    public Slider healthBar;                // boss name + hearts bar in the HUD
    public AudioClip roarClip;              // scary roar when the fight starts

    private float attackTimer;
    private float invulnTimer;
    private bool isDead;
    private Rigidbody rb;
    private AudioSource audioSource;
    private Transform dad;
    private Vector3 startPos;

    void Start()
    {
        hitsLeft = maxHits;
        startPos = transform.position;
        transform.localScale = Vector3.one * bossScale;
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        dad = GameObject.FindWithTag("Player")?.transform;
        if (roarClip != null) audioSource.PlayOneShot(roarClip);
        UpdateHealthBar();
    }

    void Update()
    {
        if (isDead || dad == null) return;
        attackTimer -= Time.deltaTime;
        invulnTimer -= Time.deltaTime;

        // Face Dad, then move in the scary way each boss moves.
        Vector3 toDad = dad.position - transform.position;
        toDad.y = 0f;
        if (toDad.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(toDad),
                Time.deltaTime * 4f);

        float distance = toDad.magnitude;
        switch (kind)
        {
            case BossKind.Frog:
                // Huge hops towards Dad, then a pause.
                if (attackTimer <= 0f && distance > 2f)
                {
                    HopTowardsDad();
                    attackTimer = 1.6f;
                }
                break;
            case BossKind.Lion:
                // Prowls slowly, then pounces.
                transform.Translate(Vector3.forward * moveSpeed * 0.5f * Time.deltaTime);
                if (attackTimer <= 0f && distance < 6f)
                {
                    Pounce();
                    attackTimer = attackCooldown;
                }
                break;
            case BossKind.Tiger:
                // Fast dashing back and forth.
                transform.Translate(Vector3.forward * moveSpeed * 1.6f * Time.deltaTime);
                if (transform.position.x > startPos.x + 6f || transform.position.x < startPos.x - 6f)
                    transform.Rotate(0f, 180f, 0f);
                break;
            case BossKind.Shark:
                // Slides and splashes across the moat floor.
                transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
                if (Mathf.Abs(transform.position.x - startPos.x) > 5f)
                    transform.Rotate(0f, 180f, 0f);
                break;
            case BossKind.Dragon:
                // Flies in a circle above Dad, swooping down.
                transform.position = startPos + new Vector3(
                    Mathf.Sin(Time.time * 0.6f) * 5f,
                    3f + Mathf.Sin(Time.time * 1.2f) * 1.5f,
                    Mathf.Cos(Time.time * 0.6f) * 3f);
                break;
        }
    }

    void HopTowardsDad()
    {
        if (rb != null)
            rb.AddForce((Vector3.up * 5f + transform.forward * 4f), ForceMode.Impulse);
    }

    void Pounce()
    {
        if (rb != null)
            rb.AddForce((Vector3.up * 4f + transform.forward * 8f), ForceMode.Impulse);
    }

    // Dad's sword calls this. Jumping on the boss's head calls this too.
    public void TakeHit()
    {
        if (isDead || invulnTimer > 0f) return;
        hitsLeft--;
        invulnTimer = 0.5f; // short window so one swing can't count twice
        if (audioSource != null && roarClip != null) audioSource.PlayOneShot(roarClip);
        UpdateHealthBar();
        if (hitsLeft <= 0) Defeat();
    }

    void Defeat()
    {
        isDead = true;
        // Sparkle burst + fanfare happen in the web version; in Unity,
        // play a particle burst here and tell the level manager.
        var level = FindObjectOfType<CastleLevelManager>();
        if (level != null) level.OnBossDefeated();
        gameObject.SetActive(false);
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHits;
            healthBar.value = hitsLeft;
        }
    }

    // Touching the boss hurts Dad (unless he has a magic shield).
    void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;
        var dadKnight = collision.gameObject.GetComponent<DadKnight>();
        if (dadKnight != null) dadKnight.TakeHit();
    }
}
