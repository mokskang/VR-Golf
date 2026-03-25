using UnityEngine;
using System.Collections;

public class BallCameraFollower : MonoBehaviour
{
    [Header("References")]
    public Transform xrOrigin;          // 拖入 XR Origin
    public Transform ballTransform;     // 拖入 GolfBall
    public CanvasGroup fadeCanvas;      // 全屏黑色 Canvas

    [Header("Settings")]
    public float fadeDuration = 0.5f;
    public float ballStoppedThreshold = 0.2f;   // 球速低于此判定停止
    public float followOffset = -1f;             // 镜头在球后方多远
    public float followHeight = 1.5f;            // 镜头高度

    private bool isFollowing = false;
    private Rigidbody ballRb;

    private void Start()
    {
        ballRb = ballTransform.GetComponent<Rigidbody>();
    }

    // 由 GolfBall.cs 击球时调用
    public void StartFollowing()
    {
        if (isFollowing) return;
        StartCoroutine(FollowBall());
    }

    private IEnumerator FollowBall()
    {
        isFollowing = true;
        Debug.Log("FollowBall started");

        // 等球飞一段时间再开始跟
        yield return new WaitForSeconds(1.5f);

        while (true)
        {
            float speed = ballRb.linearVelocity.magnitude;
            Debug.Log($"Ball speed: {speed}");


            // 检查球是否停止
            if (speed < ballStoppedThreshold)
            {
                // 球停了 → 淡出 → 传送到球旁边 → 淡入
                Debug.Log("Ball stopped, teleporting");
                yield return StartCoroutine(FadeAndTeleport());
                isFollowing = false;
                yield break;
            }

            yield return new WaitForSeconds(0.3f);
        }
    }

    private IEnumerator FadeAndTeleport()
    {
        // 淡出（变黑）
        Debug.Log("Fade out start");
        yield return StartCoroutine(Fade(0f, 1f));

        // 传送 XR Origin 到球旁边
        Debug.Log($"Teleporting to: {ballTransform.position}");
        Vector3 targetPos = ballTransform.position +
            new Vector3(followOffset, followHeight, followOffset);
        xrOrigin.position = targetPos;

        yield return new WaitForSeconds(0.2f);

        // 淡入（变透明）
        Debug.Log("Fade in start");
        yield return StartCoroutine(Fade(1f, 0f));
    }

    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;
        fadeCanvas.alpha = from;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }

        fadeCanvas.alpha = to;
    }
}