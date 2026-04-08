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
    public GolfBallController golfBall;           // 拖入 GolfBall
    public HoleDetector holeDetector;   // 拖入 HoleDetector
    public XRGrabInteractable golfClubInteractable;

    private int currentStep = 0;
    private bool stepCompleted = false;

   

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

        ShowStep(0);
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
        if(currentStep == 1)
        {
            Debug.Log("Club grabbed");
            Invoke(nameof(NextStep), 1f);
        }
    }

    // 侦测球被击中
    private void OnBallHit()
    {
        Debug.Log($"OnBallHit called! Current step: {currentStep}");
        if (currentStep == 2)   // Step 3：击球
        {
            Debug.Log("Ball hit detected!");
            Invoke(nameof(NextStep), 1.5f);     // 等1.5秒再跳下一步
        }


    }

    // 侦测球进洞
    private void OnBallInHole()
    {
        Debug.Log($"OnBallInHole called! Current step: {currentStep}");
        if (currentStep == 3)   // Step 4：进洞
        {
            Debug.Log("Ball in hole detected!");
            Invoke(nameof(NextStep), 1.5f);
        }
    }
}