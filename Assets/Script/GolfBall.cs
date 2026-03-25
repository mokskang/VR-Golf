using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GolfBall : MonoBehaviour
{
    [Header("Hit Settings")]
    public float forceMultiplier = 2f;
    public float minSpeedToHit = 1f;
    public float maxVelocity = 50f;

    private Rigidbody rb;
    private XRGrabInteractable grabInteractable;
    private bool isHit = false;

    [Header("Camera Follow")]
    public BallCameraFollower cameraFollower;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isHit) return;

        ClubHeadTracker club =
            collision.gameObject.GetComponent<ClubHeadTracker>();
        if (club == null) return;

        float clubSpeed = club.Velocity.magnitude;
        if (clubSpeed < minSpeedToHit) return;

        StartCoroutine(DetachThenHit(club.Velocity));
    }

    private System.Collections.IEnumerator DetachThenHit(Vector3 clubVelocity)
    {
        // 脱离 Socket
        DetachFromSocket();

        // 等一帧
        yield return null;

        // 恢复物理
        rb.isKinematic = false;
        rb.useGravity = true;

        // 施加力
        Vector3 hitForce = clubVelocity * forceMultiplier;
        rb.AddForce(hitForce, ForceMode.Impulse);

        // 限制最大速度
        if (rb.linearVelocity.magnitude > maxVelocity)
            rb.linearVelocity = rb.linearVelocity.normalized * maxVelocity;

        isHit = true;

        if (cameraFollower != null)
            cameraFollower.StartFollowing();
             
        Debug.Log($"Ball hit! Speed: {clubVelocity.magnitude:F2}");
    }

    private void DetachFromSocket()
    {
        if (grabInteractable == null) return;
        if (!grabInteractable.isSelected) return;

        grabInteractable.interactionManager.SelectExit(
            grabInteractable.firstInteractorSelecting,
            grabInteractable
        );
    }
}
