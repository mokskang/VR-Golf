using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TwoHandGrab : MonoBehaviour
{
    [Header("References")]
    public Transform primaryAttachPoint;    // 主手握把位置

    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    private bool isTwoHanded = false;

    // 记录第一手抓住时球杆的初始状态
    private Vector3 initialLocalPos;
    private Quaternion initialLocalRot;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (grabInteractable.interactorsSelecting.Count == 2)
        {
            isTwoHanded = true;

            // 锁住 Attach Transform，防止球杆跳位
            grabInteractable.attachTransform = primaryAttachPoint;

            Debug.Log("Two hand grab activated");
        }
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        isTwoHanded = false;
        Debug.Log("Two hand grab deactivated");
    }

    private void Update()
    {
        if (!isTwoHanded) return;
        if (grabInteractable.interactorsSelecting.Count < 2) return;

        // 主手位置 = 球杆位置不变
        Vector3 primaryPos = grabInteractable.interactorsSelecting[0]
            .transform.position;
        Vector3 secondaryPos = grabInteractable.interactorsSelecting[1]
            .transform.position;

        // 只改变朝向，不改变位置
        Vector3 direction = secondaryPos - primaryPos;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}