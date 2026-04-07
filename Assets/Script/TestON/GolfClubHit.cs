using UnityEngine;

public class GolfClubHit : MonoBehaviour
{
    public GolfBallController golfBall;
    public float minHitVelocity = 1.5f;

    [Header("Hit Settings")]
    public float hitForceMultiplier = 1.5f;   // 力度倍率，调整手感
    public float loftAngle = 35f;              // 杆面倾斜角度（度数）
    // 铁杆一般 25-45 度，推杆接近 0，木杆 10-15

    private Rigidbody clubRb;
    private bool hasHit = false;  // 防止一次挥杆多次触发

    void Start()
    {
        clubRb = GetComponentInParent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;

        if (collision.gameObject.CompareTag("GolfBall"))
        {
            float hitSpeed = clubRb.linearVelocity.magnitude;

            if (hitSpeed >= minHitVelocity)
            {
                hasHit = true;
                Debug.Log($"Ball hit! Club speed: {hitSpeed}");

                Rigidbody ballRb = collision.gameObject.GetComponent<Rigidbody>();
                HitBall(ballRb, hitSpeed);
                golfBall.OnBallHit();

                // 短暂延迟后重置，防止同一次挥杆重复触发
                Invoke(nameof(ResetHit), 0.5f);
            }
        }
    }

    void HitBall(Rigidbody ballRb, float hitSpeed)
    {
        // 1. 获取球杆的水平运动方向（忽略竖直分量）
        Vector3 clubVelocity = clubRb.linearVelocity;
        Vector3 hitDirection = clubVelocity.normalized;
        hitDirection.y = 0;
        hitDirection.Normalize();

        // 2. 根据 loft angle 把方向"抬高"
        //    绕一个水平轴旋转，让方向朝上倾斜
        Vector3 rightAxis = Vector3.Cross(Vector3.up, hitDirection);
        Vector3 loftedDirection = Quaternion.AngleAxis(-loftAngle, rightAxis)
                                 * hitDirection;

        // 3. 计算最终力度并施加
        float forceMagnitude = hitSpeed * hitForceMultiplier;

        // 先清除球当前的速度，确保干净的起飞
        ballRb.linearVelocity = Vector3.zero;
        ballRb.angularVelocity = Vector3.zero;

        ballRb.AddForce(loftedDirection * forceMagnitude, ForceMode.Impulse);

        Debug.Log($"Hit direction: {loftedDirection}, Force: {forceMagnitude}");
    }

    void ResetHit()
    {
        hasHit = false;
    }
}