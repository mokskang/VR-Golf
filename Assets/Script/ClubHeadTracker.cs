using UnityEngine;

public class ClubHeadTracker : MonoBehaviour
{
    public Vector3 Velocity { get; private set; }
    private Vector3 previousPosition;

    void Start()
    {
        previousPosition = transform.position;
    }

    void FixedUpdate()
    {
        Velocity = (transform.position - previousPosition) / Time.fixedDeltaTime;
        previousPosition = transform.position;
    }

}

