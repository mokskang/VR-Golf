using System.Collections.Generic;
using System.Xml.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class TwoHandGrabInteractable : XRGrabInteractable
{
    [Header("Two Hand Settings")]
    public Transform primaryAttachPoint;
    public Transform secondaryAttachPoint;

    private List<IXRSelectInteractor> _interactors = new();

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

        // Two hands held ¡ª rotate toward second hand
        if (_interactors.Count >= 2)
        {
            Transform primary = _interactors[0].GetAttachTransform(this);
            Transform secondary = _interactors[1].GetAttachTransform(this);

            Vector3 direction = secondary.position - primary.position;

            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(direction, primary.up);
            }

            // Keep position locked to primary hand
            transform.position = primary.position
                - transform.TransformDirection(
                    primaryAttachPoint.localPosition);
        }
    }
}
