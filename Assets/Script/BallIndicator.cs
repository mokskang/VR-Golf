using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BallIndicator : MonoBehaviour
{
    [Header("References")]
    public Transform golfBall;
    public XRGrabInteractable golfClub;    

    [Header("Arrow Settings")]
    public float arrowHeight = 1.0f;       
    public float bobSpeed = 2f;            
    public float bobAmount = 0.2f;         

    [Header("Visual Objects")]
    public GameObject arrow;             

    private bool clubGrabbed = false;

    void Start()
    {
        
        arrow.SetActive(false);

        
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
