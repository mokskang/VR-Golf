using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Attach to XR Origin. Lets players adjust their in-game height at runtime.
/// 挂载到 XR Origin 上。允许玩家在运行时调整游戏内身高。
/// </summary>
public class XRHeightAdjuster : MonoBehaviour
{
    [Header("Height Settings / 身高设置")]
    [Tooltip("Default eye height in metres / 默认眼睛高度（米）")]
    public float defaultHeight = 1.7f;

    [Tooltip("Minimum allowed height / 最小允许高度")]
    public float minHeight = 1.4f;

    [Tooltip("Maximum allowed height / 最大允许高度")]
    public float maxHeight = 2.1f;

    [Tooltip("How fast height changes per second / 每秒调整速度")]
    public float adjustSpeed = 0.5f;

    [Header("Input Actions / 输入动作")]
    [Tooltip("Action to increase height (e.g. Right Thumbstick Up)")]
    public InputActionReference increaseHeightAction;

    [Tooltip("Action to decrease height (e.g. Right Thumbstick Down)")]
    public InputActionReference decreaseHeightAction;

    [Tooltip("Action to reset to default height (e.g. press Right Thumbstick)")]
    public InputActionReference resetHeightAction;

    [Header("References / 引用")]
    public XROrigin xrOrigin;

    private const string HeightPrefKey = "PlayerCameraYOffset";
    private float currentHeight;

    [Header("Hold to adjust / 长按才调整")]
    [Tooltip("Seconds to hold before adjusting starts / 长按多少秒才开始调整")]
    public float holdDelay = 0.5f;

    private float holdTimer = 0f;

    void Update()
    {
        float delta = 0f;

        if (increaseHeightAction != null && increaseHeightAction.action.IsPressed())
            Debug.Log("Increase pressed! Current height: " + currentHeight);

        if (decreaseHeightAction != null && decreaseHeightAction.action.IsPressed())
            Debug.Log("Decrease pressed! Current height: " + currentHeight);

        if (increaseHeightAction != null && increaseHeightAction.action.IsPressed())
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= holdDelay)
                delta += adjustSpeed * Time.deltaTime;
        }
        else if (decreaseHeightAction != null && decreaseHeightAction.action.IsPressed())
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= holdDelay)
                delta -= adjustSpeed * Time.deltaTime;
        }
        else
        {
            holdTimer = 0f; // reset when released / 松开就重置
        }

        if (Mathf.Abs(delta) > 0.0001f)
        {
            currentHeight = Mathf.Clamp(currentHeight + delta, minHeight, maxHeight);
            ApplyHeight(currentHeight);
        }
    }
    void Awake()
    {
        // Auto-find XR Origin if not assigned / 自动查找 XR Origin
        if (xrOrigin == null)
            xrOrigin = GetComponent<XROrigin>();
    }

    void Start()
    {
        // Load saved height or use default / 读取已保存的身高，否则使用默认值
        currentHeight = PlayerPrefs.GetFloat(HeightPrefKey, defaultHeight);
        ApplyHeight(currentHeight);

        // Bind reset button / 绑定重置按钮
        if (resetHeightAction != null)
            resetHeightAction.action.performed += _ => ResetHeight();
    }

    void OnEnable()
    {
        increaseHeightAction?.action.Enable();
        decreaseHeightAction?.action.Enable();
        resetHeightAction?.action.Enable();
    }

    void OnDisable()
    {
        increaseHeightAction?.action.Disable();
        decreaseHeightAction?.action.Disable();
        resetHeightAction?.action.Disable();
    }


    void ApplyHeight(float height)
    {
        if (xrOrigin == null) return;

        // Apply to Camera Floor Offset object / 应用到 Camera Floor Offset 物体
        xrOrigin.CameraYOffset = height;

        // Also move the offset object if floor-tracking is used
        // 如果使用地板追踪模式，同步移动 offset 物体
        if (xrOrigin.CameraFloorOffsetObject != null)
        {
            Vector3 pos = xrOrigin.CameraFloorOffsetObject.transform.localPosition;
            pos.y = height;
            xrOrigin.CameraFloorOffsetObject.transform.localPosition = pos;
        }

        SaveHeight();
    }

    void ResetHeight()
    {
        currentHeight = defaultHeight;
        ApplyHeight(currentHeight);
        Debug.Log($"[XRHeightAdjuster] Height reset to {defaultHeight}m");
    }

    void SaveHeight()
    {
        PlayerPrefs.SetFloat(HeightPrefKey, currentHeight);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Call this from a UI slider or menu to set height directly.
    /// 可从 UI 滑块或菜单直接调用此方法设置高度。
    /// </summary>
    public void SetHeightFromUI(float height)
    {
        currentHeight = Mathf.Clamp(height, minHeight, maxHeight);
        ApplyHeight(currentHeight);
    }
}