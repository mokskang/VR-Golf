using System.Collections.Generic;
using System.Xml.Linq;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class TwoHandGrabInteractable : XRGrabInteractable
{
    [Header("Attach Points")]
    public Transform primaryAttachPoint;
    public Transform secondaryAttachPoint;

    [Header("Two Hand Settings")]
    [Range(1f, 30f)]
    public float rotationSmoothSpeed = 5f;

    private List<IXRSelectInteractor> _interactors = new();
    private Rigidbody rb;
    private Transform xrOrigin;

    // Store initial grab offset
    private Quaternion initialLocalRotation;
    private Quaternion gripOffset;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody>();
        xrOrigin = FindObjectOfType<XROrigin>().transform;
        attachTransform = primaryAttachPoint;
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        _interactors.Add(args.interactorObject);

        // When first hand grabs, store the rotation offset
        // between hand and club so it feels natural
        if (_interactors.Count == 1)
        {
            Transform hand = args.interactorObject.GetAttachTransform(this);
            gripOffset = Quaternion.Inverse(hand.rotation) * rb.rotation;
        }
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        _interactors.Remove(args.interactorObject);

        // Recalculate grip offset for remaining hand
        if (_interactors.Count == 1)
        {
            Transform hand = _interactors[0].GetAttachTransform(this);
            gripOffset = Quaternion.Inverse(hand.rotation) * rb.rotation;
        }
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase phase)
    {
        base.ProcessInteractable(phase);

        if (phase != XRInteractionUpdateOrder.UpdatePhase.Dynamic) return;

        if (_interactors.Count == 1)
        {
            // Single hand — follow hand rotation with stored offset
            Transform hand = _interactors[0].GetAttachTransform(this);
            Quaternion targetRotation = hand.rotation * gripOffset;

            rb.MoveRotation(Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                Time.deltaTime * rotationSmoothSpeed * 3f));
        }
        else if (_interactors.Count >= 2)
        {
            Transform primary = _interactors[0].GetAttachTransform(this);
            Transform secondary = _interactors[1].GetAttachTransform(this);

            // Direction from primary to secondary hand
            Vector3 direction = secondary.position - primary.position;

            // Skip if hands too close
            if (direction.sqrMagnitude < 0.001f) return;

            direction.Normalize();

            // Pick stable up vector — avoid gimbal lock
            // Use primary hand's up, fallback to world up
            Vector3 upVector = primary.up;
            if (Mathf.Abs(Vector3.Dot(direction, upVector)) > 0.85f)
                upVector = primary.forward; // fallback if direction too parallel to up

            Quaternion targetRotation = Quaternion.LookRotation(direction, upVector);

            rb.MoveRotation(Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                Time.deltaTime * rotationSmoothSpeed));
        }
    }
}