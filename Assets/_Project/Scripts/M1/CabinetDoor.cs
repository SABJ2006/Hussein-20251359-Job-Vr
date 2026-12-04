// CabinetDoor: a hinged door you grab by its handle and swing open.
// Put this on the door HANDLE (needs XRSimpleInteractable + collider).
// The door is rotated around a "hinge" pivot object. Fires OnOpened once it passes openedAngle.

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSimpleInteractable))]
public class CabinetDoor : MonoBehaviour
{
    [Header("Setup")]
    [Tooltip("Empty object at the hinge edge. The door mesh and handle are children of it.")]
    [SerializeField] Transform hinge;
    [Tooltip("1 or -1. Flip it if the door opens the wrong way.")]
    [SerializeField] float openDirection = 1f;

    [Header("Tuning")]
    [SerializeField] float maxAngle = 100f;     // degrees the door can open
    [SerializeField] float openedAngle = 60f;   // counts as "open" past this
    [SerializeField] float closedAngle = 5f;    // counts as "closed" below this

    [Header("Events")]
    public UnityEvent OnOpened;   // success for the step (creak sound, light...)
    public UnityEvent OnClosed;

    XRSimpleInteractable interactable;
    IXRSelectInteractor hand;
    Quaternion startRot;
    float doorAngle, grabDoorAngle, grabHandAngle;
    bool isOpen;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        startRot = hinge.localRotation;
    }

    void OnEnable()
    {
        interactable.selectEntered.AddListener(OnGrab);
        interactable.selectExited.AddListener(OnRelease);
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnGrab);
        interactable.selectExited.RemoveListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        hand = args.interactorObject;
        grabDoorAngle = doorAngle;
        grabHandAngle = HandAngle();
    }

    void OnRelease(SelectExitEventArgs args) { hand = null; }

    void Update()
    {
        if (hand == null) return;

        // How far the hand has swung around the hinge since the grab.
        float swing = Mathf.DeltaAngle(grabHandAngle, HandAngle()) * openDirection;
        doorAngle = Mathf.Clamp(grabDoorAngle + swing, 0f, maxAngle);
        Apply();

        if (!isOpen && doorAngle >= openedAngle) { isOpen = true; OnOpened.Invoke(); }
        else if (isOpen && doorAngle <= closedAngle) { isOpen = false; OnClosed.Invoke(); }
    }

    // Angle of the hand around the hinge, seen from above.
    float HandAngle()
    {
        Vector3 pos = hand.GetAttachTransform(interactable).position;
        Transform p = hinge.parent;
        Vector3 local = p ? p.InverseTransformPoint(pos) : pos;
        local -= hinge.localPosition;
        return Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
    }

    void Apply() { hinge.localRotation = startRot * Quaternion.Euler(0f, doorAngle * openDirection, 0f); }

    // Call from the Reset button.
    public void ResetDoor()
    {
        hand = null; doorAngle = 0f; isOpen = false;
        Apply();
    }
}
