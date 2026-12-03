using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class pinableobject : XRGrabInteractable
{
    private Transform board;
    private Rigidbody rb;
    public float gapfromboard = 0.01f ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>(); 
    }
    

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Board"))
        {
            board = other.gameObject.transform;
        }
        
    }
    
    
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Board"))
        {
            board = null;
        }
        
       }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        if (board != null)
        {
            rb.isKinematic = true;
        }
    }

    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
       
        rb.isKinematic = false;
        base.OnSelectEntering(args);
    }
}
