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
    public GameObject ballRing;         // 拖入圈物体
    public float arrowHeight = 1.5f;    // 箭头在球上方多高
    public float bobSpeed = 2f;         // 上下浮动速度
    public float bobAmount = 0.2f;      // 上下浮动幅度
    public float ringRotateSpeed = 90f; // 圈旋转速度

    [Header("Indicator Targets")]
    public Transform clubTarget;       // 拖入球杆
    public Transform ballTarget;       // 拖入球
    public Transform holeTarget;       // 拖入洞口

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
            Debug.Log("HoleDetector subscribed successfully");
        }
        else
        {
            Debug.Log("holeDetector is NULL!");
        }

        // 订阅球杆抓取事件
        golfClubInteractable.selectEntered.AddListener(OnClubGrabbed);

        // 隐藏指示器
        if (ballArrow != null) ballArrow.SetActive(false);
        if (ballRing != null) ballRing.SetActive(false);

        ShowStep(0);
    }

    void Update()
    {
        // 控制球的指示器
        if (showIndicator && currentTarget != null)
        {
            ballArrow.SetActive(true);
            ballRing.SetActive(true);

            // 箭头跟随球，上下浮动
            float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            ballArrow.transform.position = currentTarget.transform.position + Vector3.up * (arrowHeight + bob);

            // 箭头始终朝下
            ballArrow.transform.rotation = Quaternion.identity;

            // 圈跟随球的位置，略高于地面
            ballRing.transform.position = currentTarget.transform.position + Vector3.up * 0.05f;

            // 圈持续旋转
            ballRing.transform.Rotate(Vector3.up, ringRotateSpeed * Time.deltaTime);
        }
        else
        {
            if (ballArrow != null) ballArrow.SetActive(false);
            if (ballRing != null) ballRing.SetActive(false);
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
            case 1:
                currentTarget = clubTarget;
                showIndicator = true;
                break;
            case 2:
                currentTarget = ballTarget;
                showIndicator = true;
                break;
            case 3:
                currentTarget = holeTarget;
                showIndicator = true;
                break;
            default:
                currentTarget = null;
                showIndicator = false;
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