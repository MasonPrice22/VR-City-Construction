using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class BuildingRotation : MonoBehaviour
{
    private XRGrabInteractable interactable;
    private bool isGrabbed = false;
    private Vector3 lastControllerPosition;

    private void Start()
    {
        interactable = GetComponent<XRGrabInteractable>();

        // Subscribe to the selectEntered event to start rotation when grabbed
        interactable.selectEntered.AddListener(StartRotation);
        // Subscribe to the selectExited event to stop rotation when released
        interactable.selectExited.AddListener(StopRotation);
    }

    private void StartRotation(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        lastControllerPosition = GetControllerPosition(args.interactor);
    }

    private void StopRotation(SelectExitEventArgs args)
    {
        isGrabbed = false;
    }

    private void Update()
    {
        if (isGrabbed)
        {
            Vector3 currentControllerPosition = GetControllerPosition(interactable.selectingInteractor);
            Vector3 controllerDelta = currentControllerPosition - lastControllerPosition;
            transform.Rotate(Vector3.up, controllerDelta.x * 5f, Space.World); // Rotate around the Y-axis based on horizontal controller movement
            lastControllerPosition = currentControllerPosition;
        }
    }

    private Vector3 GetControllerPosition(XRBaseInteractor interactor)
    {
        if (interactor is XRDirectInteractor directInteractor)
        {
            return directInteractor.attachTransform.position;
        }
        else if (interactor is XRSocketInteractor socketInteractor)
        {
            return socketInteractor.attachTransform.position;
        }
        return Vector3.zero;
    }
}