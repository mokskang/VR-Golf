using UnityEngine;

public class OutOfBounds : MonoBehaviour
{
    [Header("Settings")]
    public float respawnDelay = 1f;           // 出界后多久传送回来
    public float spawnDistanceInFront = 1.5f; // 球出现在玩家前方多远
    public float spawnHeight = 0.5f;          // 球出现的高度（相对玩家）

    [Header("References")]
    public Transform playerOrigin;            // 拖入 XR Origin

    private void OnTriggerExit(Collider other)
    {
        // 球离开了边界区域
        if (!other.CompareTag("GolfBall")) return;

        Debug.Log("Ball out of bounds!");

        Rigidbody ballRb = other.GetComponent<Rigidbody>();
        GolfBallController controller = other.GetComponent<GolfBallController>();

        if (controller != null)
        {
            // ★ 先取消传送逻辑
            controller.CancelTeleport();
        }

        StartCoroutine(RespawnBall(other.gameObject, ballRb));
    }

    private System.Collections.IEnumerator RespawnBall(
        GameObject ball, Rigidbody ballRb)
    {
        yield return new WaitForSeconds(respawnDelay);

        // 停止球的运动
        if (ballRb != null)
        {
            ballRb.linearVelocity = Vector3.zero;
            ballRb.angularVelocity = Vector3.zero;
        }

        // 计算玩家前方的位置
        Vector3 spawnPos = playerOrigin.position
                         + playerOrigin.forward * spawnDistanceInFront;
        spawnPos.y = playerOrigin.position.y + spawnHeight;

        // 传送球到玩家面前
        ball.transform.position = spawnPos;

        Debug.Log($"Ball respawned at: {spawnPos}");
    }
}