using UnityEngine;

public class HoleDetector : MonoBehaviour
{
    [Header("Settings")]
    public float ballStopDelay = 0.5f;
    public float requiredStayTime = 1.5f;    // 需要停留多久才算进洞
    public float maxBallSpeed = 1.0f;         // 球速低于这个值才开始计时

    [Header("Particle Effect")]
    public ParticleSystem holeParticle;

    private bool hasScored = false;
    private float stayTimer = 0f;
    private bool ballInHole = false;
    private GameObject currentBall = null;

    public event System.Action OnBallInHole;

    private void OnTriggerStay(Collider other)
    {
        if (hasScored) return;
        if (!other.CompareTag("GolfBall")) return;

        Rigidbody ballRb = other.GetComponent<Rigidbody>();
        if (ballRb == null) return;

        // 球速度够低才开始计时
        if (ballRb.linearVelocity.magnitude < maxBallSpeed)
        {
            stayTimer += Time.fixedDeltaTime;
            Debug.Log($"Ball in hole timer: {stayTimer:F2}/{requiredStayTime}");

            if (stayTimer >= requiredStayTime)
            {
                hasScored = true;
                currentBall = other.gameObject;
                StartCoroutine(BallInHole(other.gameObject));

                OnBallInHole?.Invoke();

                if (GameManager.instance != null)
                    GameManager.instance.AddScore();
            }
        }
        else
        {
            // 球速太快，重置计时
            stayTimer = 0f;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // 球离开了洞口范围，重置计时
        if (other.CompareTag("GolfBall"))
        {
            stayTimer = 0f;
            Debug.Log("Ball left hole, timer reset");
        }
    }

    private System.Collections.IEnumerator BallInHole(GameObject ball)
    {
        yield return new WaitForSeconds(ballStopDelay);

        Rigidbody rb = ball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        ball.transform.position = new Vector3(
            transform.position.x,
            transform.position.y - 0.05f,
            transform.position.z
        );

        if (holeParticle != null)
            holeParticle.Play();

        Debug.Log("Hole complete!");
    }

    // 多洞模式时调用重置
    public void ResetHole()
    {
        hasScored = false;
        stayTimer = 0f;
        currentBall = null;
    }
}