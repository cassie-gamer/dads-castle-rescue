using UnityEngine;

/// <summary>
/// Dad's Castle Rescue — the medkit (the user called it "Medicaid"!).
/// After Dad defeats a creature, he gets a medkit that FULLY heals him
/// back to all 10 hearts:
///   * Defeating a boss king drops a medkit (see CastleBoss / CastleBoss3D).
///   * Defeating a scary slime drops a medkit too (see ScaryCreatures3D —
///     slimes can now be beaten with a sword swing or a jump-on-head stomp).
/// Walk into the medkit (or touch it) and Dad is healed all the way back
/// to a full 10 hearts — no matter how many hearts he had lost.
/// The medkit floats and spins so Dad can spot it, with a white box,
/// a red cross and a little sparkle.
/// </summary>
public class MedKit : MonoBehaviour
{
    [Header("Full heal!")]
    public int healAmount = 10; // a medkit fully heals Dad — back to all 10 hearts

    [Header("Floating and spinning so Dad can spot it")]
    public float floatHeight = 0.5f;
    public float floatSpeed = 2f;
    public float spinSpeed = 90f;

    Vector3 startPos;
    float floatTimer;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Float up and down and spin, so the medkit is easy to see.
        floatTimer += Time.deltaTime * floatSpeed;
        transform.position = startPos + Vector3.up * (Mathf.Sin(floatTimer) * floatHeight);
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Drop a medkit where a creature was just defeated, so Dad can
    /// pick it up and heal fully back to all 10 hearts.
    /// </summary>
    public static MedKit SpawnMedKit(Vector3 position)
    {
        // A white box with a red cross, made from simple shapes.
        GameObject medkit = new GameObject("MedKit");
        medkit.transform.position = position + Vector3.up * 0.5f;

        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = "MedKitBox";
        box.transform.SetParent(medkit.transform, false);
        box.transform.localScale = new Vector3(0.8f, 0.6f, 0.4f);
        box.GetComponent<Renderer>().material.color = Color.white;

        GameObject crossUp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        crossUp.name = "RedCrossUp";
        crossUp.transform.SetParent(medkit.transform, false);
        crossUp.transform.localScale = new Vector3(0.15f, 0.45f, 0.42f);
        crossUp.GetComponent<Renderer>().material.color = Color.red;

        GameObject crossAcross = GameObject.CreatePrimitive(PrimitiveType.Cube);
        crossAcross.name = "RedCrossAcross";
        crossAcross.transform.SetParent(medkit.transform, false);
        crossAcross.transform.localScale = new Vector3(0.45f, 0.15f, 0.42f);
        crossAcross.GetComponent<Renderer>().material.color = Color.red;

        // A trigger so Dad can walk into it to heal.
        var trigger = medkit.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(1.2f, 1.2f, 1.2f);
        var trigger2D = medkit.AddComponent<BoxCollider2D>();
        trigger2D.isTrigger = true;
        trigger2D.size = new Vector2(1.2f, 1.2f);

        MedKit kit = medkit.AddComponent<MedKit>();
        Debug.Log("A medkit dropped! Grab it to heal fully back to 10 hearts!");
        return kit;
    }

    /// <summary>Walk into the medkit and Dad is fully healed to 10 hearts.</summary>
    public void HealDad(DadKnight dad)
    {
        if (dad == null) return;
        dad.FullHeal();
        Debug.Log("Medkit! Dad is fully healed — back to all 10 hearts!");
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        var dad = other.gameObject.GetComponent<DadKnight>();
        if (dad != null) HealDad(dad);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var dad = other.gameObject.GetComponent<DadKnight>();
        if (dad != null) HealDad(dad);
    }
}
