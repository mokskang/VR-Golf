using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GolfClubHit : MonoBehaviour
{
    //public GolfBallController golfBall;
    public float minHitVelocity = 3.0f;

    [Header("Hit Settings")]
    public float hitForceMultiplier = 0.5f;
    public float loftAngle = 35f;

    [Header("Audio")]
    public AudioClip hitSound;
    public AudioSource audioSource;

    private Rigidbody clubRb;
    private bool hasHit = false;

    void Start()
    {
        clubRb = GetComponentInParent<Rigidbody>();
    }

    void Update()
    {
        if (hasHit) return;

        float clubSpeed = clubRb.linearVelocity.magnitude;
        if (clubSpeed < minHitVelocity) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, 0.15f);

        foreach (Collider hit in hits)
        {
            // 排除自己
            if (hit.transform == transform) continue;
            if (hit.transform.IsChildOf(transform.parent)) continue;
            if (hit.gameObject.name == "Terrain") continue;      // 排除 Terrain
            if (hit.CompareTag("Player")) continue;               // 排除 XR Origin

            Debug.Log($"Hit object: {hit.gameObject.name}, Tag: {hit.tag}");

            if (hit.CompareTag("GolfBall"))
            {
                hasHit = true;

                Rigidbody ballRb = hit.GetComponent<Rigidbody>();
                XRGrabInteractable grabInteractable =
                    hit.GetComponent<XRGrabInteractable>();

                DetachFromSocket(grabInteractable);
                StartCoroutine(HitAfterDetach(ballRb, clubSpeed));
                Invoke(nameof(ResetHit), 0.5f);
                break;
            }
        }
    }

    private System.Collections.IEnumerator HitAfterDetach(
        Rigidbody ballRb, float hitSpeed)
    {
        yield return null;

        // 恢复物理
        ballRb.isKinematic = false;
        ballRb.useGravity = true;

        HitBall(ballRb, hitSpeed);

        // 直接从球身上获取 GolfBallController，不依赖手动拖入的引用
        GolfBallController controller = ballRb.GetComponent<GolfBallController>();
        if (controller != null)
        {
            Debug.Log("Calling OnBallHit on ball");
            controller.OnBallHit();
        }
        else
        {
            Debug.Log("GolfBallController not found on ball!");
        }
    }

    private void DetachFromSocket(XRGrabInteractable grabInteractable)
    {
        if (grabInteractable == null) return;
        if (!grabInteractable.isSelected) return;

        grabInteractable.interactionManager.SelectExit(
            grabInteractable.firstInteractorSelecting,
            grabInteractable
        );
    }

    void HitBall(Rigidbody ballRb, float hitSpeed)
    {
        if (audioSource != null && hitSound != null)
            audioSource.PlayOneShot(hitSound);

        Vector3 clubVelocity = clubRb.linearVelocity;
        Vector3 hitDirection = clubVelocity.normalized;
        hitDirection.y = 0;
        hitDirection.Normalize();

        Vector3 rightAxis = Vector3.Cross(Vector3.up, hitDirection);
        Vector3 loftedDirection = Quaternion.AngleAxis(-loftAngle, rightAxis) * hitDirection;

        float forceMagnitude = hitSpeed * hitForceMultiplier;

        ballRb.linearVelocity = Vector3.zero;
        ballRb.angularVelocity = Vector3.zero;

        ballRb.AddForce(loftedDirection * forceMagnitude, ForceMode.Impulse);

        Debug.Log($"Hit direction: {loftedDirection}, Force: {forceMagnitude}");
    }

    void ResetHit()
    {
        hasHit = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.15f);
    }

}