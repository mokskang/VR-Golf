using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class HoleDetector : MonoBehaviour
{
    [Header("References")]
    public GolfBallController golfBall;
    public GameObject ballObject;

    [Header("Settings")]
    public float sinkDuration = 0.5f;
    public AudioClip holeSoundEffect;

    private AudioSource audioSource;
    private bool holeCompleted = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("GolfBall") && !holeCompleted)
        {
            holeCompleted = true;
            StartCoroutine(HoleCompletionSequence(other.gameObject));
        }
    }

    IEnumerator HoleCompletionSequence(GameObject ball)
    {
        // 1. Stop ball
        Rigidbody rb = ball.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        // 2. Play sound
        if (holeSoundEffect != null && audioSource != null)
            audioSource.PlayOneShot(holeSoundEffect);

        // 3. Sink + shrink animation
        Vector3 startPos = ball.transform.position;
        Vector3 endPos = transform.position - Vector3.up * 0.1f;
        float elapsed = 0f;

        while (elapsed < sinkDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / sinkDuration;

            ball.transform.position = Vector3.Lerp(startPos, endPos, t);
            ball.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, t);

            yield return null;
        }

        // 4. Hide ball
        ball.SetActive(false);

        Debug.Log("Hole Complete!");

        // 5. Wait then reset
        yield return new WaitForSeconds(2.5f);
        ResetHole(ball);
    }

    void ResetHole(GameObject ball)
    {
        holeCompleted = false;

        // Reset ball
        ball.SetActive(true);
        ball.transform.localScale = Vector3.one;

        Rigidbody rb = ball.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
    }
}
