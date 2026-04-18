using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class GolfBallController : MonoBehaviour
{
    [Header("References")]
    public TeleportationProvider teleportationProvider;
    public Transform playerOrigin; // XR Origin (VR)

    [Header("Settings")]
    public float stopVelocityThreshold = 0.5f;  // ball is "stopped" below this speed
    public float checkDelay = 1.5f;               // wait before checking if stopped
    public float teleportOffsetDistance = 1.2f;   // how far behind ball player stands

    private Rigidbody rb;
    private bool ballWasHit = false;
    public bool BallWasHit => ballWasHit;
    private bool teleportDone = false;

    private Coroutine stopCheckCoroutine; //stop checking teleport to ball

    public event System.Action OnBallHitEvent;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Call this when ball is hit
    public void OnBallHit()
    {
        ballWasHit = true;
        teleportDone = false;
        OnBallHitEvent?.Invoke();
        stopCheckCoroutine = StartCoroutine(WaitAndCheckStop());
    }

    IEnumerator WaitAndCheckStop()
    {
        // Wait a moment so ball actually starts moving first

      
        yield return new WaitForSeconds(checkDelay);

        float maxWaitTime = 5f;    // 最多等5秒
        float elapsed = 0f;

        // Keep checking until ball stops
        while (rb.linearVelocity.magnitude > stopVelocityThreshold)
        {
            
            yield return new WaitForSeconds(0.3f);
        }

        // Ball has stopped!
       
        if (!teleportDone)
        {
            teleportDone = true;
            TeleportPlayerToBall();
        }
    }

    void TeleportPlayerToBall()
    {
       

        // Calculate position behind the ball facing the hole direction
        Vector3 playerForward = playerOrigin.forward;
        Vector3 teleportPosition = transform.position - playerForward * teleportOffsetDistance;

        // Keep on ground level
        teleportPosition.y = playerOrigin.position.y;
       

        // Perform teleport
        TeleportRequest request = new TeleportRequest()
        {
            destinationPosition = teleportPosition,
            destinationRotation = playerOrigin.rotation,
            matchOrientation = MatchOrientation.WorldSpaceUp
        };

        bool result = teleportationProvider.QueueTeleportRequest(request);
        // ★ 传送后禁用击球 0.5 秒
        GolfClubHit clubHit = FindFirstObjectByType<GolfClubHit>();
        if (clubHit != null)
            clubHit.DisableHitTemporarily(0.5f);

        Debug.Log($"Teleport queued:{result}");
        ballWasHit = false;
    }

    public void CancelTeleport()
    {
        if (stopCheckCoroutine != null)
            StopCoroutine(stopCheckCoroutine);

        ballWasHit = false;
        teleportDone = true;
    }

    public GameObject teleportIndicator; // a ring/circle mesh

    void Update()
    {
        if (ballWasHit && !teleportDone)
        {
            // Show indicator at future teleport position
            Vector3 indicatorPos = transform.position - playerOrigin.forward * teleportOffsetDistance;
            indicatorPos.y = transform.position.y + 0.01f; // just above ground

            teleportIndicator.SetActive(true);
            teleportIndicator.transform.position = indicatorPos;
        }
        else
        {
            teleportIndicator.SetActive(false);
        }
    }
}