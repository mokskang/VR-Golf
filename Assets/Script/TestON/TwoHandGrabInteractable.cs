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
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        _interactors.Remove(args.interactorObject);
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase phase)
    {
        base.ProcessInteractable(phase);

        if (phase != XRInteractionUpdateOrder.UpdatePhase.Dynamic) return;

        if (_interactors.Count >= 2)
        {
            Transform primary = _interactors[0].GetAttachTransform(this);
            Transform secondary = _interactors[1].GetAttachTransform(this);

            // Direction from primary to secondary hand
            Vector3 direction = secondary.position - primary.position;
            if (direction.sqrMagnitude < 0.001f) return;
            direction.Normalize();

            // Use primaryAttachPoint's UP as reference
            // This inherits Golf Club child rotation (0,180,0)
            // so two hand matches one hand orientation
            Vector3 upReference = primaryAttachPoint.up;

            // Fallback if direction is parallel to up
            if (Mathf.Abs(Vector3.Dot(direction, upReference)) > 0.85f)
                upReference = primaryAttachPoint.forward;

            Quaternion targetRotation = Quaternion.LookRotation(
                direction, upReference);

            rb.MoveRotation(Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                Time.deltaTime * rotationSmoothSpeed));
        }
    }
}