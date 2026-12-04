using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class PullHandle : MonoBehaviour
{
    [Header("Tuning")]
    [SerializeField] Vector3 pullAxis = new Vector3(0f, 0f, -1f);
    [SerializeField] float maxPull = 0.15f;
    [Range(0.1f, 1f)]
    [SerializeField] float triggerPercent = 0.8f;
    [SerializeField] float returnSpeed = 0.6f;
    [SerializeField] bool startLocked = false;

    [Header("Safety")]
    [SerializeField] float minHoldTime = 0.1f;

    [Header("Events")]
    public UnityEvent OnPulledFar;
    public UnityEvent OnActivated;
    public UnityEvent OnReleasedTooEarly;
    public UnityEvent OnReleasedLocked;

    XRGrabInteractable grab;
    Vector3 startPos;
    Quaternion startRot;
    Vector3 axis;

    float dist;
    float grabTime;

    bool held;
    bool crossed;
    bool locked;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();

        grab.trackRotation = false;
        grab.throwOnDetach = false;
        grab.movementType = XRBaseInteractable.MovementType.Instantaneous;

        if (TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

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

    void OnGrab(SelectEnterEventArgs args)
    {
        held = true;
        crossed = false;
        grabTime = Time.time;
    }

    void LateUpdate()
    {
        Vector3 offset = transform.localPosition - startPos;

        dist = Mathf.Clamp(
            Vector3.Dot(offset, axis),
            0f,
            maxPull
        );

        if (!held)
            dist = Mathf.MoveTowards(
                dist,
                0f,
                returnSpeed * Time.deltaTime
            );

        transform.localPosition = startPos + axis * dist;
        transform.localRotation = startRot;

        if (
            held &&
            !locked &&
            !crossed &&
            Time.time - grabTime > minHoldTime &&
            dist >= maxPull * triggerPercent
        )
        {
            crossed = true;
            OnPulledFar.Invoke();
        }
    }

    void OnRelease(SelectExitEventArgs args)
    {
        held = false;

        if (locked)
        {
            OnReleasedLocked.Invoke();
        }
        else if (
            crossed &&
            dist >= maxPull * triggerPercent
        )
        {
            OnActivated.Invoke();
        }
        else if (dist > 0.01f)
        {
            OnReleasedTooEarly.Invoke();
        }

        crossed = false;
    }

    public void SetLocked(bool value)
    {
        locked = value;
    }

    public void ResetHandle()
    {
        held = false;
        crossed = false;
        dist = 0f;

        transform.localPosition = startPos;
        transform.localRotation = startRot;
    }
}