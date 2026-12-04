// SlideDoor: a cabinet door you grab and slide along one axis (Hinged or sliding parts).
// It stays where you leave it. Past openedDistance it fires OnOpened (once).
// Put it on the Door object. It adds the XR Grab Interactable itself and uses the colliders
// of the door's children for grabbing. Same grab idea as PullHandle: the door only moves
// by how far your hand moves AFTER the grab.

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
public class SlideDoor : MonoBehaviour
{
    [Header("Tuning")]
    [Tooltip("Local direction the door slides to open. Flip the sign if it goes the wrong way.")]
    [SerializeField] Vector3 slideAxis = new Vector3(1f, 0f, 0f);
    [SerializeField] float maxSlide = 0.8f;          // world metres
    [SerializeField] float openedDistance = 0.5f;    // counts as open past this
    [SerializeField] float closedDistance = 0.05f;   // counts as closed below this

    [Header("Events")]
    public UnityEvent OnOpened;   // success for the step (sound, unlock food...)
    public UnityEvent OnClosed;

    XRGrabInteractable grab;
    IXRSelectInteractor hand;
    Vector3 startPos, grabHand, axis;
    float dist, grabDist;
    bool isOpen;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        grab.trackPosition = false;   // we move the door ourselves
        grab.trackRotation = false;
        grab.throwOnDetach = false;
        if (TryGetComponent(out Rigidbody rb)) { rb.isKinematic = true; rb.useGravity = false; }

        startPos = transform.localPosition;
        axis = slideAxis.normalized;
    }

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrab);
        grab.selectExited.RemoveListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        hand = args.interactorObject;
        grabHand = HandWorld();
        grabDist = dist;
    }

    void OnRelease(SelectExitEventArgs args) { hand = null; }

    void LateUpdate()
    {
        if (hand != null)
        {
            float moved = Vector3.Dot(HandWorld() - grabHand, WorldAxis());
            dist = Mathf.Clamp(grabDist + moved, 0f, maxSlide);
        }

        transform.position = StartWorld() + WorldAxis() * dist;

        if (!isOpen && dist >= openedDistance) { isOpen = true; OnOpened.Invoke(); }
        else if (isOpen && dist <= closedDistance) { isOpen = false; OnClosed.Invoke(); }
    }

    Vector3 HandWorld() { return hand.GetAttachTransform(grab).position; }

    Vector3 WorldAxis()
    {
        return transform.parent ? transform.parent.TransformDirection(axis).normalized : axis;
    }

    Vector3 StartWorld()
    {
        return transform.parent ? transform.parent.TransformPoint(startPos) : startPos;
    }

    // Call from the Reset button.
    public void ResetDoor()
    {
        hand = null; dist = 0f; isOpen = false;
        transform.localPosition = startPos;
    }
}
