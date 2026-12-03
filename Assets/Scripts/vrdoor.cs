using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.UI;

public class VrDoor : XRSimpleInteractable
{
    public Transform hinge;
    public Transform hand;
    public float startdoorangle;
    public float startHandangle;
    public float currentdoorangle;
    public float Doorangle;
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    { 
        if (hand == null) return;
    float handmoved = Mathf.DeltaAngle(HandAngle(), startHandangle);
    hinge.localRotation=Quaternion.Euler(0, startdoorangle + handmoved, 0);
    }

    protected override void OnSelectEntered(SelectEnterEventArgs interactor)
    {
        base.OnSelectEntered(interactor);
        hand = interactor.interactorObject.transform;
        startdoorangle = currentdoorangle;
        startHandangle = HandAngle();
        
     
    }
    
    protected override void OnSelectExited(SelectExitEventArgs interactor)
    {
        base.OnSelectExited(interactor);
        hand = null;
    }

    float HandAngle()
    {
        Vector3 handDir = hand.position - hinge.position;
        return Mathf.Atan2(handDir.x, handDir.y) * Mathf.Rad2Deg;
    }
}