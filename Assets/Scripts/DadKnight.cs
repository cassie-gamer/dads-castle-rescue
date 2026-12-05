using UnityEngine;

/// <summary>
/// Dad's Castle Rescue — Dad the Brave Knight.
/// Dad runs and jumps across the castle platforms to rescue light fury
/// from the top of the tallest tower. Works with keyboard (arrows / WASD
/// + Space) and with on-screen touch buttons (call MoveLeft/MoveRight/
/// Jump from UI buttons). Friendly game: no scary enemies.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class DadKnight : MonoBehaviour
{
    [Header("Movement")]
    public float runSpeed = 7f;
    public float jumpForce = 13f;
    public float coyoteTime = 0.12f;

    [Header("Health — FULL health, 10 hearts!")]
    // Dad now has full health with 10 hearts, exactly as the player
    // asked for: he starts every game — and every retry — with all
    // 10 hearts full, and heart pickups heal him up toward 10.
    // (Awake() sets hearts = maxHearts, so a level restart after
    // losing all hearts also starts him back at a full 10.)
    // In Stage 5 (The Dragon Tower) he gets 15 hearts instead —
    // see SetStageFiveHearts(), called by CastleLevelManager.
    public int maxHearts = 10;
    public int hearts = 10;

    [Header("Stage 5 hearts — 15 instead of 10!")]
    public int stage5MaxHearts = 15;

    [Header("Magic shield")]
    public float shieldTime = 5f;
    public bool hasShield;

    [Header("The ending — carrying light fury")]
    // During the new ending Dad grabs his daughter and she rides on
    // his shoulders while he carries her to the castle front door.
    // controlsLocked stops the player steering Dad while the ending
    // plays out (EndingSequence moves him instead).
    public bool controlsLocked;
    public Transform shoulderAnchor; // where light fury sits while riding on Dad's shoulders
    public bool carryingDaughter;

    [Header("Dad cheers")]
    public string[] dadCheers = {
        "I'm coming, light fury!",
        "Hold on — Dad is on his way!",
        "Nothing stops a brave dad!",
        "Almost there, my little hero!"
    };

    Rigidbody2D rb;
    float moveInput;       // -1, 0, 1 (keyboard or touch buttons)
    float lastGroundedTime;
    float shieldTimer;
    bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hearts = maxHearts;
    }

    void Update()
    {
        // During the ending Dad is carried along by the scripted
        // ending instead — the player does not steer him then.
        if (controlsLocked) return;

        // Keyboard steering (touch buttons set moveInput instead).
        float keys = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(keys) > 0.01f) moveInput = keys;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            Jump();

        if (isGrounded) lastGroundedTime = Time.time;

        if (hasShield)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0f) hasShield = false;
        }

        // Face the way Dad is running.
        if (moveInput > 0.01f) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < -0.01f) transform.localScale = new Vector3(-1, 1, 1);
    }

    void FixedUpdate()
    {
        // During the ending the EndingSequence moves Dad instead.
        if (controlsLocked)
        {
            rb.velocity = Vector2.zero;
            return;
        }
        rb.velocity = new Vector2(moveInput * runSpeed, rb.velocity.y);
    }

    // --- Touch-button controls (wire these to the on-screen buttons) ---
    public void MoveLeft()  { moveInput = -1f; }
    public void MoveRight() { moveInput = 1f; }
    public void StopMoving() { moveInput = 0f; }

    public void Jump()
    {
        if (Time.time - lastGroundedTime <= coyoteTime)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            lastGroundedTime = -99f;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = false;
    }

    /// <summary>Called when a barrel or slime bumps into Dad.</summary>
    public void TakeHit()
    {
        if (hasShield) return; // The magic shield protects Dad.
        hearts = Mathf.Max(0, hearts - 1);
        if (hearts <= 0) CastleLevelManager.Instance.RestartLevel();
    }

    public void HealHeart()
    {
        hearts = Mathf.Min(maxHearts, hearts + 1);
    }

    /// <summary>
    /// A medkit fully heals Dad — back to ALL his hearts, no matter
    /// how many hearts he had lost. (The user asked for it: after
    /// Dad defeats a creature, he gets a medkit that fully heals him.)
    /// In Stage 5 that means a full 15 hearts, because maxHearts is 15 there.
    /// </summary>
    public void FullHeal()
    {
        hearts = maxHearts;
    }

    /// <summary>
    /// Stage 5 (The Dragon Tower) gives Dad 15 hearts instead of 10!
    /// Called by CastleLevelManager when Stage 5 loads. Dad's max
    /// health rises to 15, FULL — and heart pickups (HealHeart) and
    /// medkits (FullHeal) heal up to 15 there, because they both cap
    /// at maxHearts. Stages 1-4 stay at 10 hearts.
    /// </summary>
    public void SetStageFiveHearts()
    {
        maxHearts = stage5MaxHearts;
        hearts = maxHearts;
    }

    public void GiveShield()
    {
        hasShield = true;
        shieldTimer = shieldTime;
    }

    /// <summary>
    /// The new ending: Dad grabs his daughter and she rides on his
    /// shoulders while he carries her to the castle front door.
    /// Called by EndingSequence when Dad reaches light fury.
    /// </summary>
    public void CarryDaughter(Transform daughter)
    {
        carryingDaughter = true;
        if (daughter == null) return;
        if (shoulderAnchor != null)
        {
            daughter.SetParent(shoulderAnchor);
            daughter.localPosition = Vector3.zero;
        }
        else
        {
            // No shoulder anchor in the scene — keep her just above Dad.
            daughter.SetParent(transform);
            daughter.localPosition = new Vector3(0f, 1.2f, 0f);
        }
    }

    /// <summary>Light fury hops off Dad's shoulders (after they walk out).</summary>
    public void StopCarryingDaughter(Transform daughter)
    {
        carryingDaughter = false;
        if (daughter != null) daughter.SetParent(null);
    }

    public string RandomCheer()
    {
        return dadCheers[Random.Range(0, dadCheers.Length)];
    }
}
