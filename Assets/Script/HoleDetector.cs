using UnityEngine;

public class HoleDetector : MonoBehaviour
{
    public HoleCompleteUI holeCompleteUI;

    [Header("Settings")]
    public float ballStopDelay = 0.5f;
    public float requiredStayTime = 1.5f;    
    public float maxBallSpeed = 1.0f;
    public float showUIDelay = 2f;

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

        // ball speed enough slow then start count
        if (ballRb.linearVelocity.magnitude < maxBallSpeed)
        {
            stayTimer += Time.fixedDeltaTime;
            Debug.Log($"Ball in hole timer: {stayTimer:F2}/{requiredStayTime}");

            if (stayTimer >= requiredStayTime)
            {
                hasScored = true;
                currentBall = other.gameObject;
                StartCoroutine(BallInHole(other.gameObject));

                AudioManager.instance?.PlaySFX(AudioManager.instance.holeSound, transform.position);

                OnBallInHole?.Invoke();

                if (GameManager.instance != null)
                    GameManager.instance.AddScore();

                string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
                int currentScore = PlayerPrefs.GetInt(sceneName + "_score", 0);
                PlayerPrefs.SetInt(sceneName + "_score", currentScore + 1);
                PlayerPrefs.Save();

                if (holeCompleteUI != null)
                    Invoke(nameof(ShowUI), 2f);
            }

            void ShowUI()
            {
                holeCompleteUI.ShowCompleteUI();
            }
        }
        else
        {
            //ball speed too fast reset timer
            stayTimer = 0f;
        }

        
    }

    private void OnTriggerExit(Collider other)
    {
        //ball leave reset timer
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

        yield return new WaitForSeconds(showUIDelay);
        if (holeCompleteUI != null)
            holeCompleteUI.ShowCompleteUI();
    }

}