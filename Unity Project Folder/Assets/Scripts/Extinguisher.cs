using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.XR.Interaction.Toolkit;

public class Extinguisher : MonoBehaviour
{
    [SerializeField] private float extinguishRate = 1.0f; //amount of fire extinguished per second

    [SerializeField] private Transform raycastOrigin = null;

    [SerializeField] private ParticleSystem waterHose;

    [SerializeField] private AudioSource SoundEffect;

    public TextMeshProUGUI taskTexts;

    private bool isPinRemoved = false;

    //[SerializeField] private XRSocketInteractor pinSocket;

    public void SetPinRemoved(bool removed) => isPinRemoved = removed;

    public void Fire()
    {
        // if (!isPinRemoved) return; // Don't spray if pin still in place
        if (!isPinRemoved) return; // 🔒 no spray if pin still in

        if (!waterHose.isPlaying)
        {
            SoundEffect.Play();
            waterHose.Play();
            taskTexts.color = Color.green;
        }


    }
   /* public void SetPinRemoved(bool removed)
    {
        isPinRemoved = removed;
    }*/

    public void StopFire()
    {
        if (waterHose.isPlaying)
        {
            SoundEffect.Stop();
            waterHose.Stop(); // lets particles fade naturally
        }
    }
    private bool IsRaycastingSomething(out RaycastHit hit) => Physics.Raycast(raycastOrigin.position, raycastOrigin.forward, out hit, 100f);

    private bool IsRaycastingFire(out Fire fire) 
    {
        fire = null;

        return IsRaycastingSomething(out RaycastHit hit) && hit.collider.TryGetComponent(out fire);
    }

    private void Start()
    {
        if (waterHose.isPlaying)
        {
            StopFire();
        }
    }

    private void Update()
    {
        if (waterHose.isPlaying && IsRaycastingFire(out Fire fire))
            ExtinguishFire(fire);
    }

    private void ExtinguishFire(Fire fire) 
    {
        fire.TryExtinguish(extinguishRate * Time.deltaTime);

    }
}
