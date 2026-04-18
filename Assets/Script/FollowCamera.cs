using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [Header("References")]
    public Transform camera;           // 拖入 Main Camera

    [Header("Settings")]
    public float followDistance = 2f;   // Canvas 在前方多远
    public float heightOffset = 0f;    // 高度偏移
    public float followSpeed = 3f;     // 跟随速度，越小越柔和
    public float rotateSpeed = 3f;     // 旋转速度

    [Header("Side Offset")]
    public float sideOffset = 0f;

    void LateUpdate()
    {
        if (camera == null) return;

        // 目标位置：相机前方
        Vector3 targetPos = camera.position
            + camera.forward * followDistance
            + camera.right * sideOffset
            + Vector3.up * heightOffset;

        // 柔和移动
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

        // 柔和旋转，始终面向玩家
        Quaternion targetRot = Quaternion.LookRotation(transform.position - camera.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
    }
}