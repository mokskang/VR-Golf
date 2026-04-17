using UnityEngine;

public class BallIndicator : MonoBehaviour
{
    [Header("References")]
    public Transform golfBall;

    [Header("Arrow Settings")]
    public float arrowHeight = 1.5f;       // 箭头在球上方多高
    public float bobSpeed = 2f;            // 上下浮动速度
    public float bobAmount = 0.2f;         // 上下浮动幅度

    [Header("Ring Settings")]
    public float ringRotateSpeed = 90f;    // 圈旋转速度

    [Header("Visual Objects")]
    public GameObject arrow;               // 箭头物体
    public GameObject ring;                // 圈物体

    void Update()
    {
        if (golfBall == null) return;

        // 箭头跟随球，上下浮动
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        arrow.transform.position = golfBall.position
            + Vector3.up * (arrowHeight + bob);

        // 圈跟随球的位置，略高于地面
        ring.transform.position = golfBall.position
            + Vector3.up * 0.05f;

        // 圈持续旋转
        ring.transform.Rotate(Vector3.up, ringRotateSpeed * Time.deltaTime);
    }
}
