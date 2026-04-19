using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class OutOfBounds : MonoBehaviour
{
    [Header("Settings")]
    public float respawnDelay = 0.5f;
    public float spawnDistanceInFront = 1.5f;
    public float spawnHeight = 0.5f;
    public float outOfBoundsTime = 0.5f;  

    [Header("References")]
    public Transform playerOrigin;
    public GolfBallController ballController;

    private int boundsCount = 0;  
    private bool isRespawning = false;
    private float outTimer = 0f;
    private Vector3 lastSafePlayerPos;   

    void Start()
    {
        lastSafePlayerPos = playerOrigin.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("OutOfBounds"))
        {
            boundsCount++;
            outTimer = 0f;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("OutOfBounds"))
        {
            boundsCount--;
            if (boundsCount < 0) boundsCount = 0;
        }
    }

    void Update()
    {
        if (isRespawning) return;
        if (boundsCount > 0)
        {
            outTimer = 0f;
            
            lastSafePlayerPos = playerOrigin.position;
            return;
        }


       
        XRGrabInteractable grab = GetComponent<XRGrabInteractable>();
        if (grab != null && grab.isSelected) return;

        
        Rigidbody rb = GetComponent<Rigidbody>();
        bool ballMoving = rb != null && rb.linearVelocity.magnitude > 0.1f;
        bool ballWasHit = ballController != null && ballController.BallWasHit;

        if (!ballWasHit && !ballMoving) return; 

       
        outTimer += Time.deltaTime;

        if (outTimer >= outOfBoundsTime)
        {
            Debug.Log("Ball out of bounds!");
            if (ballController != null)
                ballController.CancelTeleport();
            StartCoroutine(RespawnBall());
        }
    }

    private System.Collections.IEnumerator RespawnBall()
    {
        isRespawning = true;

        yield return new WaitForSeconds(respawnDelay);

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }


        playerOrigin.position = lastSafePlayerPos;

        
        Vector3 spawnPos = lastSafePlayerPos + playerOrigin.forward * spawnDistanceInFront;
        spawnPos.y = lastSafePlayerPos.y + spawnHeight;

        transform.position = spawnPos;

        boundsCount = 0;
        outTimer = 0;
        isRespawning = false;

        Debug.Log($"Ball respawned at: {spawnPos}");
    }
}