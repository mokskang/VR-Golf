using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit;

public class TutorialManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI stepText;
    public TextMeshProUGUI messageText;
    public Button nextButton;

    [Header("Game References")]
    public GolfBallController golfBall;
    public HoleDetector holeDetector;
    public XRGrabInteractable golfClubInteractable;

    [Header("Ball Indicator")]
    public GameObject ballArrow;        // 拖入箭头物体
    public float arrowHeight = 1.0f;    // 箭头在球上方多高
    public float bobSpeed = 2f;         // 上下浮动速度
    public float bobAmount = 0.2f;      // 上下浮动幅度

    [Header("Indicator Targets")]
    public Transform clubTarget;       // 拖入球杆
    public Transform ballTarget;       // 拖入球
    public Transform holeTarget;       // 拖入洞口

    [Header("Canvas Follow")]
    public FollowCamera canvasFollow;        // 拖入 Canvas 上的 FollowCamera

    [Header("Grab Control")]
    public XRGrabInteractable ballGrab;      // 拖入球的 XRGrabInteractable

    private Transform currentTarget;   // 当前指示的目标

    private int currentStep = 0;
    private bool stepCompleted = false;
    private bool showIndicator = false;

    private readonly string[] messages = new string[]
    {
        "Welcome to Golf VR!\nPress Continue to start.",
        "Pick up the Golf Club\nwith your hand.",
        "Swing the club\nto hit the ball!",
        "Great! Now aim for\nthe hole and sink it!",
        "Tutorial Complete!\nYou're ready to play!"
    };

    private void Start()
    {
        // 订阅事件
        golfBall.OnBallHitEvent += OnBallHit;

        if (holeDetector != null)
        {
            holeDetector.OnBallInHole += OnBallInHole;
        }

        // 订阅球杆抓取事件
        golfClubInteractable.selectEntered.AddListener(OnClubGrabbed);

        // 隐藏指示器
        if (ballArrow != null) ballArrow.SetActive(false);

        //Step 0 禁止抓取
        golfClubInteractable.enabled = false;
        if (ballGrab != null) ballGrab.enabled = false;

        ShowStep(0);
    }

    void Update()
    {
        // 控制球的指示器
        if (showIndicator && currentTarget != null)
        {
            ballArrow.SetActive(true);
           

            // 箭头跟随球，上下浮动
            float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            ballArrow.transform.position = currentTarget.transform.position + Vector3.up * (arrowHeight + bob);

            // 箭头始终朝下
            ballArrow.transform.rotation = Quaternion.identity;

            

           
        }
        else
        {
            if (ballArrow != null) ballArrow.SetActive(false);
            
        }
    }

    private void ShowStep(int step)
    {
        currentStep = step;
        stepCompleted = false;

        stepText.text = $"Step {step + 1} / {messages.Length}";
        messageText.text = messages[step];

        // Step 0 和最后一步显示 Continue 按钮
        // 中间步骤靠侦测自动推进
        bool showButton = (step == 0 || step == messages.Length - 1);
        nextButton.gameObject.SetActive(showButton);

        // ★ 根据步骤切换指示目标
        switch (step)
        {
            case 0:
                currentTarget = null;
                showIndicator = false;
                canvasFollow.sideOffset = 0f;           // 居中
                golfClubInteractable.enabled = false;   // 不能拿
                canvasFollow.followDistance = 1f;
                if (ballGrab != null) ballGrab.enabled = false;
                break;
            case 1:
                currentTarget = clubTarget;
                showIndicator = true;
                ballArrow.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);  // 正常大小
                arrowHeight = 1.5f;
                canvasFollow.sideOffset = 0.4f;
                canvasFollow.followDistance = 1.5f;
                canvasFollow.heightOffset = 0.4f;
                golfClubInteractable.enabled = true;    // ★ 可以拿球杆了
                if (ballGrab != null) ballGrab.enabled = false;  // 球还不能拿
                break;
            case 2:
                currentTarget = ballTarget;
                showIndicator = true;
                ballArrow.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);
                arrowHeight = 1.5f;
                canvasFollow.sideOffset = -0.4f;
                canvasFollow.heightOffset = 0.4f;
                canvasFollow.followDistance = 1.5f;
                if (ballGrab != null) ballGrab.enabled = true;   // 球也能拿了
                break;
            case 3:
                currentTarget = holeTarget;
                showIndicator = true;
                canvasFollow.followDistance = 1.5f;
                canvasFollow.sideOffset = -0.4f;
                canvasFollow.heightOffset = 0.4f;
                ballArrow.transform.localScale = new Vector3(0.6f, 1.3f, 0.6f);  
                arrowHeight = 5f;  // ★ 提高位置，避免被光柱挡住
                break;
            default:
                currentTarget = null;
                showIndicator = false;
                canvasFollow.followDistance = 1f;
                canvasFollow.heightOffset = 0f;
                canvasFollow.sideOffset = 0f;
                break;
        }

        Debug.Log($"Tutorial step {step}");
    }

    // Continue 按钮调用
    public void OnNextPressed()
    {
        if (currentStep == messages.Length - 1)
        {
            // 最后一步 → 回主菜单
            SceneManager.LoadScene("MainMenu");
            return;
        }

        NextStep();
    }

    private void NextStep()
    {
        if (currentStep + 1 < messages.Length)
            ShowStep(currentStep + 1);
    }

    private void OnClubGrabbed(SelectEnterEventArgs args)
    {
        if (currentStep == 1)
        {
            Invoke(nameof(NextStep), 1f);
        }
    }

    // 侦测球被击中
    private void OnBallHit()
    {
        if (currentStep == 2)
        {
            Invoke(nameof(NextStep), 1.5f);
        }
    }

    // 侦测球进洞
    private void OnBallInHole()
    {
        if (currentStep == 3)
        {
            Invoke(nameof(NextStep), 1.5f);
        }
    }

    private void OnDestroy()
    {
        // 取消订阅，避免内存泄漏
        if (golfBall != null)
            golfBall.OnBallHitEvent -= OnBallHit;

        if (holeDetector != null)
            holeDetector.OnBallInHole -= OnBallInHole;

        if (golfClubInteractable != null)
            golfClubInteractable.selectEntered.RemoveListener(OnClubGrabbed);
    }
}