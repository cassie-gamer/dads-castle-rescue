// ScaryCreatures3D.cs
// Dad's Castle Rescue — FULL 3-D NIGHTMARE EDITION.
// ALL creatures are scary too, as the user asked. Not just the bosses:
// the slimes and the barrels in every stage are now nightmare creatures.
//
//   * Scary slimes: dark fanged blobs with ONE giant glowing eye and
//     spikes on their backs. They bounce gently (they never hurt Dad —
//     they are scary to look at, not to touch), just like the friendly
//     bouncy slimes in the web version.
//   * Spiked barrels: the rolling barrels now have sharp spikes all
//     around them. They still roll down the platforms and cost Dad a
//     heart if they hit him, unless he has a magic shield.
//
// THE SCARY SLIMES CAN BE DEFEATED NOW! (the user asked for it)
// Dad can beat a slime with a sword swing (SWORD button / X key) or
// by jumping on its head — 2 hits and the slime pops! When a slime
// is defeated, a medkit drops: grab it and Dad is FULLY healed back
// to all 10 hearts. Boss kings drop a medkit too (see CastleBoss).
//
// THE SCARY SLIMES CHASE DAD TOO! (the user asked for it)
// When Dad gets near a slime, it stops bouncing in place — it hops
// TOWARD him and turns to face him, its giant glowing eye locked
// on Dad. Step away and it goes back to bouncing in place.
//
// 3-D look: dark materials with a glowing emissive eye, pointy cones
// for fangs/spikes, and a wobbling squash-and-stretch bounce so the
// slimes still feel bouncy and fun underneath the scary face.

using UnityEngine;

public class ScaryCreatures3D : MonoBehaviour
{
    [Header("What creature is this?")]
    public bool isSlime = true;      // false = spiked barrel
    public Color slimeColor = new Color(0.05f, 0.05f, 0.12f); // dark blob
    public Color eyeGlowColor = Color.red; // one giant glowing eye

    [Header("Slime bounce")]
    public float bounceHeight = 1.2f;
    public float bounceSpeed = 2f;

    [Header("Beating a slime — sword or stomp!")]
    public int hitsToBeatSlime = 2; // 2 sword hits or 2 stomps and the slime pops!
    public int hitsLeft;
    public bool isDefeated = false;

    [Header("Slime chase — the slimes chase Dad too!")]
    public float chaseRange = 6f;     // a slime chases Dad when he gets this close
    public float chaseSpeed = 2.5f;   // how fast it hops after Dad
    public bool isChasing = false;    // true while it is hunting Dad

    [Header("Spiked barrel")]
    public float rollSpeed = 3f;
    public int spikeCount = 8;

    private Vector3 startPos;
    private float bounceTimer;
    private Transform dad; // Dad the Brave Knight — the slimes chase HIM!

    void Start()
    {
        startPos = transform.position;
        hitsLeft = hitsToBeatSlime;
        isDefeated = false;
        var dadObject = GameObject.FindWithTag("Player");
        if (dadObject != null) dad = dadObject.transform;
    }

    void Update()
    {
        if (isDefeated) return;
        if (isSlime)
        {
            // Is Dad close enough to chase? The slime's giant glowing
            // eye locks onto him — and it hops TOWARD him!
            if (dad != null)
            {
                float distanceToDad = Vector3.Distance(transform.position, dad.position);
                isChasing = distanceToDad <= chaseRange;
            }

            if (isChasing && dad != null)
            {
                ChaseDad();
            }
            else
            {
                // No Dad nearby — bounce in place with a
                // squash-and-stretch wobble, like before.
                bounceTimer += Time.deltaTime * bounceSpeed;
                float y = Mathf.Abs(Mathf.Sin(bounceTimer)) * bounceHeight;
                transform.position = startPos + Vector3.up * y;
                float squash = 1f + Mathf.Sin(bounceTimer * 2f) * 0.08f;
                transform.localScale = new Vector3(squash, 1f / squash, squash);
            }
        }
        else
        {
            // Spiked barrel rolls along the platform.
            transform.Translate(Vector3.forward * rollSpeed * Time.deltaTime);
            transform.Rotate(Vector3.right, rollSpeed * 60f * Time.deltaTime);
        }
    }

    /// <summary>
    /// The scary slime hops toward Dad and turns to face him,
    /// its giant glowing eye locked on him. Scary — but it still
    /// never hurts Dad, it only bounces him gently.
    /// </summary>
    void ChaseDad()
    {
        Vector3 toDad = dad.position - transform.position;
        Vector3 flatToDad = new Vector3(toDad.x, 0f, toDad.z);
        if (flatToDad.sqrMagnitude > 0.01f)
        {
            // Turn to face Dad.
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(flatToDad.normalized),
                Time.deltaTime * 6f);
            // Hop toward Dad, bouncing as it goes.
            bounceTimer += Time.deltaTime * bounceSpeed * 1.5f;
            float y = Mathf.Abs(Mathf.Sin(bounceTimer)) * bounceHeight;
            Vector3 hopStep = flatToDad.normalized * chaseSpeed * Time.deltaTime;
            transform.position = new Vector3(
                transform.position.x + hopStep.x,
                startPos.y + y,
                transform.position.z + hopStep.z);
            float squash = 1f + Mathf.Sin(bounceTimer * 2f) * 0.08f;
            transform.localScale = new Vector3(squash, 1f / squash, squash);
        }
    }

    /// <summary>Called when Dad's sword swing hits the slime.</summary>
    public void SwordHit()
    {
        TakeHit();
    }

    /// <summary>Called when Dad jumps on the slime's head.</summary>
    public void Stomp()
    {
        TakeHit();
    }

    void TakeHit()
    {
        if (!isSlime || isDefeated) return;
        hitsLeft--;
        if (hitsLeft <= 0)
        {
            isDefeated = true;
            Debug.Log("Scary slime defeated! A medkit dropped!");
            // A medkit drops where the slime popped — grab it and
            // Dad is fully healed back to all 10 hearts!
            MedKit.SpawnMedKit(transform.position);
            gameObject.SetActive(false);
        }
    }

    // A spiked barrel hurts Dad on touch. A scary slime does NOT hurt
    // Dad — if Dad lands on top of it, that is a stomp and the slime
    // takes a hit; otherwise it only bounces him gently, like before.
    void OnCollisionEnter(Collision collision)
    {
        var dadKnight = collision.gameObject.GetComponent<DadKnight>();
        if (dadKnight == null) return;
        if (isSlime)
        {
            // Dad landing on top of the slime = a stomp!
            if (collision.gameObject.transform.position.y > transform.position.y + 0.3f)
                Stomp();
            return;
        }
        dadKnight.TakeHit();
    }
}
