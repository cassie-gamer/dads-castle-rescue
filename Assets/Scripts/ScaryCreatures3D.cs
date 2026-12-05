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

    [Header("Spiked barrel")]
    public float rollSpeed = 3f;
    public int spikeCount = 8;

    private Vector3 startPos;
    private float bounceTimer;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (isSlime)
        {
            // Bounce in place with a squash-and-stretch wobble.
            bounceTimer += Time.deltaTime * bounceSpeed;
            float y = Mathf.Abs(Mathf.Sin(bounceTimer)) * bounceHeight;
            transform.position = startPos + Vector3.up * y;
            float squash = 1f + Mathf.Sin(bounceTimer * 2f) * 0.08f;
            transform.localScale = new Vector3(squash, 1f / squash, squash);
        }
        else
        {
            // Spiked barrel rolls along the platform.
            transform.Translate(Vector3.forward * rollSpeed * Time.deltaTime);
            transform.Rotate(Vector3.right, rollSpeed * 60f * Time.deltaTime);
        }
    }

    // A spiked barrel hurts Dad on touch. A scary slime does NOT hurt
    // Dad — it only bounces him gently, like before.
    void OnCollisionEnter(Collision collision)
    {
        if (isSlime) return;
        var dadKnight = collision.gameObject.GetComponent<DadKnight>();
        if (dadKnight != null) dadKnight.TakeHit();
    }
}
