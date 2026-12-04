// PullHandle: a handle you grab and pull along one axis. It springs back when released.
// If it was pulled far enough when released, it fires OnActivated (e.g. start the shredder).
// Pulled too little -> OnReleasedTooEarly. Locked (e.g. nothing inside) -> OnReleasedLocked.
// Hook the events to your MomentController, sounds and lights in the Inspector.

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class PullHandle : MonoBehaviour
{
    [Header("Tuning")]
    [Tooltip("Local direction the handle moves when pulled. Try (0,0,-1), (0,0,1), (0,-1,0)...")]
    [SerializeField] Vector3 pullAxis = new Vector3(0f, 0f, -1f);
    [SerializeField] float maxPull = 0.15f;             // metres
    [Range(0.1f, 1f)]
    [SerializeField] float triggerPercent = 0.8f;       // how far counts as "pulled enough"
    [SerializeField] float returnSpeed = 0.6f;          // metres per second when released
    [SerializeField] bool startLocked = false;

    [Header("Events")]
    public UnityEvent OnPulledFar;          // while held, passed the threshold (click sound / light)
    public UnityEvent OnActivated;          // released after a full pull = SUCCESS
    public UnityEvent OnReleasedTooEarly;   // wrong action: not pulled far enough
    public UnityEvent OnReleasedLocked;     // wrong action: pulled while locked

    XRGrabInteractable grab;
    Vector3 startPos;
    Quaternion startRot;
    Vector3 axis;
    float dist;
    bool held, crossed, locked;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        grab.trackRotation = false;
        grab.throwOnDetach = false;
        grab.movementType = XRBaseInteractable.MovementType.Instantaneous;
        if (TryGetComponent(out Rigidbody rb)) { rb.isKinematic = true; rb.useGravity = false; }

        startPos = transform.localPosition;
        startRot = transform.localRotation;
        axis = pullAxis.normalized;
        locked = startLocked;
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

    void OnGrab(SelectEnterEventArgs args) { held = true; crossed = false; }

    void OnRelease(SelectExitEventArgs args)
    {
        held = false;
        if (locked) OnReleasedLocked.Invoke();
        else if (crossed) OnActivated.Invoke();
        else if (dist > 0.01f) OnReleasedTooEarly.Invoke();
        crossed = false;
    }

    // Runs after XRI moves the object, so we can clamp it to the rail.
    void LateUpdate()
    {
        Vector3 offset = transform.localPosition - startPos;
        dist = Mathf.Clamp(Vector3.Dot(offset, axis), 0f, maxPull);
        if (!held) dist = Mathf.MoveTowards(dist, 0f, returnSpeed * Time.deltaTime);

        transform.localPosition = startPos + axis * dist;
        transform.localRotation = startRot;

        if (held && !locked && !crossed && dist >= maxPull * triggerPercent)
        {
            crossed = true;
            OnPulledFar.Invoke();
        }
    }

    // Call from the MomentController / socket events (e.g. unlock when an item is inside).
    public void SetLocked(bool value) { locked = value; }

    // Call from the Reset button.
    public void ResetHandle()
    {
        held = false; crossed = false; dist = 0f;
        transform.localPosition = startPos;
        transform.localRotation = startRot;
    }
}