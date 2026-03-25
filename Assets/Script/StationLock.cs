using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

/// <summary>
/// 挂在站点(TeeStation) GameObject 上
/// 用距离检测 Main Camera，进入范围后锁定位置，保留转身能力
/// 通过禁用 XR Device Simulator 来阻止 WASD 移动
/// </summary>
public class StationLock : MonoBehaviour
{
    [Header("站点设置")]
    [Tooltip("触发锁定的距离（米）")]
    public float lockRadius = 1.5f;

    [Tooltip("是否在进入范围时自动锁定")]
    public bool autoLockOnEnter = true;

    [Header("引用（留空会自动查找）")]
    public Transform xrOriginTransform;
    public Transform playerCamera;
    public Transform cameraOffsetTransform;

    [Header("状态（只读）")]
    [SerializeField] private bool isLocked = false;

    // Locomotion Providers
    private TeleportationProvider teleportProvider;
    private ActionBasedContinuousMoveProvider continuousMoveProvider;

    // XR Device Simulator 引用
    private MonoBehaviour xrDeviceSimulator;

    // 锁定用的缓存
    private Vector3 lockedOriginPosition;
    private Vector3 lockedCameraOffsetLocalPosition;
    private Vector3 lockedCameraLocalPosition;

    public bool IsLocked => isLocked;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main?.transform;

        if (xrOriginTransform == null && playerCamera != null)
        {
            var xrOrigin = playerCamera.GetComponentInParent<Unity.XR.CoreUtils.XROrigin>();
            if (xrOrigin != null)
            {
                xrOriginTransform = xrOrigin.transform;
                if (cameraOffsetTransform == null)
                    cameraOffsetTransform = xrOrigin.CameraFloorOffsetObject?.transform;
            }
        }

        if (cameraOffsetTransform == null && xrOriginTransform != null)
        {
            foreach (Transform child in xrOriginTransform)
            {
                if (child.name.Contains("Camera Offset"))
                {
                    cameraOffsetTransform = child;
                    break;
                }
            }
        }

        if (xrOriginTransform != null)
            CacheLocomotionProviders();

        // 查找 XR Device Simulator（场景中任意位置）
        FindXRDeviceSimulator();

        Debug.Log($"[StationLock] XR Origin: {(xrOriginTransform != null ? "OK" : "未找到")}");
        Debug.Log($"[StationLock] Camera: {(playerCamera != null ? "OK" : "未找到")}");
        Debug.Log($"[StationLock] Camera Offset: {(cameraOffsetTransform != null ? "OK" : "未找到")}");
        Debug.Log($"[StationLock] XR Device Simulator: {(xrDeviceSimulator != null ? "OK" : "未找到（真机模式）")}");
    }

    /// <summary>
    /// 通过类名查找 XR Device Simulator（避免直接引用 Simulator 的程序集）
    /// </summary>
    private void FindXRDeviceSimulator()
    {
        // 在所有场景物体中查找 XRDeviceSimulator 组件
        MonoBehaviour[] allComponents = FindObjectsOfType<MonoBehaviour>();
        foreach (var comp in allComponents)
        {
            if (comp.GetType().Name == "XRDeviceSimulator")
            {
                xrDeviceSimulator = comp;
                return;
            }
        }
    }

    private void CacheLocomotionProviders()
    {
        teleportProvider = xrOriginTransform.GetComponentInChildren<TeleportationProvider>();
        continuousMoveProvider = xrOriginTransform.GetComponentInChildren<ActionBasedContinuousMoveProvider>();
    }

    private void Update()
    {
        if (playerCamera == null || xrOriginTransform == null) return;

        if (!isLocked && autoLockOnEnter)
        {
            Vector3 stationPos = transform.position;
            Vector3 cameraPos = playerCamera.position;
            float distXZ = Vector2.Distance(
                new Vector2(stationPos.x, stationPos.z),
                new Vector2(cameraPos.x, cameraPos.z)
            );

            if (distXZ < lockRadius)
            {
                Lock();
            }
        }
    }

    public void Lock()
    {
        if (isLocked || xrOriginTransform == null) return;

        isLocked = true;

        // 把 Camera 对齐到站点中心
        Vector3 camToOrigin = playerCamera.position - xrOriginTransform.position;
        Vector3 targetOriginPos = xrOriginTransform.position;
        targetOriginPos.x = transform.position.x - camToOrigin.x;
        targetOriginPos.z = transform.position.z - camToOrigin.z;
        xrOriginTransform.position = targetOriginPos;

        // 记录锁定位置
        lockedOriginPosition = xrOriginTransform.position;
        if (cameraOffsetTransform != null)
            lockedCameraOffsetLocalPosition = cameraOffsetTransform.localPosition;
        lockedCameraLocalPosition = playerCamera.localPosition;

        DisableMovement();

        Debug.Log("[StationLock] 玩家已锁定");
    }

    public void Unlock()
    {
        if (!isLocked) return;

        isLocked = false;
        EnableMovement();

        Debug.Log("[StationLock] 玩家已解锁");
    }

    private void DisableMovement()
    {
        // 禁用 Locomotion Providers（对付真机）
        if (teleportProvider != null)
            teleportProvider.enabled = false;
        if (continuousMoveProvider != null)
            continuousMoveProvider.enabled = false;

        // 禁用 XR Device Simulator（对付 Simulator 的 WASD）
        if (xrDeviceSimulator != null)
            xrDeviceSimulator.enabled = false;
    }

    private void EnableMovement()
    {
        if (teleportProvider != null)
            teleportProvider.enabled = true;
        if (continuousMoveProvider != null)
            continuousMoveProvider.enabled = true;

        // 重新启用 Simulator
        if (xrDeviceSimulator != null)
            xrDeviceSimulator.enabled = true;
    }

    // LateUpdate 作为保险，防止有其他系统移动玩家
    private void LateUpdate()
    {
        if (!isLocked || xrOriginTransform == null) return;

        Vector3 originPos = xrOriginTransform.position;
        originPos.x = lockedOriginPosition.x;
        originPos.z = lockedOriginPosition.z;
        xrOriginTransform.position = originPos;

        if (cameraOffsetTransform != null)
        {
            Vector3 offsetPos = cameraOffsetTransform.localPosition;
            offsetPos.x = lockedCameraOffsetLocalPosition.x;
            offsetPos.z = lockedCameraOffsetLocalPosition.z;
            cameraOffsetTransform.localPosition = offsetPos;
        }

        if (playerCamera != null)
        {
            Vector3 camPos = playerCamera.localPosition;
            camPos.x = lockedCameraLocalPosition.x;
            camPos.z = lockedCameraLocalPosition.z;
            playerCamera.localPosition = camPos;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = isLocked ? Color.red : Color.green;
        Vector3 pos = transform.position;
        int segments = 32;
        for (int i = 0; i < segments; i++)
        {
            float angle1 = (float)i / segments * 360f * Mathf.Deg2Rad;
            float angle2 = (float)(i + 1) / segments * 360f * Mathf.Deg2Rad;
            Vector3 p1 = pos + new Vector3(Mathf.Cos(angle1), 0, Mathf.Sin(angle1)) * lockRadius;
            Vector3 p2 = pos + new Vector3(Mathf.Cos(angle2), 0, Mathf.Sin(angle2)) * lockRadius;
            Gizmos.DrawLine(p1, p2);
        }
        Gizmos.DrawLine(pos, pos + Vector3.up * 2f);
    }
}