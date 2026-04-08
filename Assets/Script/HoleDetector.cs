using UnityEngine;

public class HoleDetector : MonoBehaviour
{
    [Header("Settings")]
    public float ballStopDelay = 0.5f;  // 进洞后多久停止球

    [Header("Particle Effect")]
    public ParticleSystem holeParticle;

    private bool hasScored = false;
    public event System.Action OnBallInHole;

    
    private void OnTriggerEnter(Collider other)
    {
        // 确认是高尔夫球进入
        if (other.CompareTag("GolfBall"))
        {
            if (hasScored)
                return;

            hasScored = true;
            Debug.Log("Ball entered hole trigger");
            StartCoroutine(BallInHole(other.gameObject));
            GameManager.instance.AddScore();
            OnBallInHole.Invoke();
        }

        
        
    }

    private System.Collections.IEnumerator BallInHole(GameObject ball)
    {
        yield return new WaitForSeconds(ballStopDelay);

        // 停止球的物理运动
        Rigidbody rb = ball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;      // 关闭物理，球不再移动
        }

        // 把球移到洞口中心并下沉
        ball.transform.position = new Vector3(
            transform.position.x,
            transform.position.y - 0.05f,   // 略微下沉
            transform.position.z
        );

        if (holeParticle != null)
        {
            holeParticle.Play();
        }

        Debug.Log("Hole complete!");
        // 之后可以在这里调用 GameManager.HoleComplete() 等
    }
}