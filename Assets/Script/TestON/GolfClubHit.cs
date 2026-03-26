using UnityEngine;

public class GolfClubHit : MonoBehaviour
{
    public GolfBallController golfBall;
    public float minHitVelocity = 1.5f; // minimum swing speed to count as a hit

    private Rigidbody clubRb;

    void Start()
    {
        clubRb = GetComponentInParent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("GolfBall"))
        {
            float hitSpeed = clubRb.linearVelocity.magnitude;

            if (hitSpeed >= minHitVelocity)
            {
                Debug.Log($"Ball hit! Club speed: {hitSpeed}");
                golfBall.OnBallHit();
            }
        }
    }
}