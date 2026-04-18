using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class OutOfBounds : MonoBehaviour
{
    [Header("Settings")]
    public float respawnDelay = 0.5f;
    public float spawnDistanceInFront = 1.5f;
    public float spawnHeight = 0.5f;
    public float outOfBoundsTime = 0.5f;  // 离开区域多久才判定出界

    [Header("References")]
    public Transform playerOrigin;
    public GolfBallController ballController;

    private int boundsCount = 0;  // 当前在几个 OOB 区域内
    private bool isRespawning = false;
    private float outTimer = 0f;
    private Vector3 lastSafePlayerPos;   // ★ 玩家最后的安全位置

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
            // ★ 球在安全范围内，记录玩家位置
            lastSafePlayerPos = playerOrigin.position;
            return;
        }


        // 检查是否被抓着
        XRGrabInteractable grab = GetComponent<XRGrabInteractable>();
        if (grab != null && grab.isSelected) return;

        // ★ 两种情况都算出界：
        // 1. 被击打过（正常击球出界）
        // 2. 球在移动（被轻推出界）
        Rigidbody rb = GetComponent<Rigidbody>();
        bool ballMoving = rb != null && rb.linearVelocity.magnitude > 0.1f;
        bool ballWasHit = ballController != null && ballController.BallWasHit;

        if (!ballWasHit && !ballMoving) return;  // 球静止且没被击打，不检测

        // 开始计时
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


        // ★ 先把玩家传送回安全位置
        playerOrigin.position = lastSafePlayerPos;

        // ★ 然后把球放到玩家前方
        Vector3 spawnPos = lastSafePlayerPos + playerOrigin.forward * spawnDistanceInFront;
        spawnPos.y = lastSafePlayerPos.y + spawnHeight;

        transform.position = spawnPos;

        // 重置计数器（球传送后会重新进入 OOB 区域触发 OnTriggerEnter）
        boundsCount = 0;
        outTimer = 0;
        isRespawning = false;

        Debug.Log($"Ball respawned at: {spawnPos}");
    }
}