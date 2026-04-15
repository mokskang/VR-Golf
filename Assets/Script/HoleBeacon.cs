using UnityEngine;
using TMPro;

public class HoleBeacon : MonoBehaviour
{
    [Header("References")]
    public Transform golfBall;          // 拖入 Golf Ball
    public Transform hole;              // 拖入洞口物体
    public TextMeshProUGUI distanceText; // 拖入 Canvas 下的 TextMeshPro
    public Transform playerCamera;      // 拖入 Main Camera（XR Origin 下的）

    [Header("Beacon Settings")]
    public float beaconHeight = 30f;     // 光柱高度
    public float beaconRadius = 0.15f;   // 光柱粗细
    public float colorSpeed = 0.5f;      // 变色速度（越大越快）

    [Header("Text Settings")]
    public float textHeightOffset = 2f;  // 文字在光柱上方多高
    public float textScale = 0.01f;      // Canvas 缩放

    private Material beaconMaterial;
    private Canvas worldCanvas;
    private bool isActive = true;

    void Start()
    {
        // 设置光柱大小和位置
        SetupBeacon();

        // 创建半透明发光材质
        SetupMaterial();

        // 获取 Canvas 组件
        if (distanceText != null)
            worldCanvas = distanceText.GetComponentInParent<Canvas>();
    }

    void SetupBeacon()
    {
        if (hole == null) return;

        // 把光柱放到洞口上方
        transform.position = new Vector3(
            hole.position.x,
            hole.position.y + beaconHeight / 2f,
            hole.position.z
        );

        // 设置光柱大小（Cylinder 默认高度是 2，所以 scaleY = height/2）
        transform.localScale = new Vector3(
            beaconRadius * 2f,
            beaconHeight / 2f,
            beaconRadius * 2f
        );
    }

    void SetupMaterial()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer == null) return;

        // 用 Sprites/Default shader，天然支持透明
        beaconMaterial = new Material(Shader.Find("Sprites/Default"));

        renderer.material = beaconMaterial;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }

    void Update()
    {
        if (!isActive) return;

        UpdateBeaconColor();
        UpdateDistanceText();
        FaceTextToPlayer();
    }

    void UpdateBeaconColor()
    {
        if (beaconMaterial == null) return;

        // 用 HSV 色轮循环生成 RGB 渐变色
        float hue = Mathf.Repeat(Time.time * colorSpeed, 1f);
        Color rgbColor = Color.HSVToRGB(hue, 0.8f, 1f);

        // 设置半透明度
        rgbColor.a = 0.3f;
        beaconMaterial.SetColor("_Color", rgbColor);
    }

    void UpdateDistanceText()
    {
        if (distanceText == null || golfBall == null || hole == null) return;

        // 计算球到洞的水平距离（忽略高度差）
        Vector3 ballPos = golfBall.position;
        Vector3 holePos = hole.position;
        float distance = Vector3.Distance(
            new Vector3(ballPos.x, 0, ballPos.z),
            new Vector3(holePos.x, 0, holePos.z)
        );

        // 显示距离，保留一位小数
        distanceText.text = $"{distance:F1}m";

        // 根据距离变色：远=红色，近=绿色
        if (distance > 20f)
            distanceText.color = Color.red;
        else if (distance > 10f)
            distanceText.color = Color.yellow;
        else
            distanceText.color = Color.green;
    }

    void FaceTextToPlayer()
    {
        if (worldCanvas == null || playerCamera == null) return;

        // ★ 让 Canvas 跟随光柱上方位置
        worldCanvas.transform.position = new Vector3(
            transform.position.x,
            transform.position.y + beaconHeight / 2f + textHeightOffset,
            transform.position.z
        );

        // Billboard 效果
        Vector3 lookDirection = worldCanvas.transform.position - playerCamera.position;
        lookDirection.y = 0;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            worldCanvas.transform.rotation = Quaternion.LookRotation(lookDirection);
        }
    }

    /// <summary>
    /// 球进洞后调用，关闭光柱和文字
    /// </summary>
    public void HideBeacon()
    {
        isActive = false;
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 新的一洞开始时调用，重新显示光柱
    /// </summary>
    public void ShowBeacon()
    {
        isActive = true;
        gameObject.SetActive(true);
        SetupBeacon(); // 重新定位到新的洞口
    }

    void OnDestroy()
    {
        // 清理动态创建的材质，避免内存泄漏
        if (beaconMaterial != null)
            Destroy(beaconMaterial);
    }
}