using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ExtinguisherPinLink : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor pinSocket;
    [SerializeField] private Extinguisher extinguisher;

    private void OnEnable()
    {
        pinSocket.selectEntered.AddListener(OnPinInserted);
        pinSocket.selectExited.AddListener(OnPinRemoved);
    }

    private void OnDisable()
    {
        pinSocket.selectEntered.RemoveListener(OnPinInserted);
        pinSocket.selectExited.RemoveListener(OnPinRemoved);
    }

    private void OnPinInserted(SelectEnterEventArgs args)
    {
        extinguisher.SetPinRemoved(false); // lock spray
    }

    private void OnPinRemoved(SelectExitEventArgs args)
    {
        extinguisher.SetPinRemoved(true); // unlock spray
    }
}
