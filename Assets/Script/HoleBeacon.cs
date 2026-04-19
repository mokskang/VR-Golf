using UnityEngine;
using TMPro;

public class HoleBeacon : MonoBehaviour
{
    [Header("References")]
    public Transform golfBall;         
    public Transform hole;             
    public TextMeshProUGUI distanceText; 
    public Transform playerCamera;      

    [Header("Beacon Settings")]
    public float beaconHeight = 30f;    
    public float beaconRadius = 0.15f;   
    public float colorSpeed = 0.5f;      

    [Header("Text Settings")]
    public float textHeightOffset = 2f;
    public float textScale = 0.01f;      

    private Material beaconMaterial;
    private Canvas worldCanvas;
    private bool isActive = true;

    void Start()
    {
       
        SetupBeacon();

        
        SetupMaterial();

        
        if (distanceText != null)
            worldCanvas = distanceText.GetComponentInParent<Canvas>();
    }

    void SetupBeacon()
    {
        if (hole == null) return;

        
        transform.position = new Vector3( hole.position.x,hole.position.y + beaconHeight / 2f,hole.position.z);

        
        transform.localScale = new Vector3(beaconRadius * 2f,beaconHeight / 2f,beaconRadius * 2f);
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

        
        Vector3 ballPos = golfBall.position;
        Vector3 holePos = hole.position;
        float distance = Vector3.Distance(
            new Vector3(ballPos.x, 0, ballPos.z),
            new Vector3(holePos.x, 0, holePos.z)
        );

     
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

        
        worldCanvas.transform.position = new Vector3(
            transform.position.x,
            transform.position.y + beaconHeight / 2f + textHeightOffset,
            transform.position.z
        );

        
        Vector3 lookDirection = worldCanvas.transform.position - playerCamera.position;
        lookDirection.y = 0;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            worldCanvas.transform.rotation = Quaternion.LookRotation(lookDirection);
        }
    }

    public void HideBeacon()
    {
        isActive = false;
        gameObject.SetActive(false);
    }

    
    public void ShowBeacon()
    {
        isActive = true;
        gameObject.SetActive(true);
        SetupBeacon(); 
    }

    void OnDestroy()
    {
       
        if (beaconMaterial != null)
            Destroy(beaconMaterial);
    }
}