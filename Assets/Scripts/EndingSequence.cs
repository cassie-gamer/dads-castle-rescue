using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Dad's Castle Rescue — the new ending (the user asked for it).
/// After Dad beats the Nightmare Dragon King in Stage 5 and reaches
/// the tower door, this scripted ending plays:
///   1. Light fury (his daughter) climbs down from the top of the tower.
///   2. Dad runs to her and grabs his daughter — she rides on his shoulders.
///   3. Dad carries her to the castle front door.
///   4. The front door slides open.
///   5. They walk out together.
///   6. A big THE END screen appears with the
///      "Best Dad in the Whole Kingdom!" trophy and a Play Again button.
/// CastleLevelManager calls PlayEnding() when Dad wins Stage 5.
/// Wire the fields in the scene: Dad (DadKnight), the daughter
/// (light fury), the tower top, the castle front door, a spot just
/// outside the door, and the end screen UI.
/// </summary>
public class EndingSequence : MonoBehaviour
{
    public static EndingSequence Instance { get; private set; }

    [Header("Who is in the ending")]
    public DadKnight dad;              // Dad the Brave Knight
    public Transform daughter;         // light fury, waiting at the top of the tower
    public Transform towerTop;         // where light fury waves from, at the top of the tower
    public Transform frontDoor;        // the castle front door (slides open)
    public Transform outsideDoor;      // a spot just outside the front door, to walk out to

    [Header("How the ending moves")]
    public float climbDownSpeed = 3f;  // light fury climbing down from the tower
    public float dadRunSpeed = 6f;     // Dad running to his daughter and to the door
    public float walkOutSpeed = 3f;    // Dad and light fury walking out together
    public float doorSlideDistance = 3f; // how far the front door slides open

    [Header("THE END screen")]
    public GameObject endPanel;        // big THE END screen, hidden until the end
    public Text endTitleText;          // "THE END"
    public Text trophyText;            // "Best Dad in the Whole Kingdom!"
    public Button playAgainButton;     // Play Again — starts the rescue over

    bool endingPlaying;

    void Awake()
    {
        Instance = this;
        if (endPanel != null) endPanel.SetActive(false);
    }

    /// <summary>Called by CastleLevelManager when Dad wins Stage 5.</summary>
    public void PlayEnding()
    {
        if (endingPlaying) return;
        endingPlaying = true;
        StartCoroutine(EndingRoutine());
    }

    IEnumerator EndingRoutine()
    {
        // Dad did it! Lock his controls so the ending can play out.
        if (dad != null) dad.controlsLocked = true;

        // 1. Light fury climbs down from the top of the tower.
        //    She was waving up there — now she climbs all the way down
        //    to the ground to meet her dad.
        if (daughter != null && towerTop != null)
        {
            daughter.position = towerTop.position;
            Vector3 groundSpot = new Vector3(towerTop.position.x, 0f, towerTop.position.z);
            // Climb down: first slide down the tower, then step to the ground.
            while (Vector3.Distance(daughter.position, groundSpot) > 0.1f)
            {
                daughter.position = Vector3.MoveTowards(daughter.position, groundSpot, climbDownSpeed * Time.deltaTime);
                yield return null;
            }
        }
        yield return new WaitForSeconds(0.5f);

        // 2. Dad runs to his daughter and grabs her — she rides on his shoulders!
        if (dad != null && daughter != null)
        {
            while (Vector3.Distance(dad.transform.position, daughter.position) > 1.2f)
            {
                dad.transform.position = Vector3.MoveTowards(dad.transform.position, daughter.position, dadRunSpeed * Time.deltaTime);
                yield return null;
            }
            dad.CarryDaughter(daughter);
            Debug.Log("Dad grabbed his daughter — she is riding on his shoulders!");
        }
        yield return new WaitForSeconds(0.8f);

        // 3. Dad carries light fury to the castle front door.
        if (dad != null && frontDoor != null)
        {
            Vector3 doorSpot = new Vector3(frontDoor.position.x, dad.transform.position.y, frontDoor.position.z);
            while (Vector3.Distance(dad.transform.position, doorSpot) > 1.5f)
            {
                dad.transform.position = Vector3.MoveTowards(dad.transform.position, doorSpot, dadRunSpeed * Time.deltaTime);
                yield return null;
            }
        }

        // 4. The castle front door slides open!
        if (frontDoor != null)
        {
            Vector3 doorStart = frontDoor.position;
            Vector3 doorOpen = doorStart + new Vector3(0f, doorSlideDistance, 0f);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime;
                frontDoor.position = Vector3.Lerp(doorStart, doorOpen, t);
                yield return null;
            }
            Debug.Log("The castle front door opened!");
        }
        yield return new WaitForSeconds(0.5f);

        // 5. Dad and light fury walk out together, through the front door.
        if (dad != null && outsideDoor != null)
        {
            while (Vector3.Distance(dad.transform.position, outsideDoor.position) > 0.2f)
            {
                dad.transform.position = Vector3.MoveTowards(dad.transform.position, outsideDoor.position, walkOutSpeed * Time.deltaTime);
                yield return null;
            }
        }

        // 6. THE END — with the trophy and a Play Again button.
        ShowEndScreen();
    }

    void ShowEndScreen()
    {
        if (endTitleText != null) endTitleText.text = "THE END";
        if (trophyText != null) trophyText.text = "Best Dad in the Whole Kingdom!";
        if (endPanel != null) endPanel.SetActive(true);
        if (playAgainButton != null)
        {
            playAgainButton.onClick.RemoveAllListeners();
            playAgainButton.onClick.AddListener(PlayAgain);
        }
        Debug.Log("THE END — Best Dad in the Whole Kingdom!");
    }

    /// <summary>Play Again — Dad's rescue starts over from Stage 1.</summary>
    public void PlayAgain()
    {
        SceneManager.LoadScene("Level1");
    }
}
