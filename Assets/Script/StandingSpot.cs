using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

public class StandingSpot : MonoBehaviour
{
    [Header("References")]
    public Transform standPoint;
    public CanvasGroup fadeCanvas;

    [Header("Settings")]
    public float fadeDuration = 0.3f;
    public float detectionRadius = 1.5f;    // 玩家多近时触发

    private Transform xrOrigin;
    private ContinuousMoveProviderBase moveProvider;
    private bool isOccupied = false;

    private XRDeviceSimulator simulator;
    private Vector3 lockedPosition;
    private bool isLocked = false;

    private void Start()
    {
        xrOrigin = FindObjectOfType<XROrigin>().transform;
        moveProvider = FindObjectOfType<ContinuousMoveProviderBase>();
    }

    private void Update()
    {
        // 如果被锁住，强制保持位置
        if (isLocked)
        {
            xrOrigin.position = lockedPosition;
            return;
        }

        if (isOccupied) return;

        float dist = Vector3.Distance(xrOrigin.position, transform.position);
        if (dist < detectionRadius)
        {
            Debug.Log("Player in range, snapping");
            StartCoroutine(SnapPlayerToSpot());
        }
    }

    private System.Collections.IEnumerator SnapPlayerToSpot()
    {
        isOccupied = true;

        yield return StartCoroutine(Fade(0f, 1f));

        xrOrigin.position = standPoint.position;
        xrOrigin.rotation = standPoint.rotation;

        lockedPosition = standPoint.position;
        isLocked = true;

        yield return StartCoroutine(Fade(1f, 0f));

        Debug.Log("Player locked to standing spot");
    }

    public void ReleasePlayer()
    {
        isLocked = false;
        isOccupied = false;
        Debug.Log("Player released");
    }

    private System.Collections.IEnumerator Fade(float from, float to)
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

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        if (standPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(standPoint.position, 0.2f);
        }
    }
}