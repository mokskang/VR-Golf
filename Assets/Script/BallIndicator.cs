using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BallIndicator : MonoBehaviour
{
    [Header("References")]
    public Transform golfBall;
    public XRGrabInteractable golfClub;    // 拖入球杆

    [Header("Arrow Settings")]
    public float arrowHeight = 1.0f;       // 箭头在球上方多高
    public float bobSpeed = 2f;            // 上下浮动速度
    public float bobAmount = 0.2f;         // 上下浮动幅度

    [Header("Visual Objects")]
    public GameObject arrow;               // 箭头物体

    private bool clubGrabbed = false;

    void Start()
    {
        // 默认隐藏箭头
        arrow.SetActive(false);

        // 订阅球杆抓取事件
        if (golfClub != null)
        {
            golfClub.selectEntered.AddListener(OnClubGrabbed);
            golfClub.selectExited.AddListener(OnClubReleased);
        }
    }

   
    void Update()
    {
        if (!clubGrabbed) return;
        if (golfBall == null) return;

        // 箭头跟随球，上下浮动
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        arrow.transform.position = golfBall.position + Vector3.up * (arrowHeight + bob);

        
    }


    private void OnClubGrabbed(SelectEnterEventArgs args)
    {
        clubGrabbed = true;
        arrow.SetActive(true);
    }

    private void OnClubReleased(SelectExitEventArgs args)
    {
        clubGrabbed = false;
        arrow.SetActive(false);
    }
}
