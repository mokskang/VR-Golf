using UnityEngine;

public class MovingWall : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 1f;           
    public float moveDistance = 3f;        
    public Direction moveDirection = Direction.Left_Right;

    [Header("Timing")]
    public float timeOffset = 0f;          

    public enum Direction
    {
        Left_Right,   
        Forward_Back, 
        Up_Down       
    }

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // PingPong 产生 0 到 moveDistance 之间来回的值
        float offset = Mathf.PingPong((Time.time + timeOffset) * moveSpeed, moveDistance)
                        - moveDistance / 2f;  // 居中，让起始位置在中间

        Vector3 newPos = startPosition;

        switch (moveDirection)
        {
            case Direction.Left_Right:
                newPos.x += offset;
                break;
            case Direction.Forward_Back:
                newPos.z += offset;
                break;
            case Direction.Up_Down:
                newPos.y += offset;
                break;
        }

        transform.position = newPos;
    }
}
