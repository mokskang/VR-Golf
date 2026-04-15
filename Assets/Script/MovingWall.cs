using UnityEngine;

public class MovingWall : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 1f;           // 移动速度，每个墙可以不同
    public float moveDistance = 3f;         // 来回移动的总距离
    public Direction moveDirection = Direction.Left_Right;

    [Header("Timing")]
    public float timeOffset = 0f;          // 时间偏移，让多个墙不同步

    public enum Direction
    {
        Left_Right,   // X 轴
        Forward_Back, // Z 轴
        Up_Down       // Y 轴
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
