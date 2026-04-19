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
    public GameObject ballArrow;        
    public float arrowHeight = 1.0f;    
    public float bobSpeed = 2f;         
    public float bobAmount = 0.2f;      

    [Header("Indicator Targets")]
    public Transform clubTarget;      
    public Transform ballTarget;      
    public Transform holeTarget;      

    [Header("Canvas Follow")]
    public FollowCamera canvasFollow;        

    [Header("Grab Control")]
    public XRGrabInteractable ballGrab;     

    private Transform currentTarget;  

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
        
        golfBall.OnBallHitEvent += OnBallHit;

        if (holeDetector != null)
        {
            holeDetector.OnBallInHole += OnBallInHole;
        }

        
        golfClubInteractable.selectEntered.AddListener(OnClubGrabbed);

        
        if (ballArrow != null) ballArrow.SetActive(false);

        
        golfClubInteractable.enabled = false;
        if (ballGrab != null) ballGrab.enabled = false;

        ShowStep(0);
    }

    void Update()
    {
       
        if (showIndicator && currentTarget != null)
        {
            ballArrow.SetActive(true);
           

            // 箭头跟随球，上下浮动
            float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            ballArrow.transform.position = currentTarget.transform.position + Vector3.up * (arrowHeight + bob);

           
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

        
        bool showButton = (step == 0 || step == messages.Length - 1);
        nextButton.gameObject.SetActive(showButton);

        
        switch (step)
        {
            case 0:
                currentTarget = null;
                showIndicator = false;
                canvasFollow.sideOffset = 0f;           
                golfClubInteractable.enabled = false;   
                canvasFollow.followDistance = 1f;
                if (ballGrab != null) ballGrab.enabled = false;
                break;
            case 1:
                currentTarget = clubTarget;
                showIndicator = true;
                ballArrow.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);  
                arrowHeight = 1.5f;
                canvasFollow.sideOffset = 0.4f;
                canvasFollow.followDistance = 1.5f;
                canvasFollow.heightOffset = 0.4f;
                golfClubInteractable.enabled = true;   
                if (ballGrab != null) ballGrab.enabled = false;  
                break;
            case 2:
                currentTarget = ballTarget;
                showIndicator = true;
                ballArrow.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);
                arrowHeight = 1.5f;
                canvasFollow.sideOffset = -0.4f;
                canvasFollow.heightOffset = 0.4f;
                canvasFollow.followDistance = 1.5f;
                if (ballGrab != null) ballGrab.enabled = true;   
                break;
            case 3:
                currentTarget = holeTarget;
                showIndicator = true;
                canvasFollow.followDistance = 1.5f;
                canvasFollow.sideOffset = -0.4f;
                canvasFollow.heightOffset = 0.4f;
                ballArrow.transform.localScale = new Vector3(0.6f, 1.3f, 0.6f);  
                arrowHeight = 5f;  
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

   
    public void OnNextPressed()
    {
        if (currentStep == messages.Length - 1)
        {
           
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


    private void OnBallHit()
    {
        if (currentStep == 2)
        {
            Invoke(nameof(NextStep), 1.5f);
        }
    }

  
    private void OnBallInHole()
    {
        if (currentStep == 3)
        {
            Invoke(nameof(NextStep), 1.5f);
        }
    }

    private void OnDestroy()
    {
        // 避免内存泄漏
        if (golfBall != null)
            golfBall.OnBallHitEvent -= OnBallHit;

        if (holeDetector != null)
            holeDetector.OnBallInHole -= OnBallInHole;

        if (golfClubInteractable != null)
            golfClubInteractable.selectEntered.RemoveListener(OnClubGrabbed);
    }
}