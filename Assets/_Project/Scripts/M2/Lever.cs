using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class SimpleLever : MonoBehaviour
{
    public float restAngle = 0f;      // lever up
    public float pulledAngle = 70f;   // lever down (use -70 if it goes the wrong way)
    public bool springBack = true;    // returns to rest when released
    public float springSpeed = 8f;

    [Range(0, 1)] public float value; // 0 = rest, 1 = fully pulled
    public UnityEvent onPulled;       // the action
    public UnityEvent onReleased;     // lever back at rest

    XRGrabInteractable grab;
    bool pulled;
    float angle;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        grab.trackPosition = false;
        grab.trackRotation = false;
        grab.throwOnDetach = false;
        GetComponent<Rigidbody>().isKinematic = true;
        angle = restAngle;
    }

    void Update()
    {
        if (grab.isSelected)
        {
            Vector3 hand = grab.interactorsSelecting[0].GetAttachTransform(grab).position;
            Transform space = transform.parent;
            Vector3 local = space ? space.InverseTransformPoint(hand) : hand;
            local -= transform.localPosition;

            float raw = Mathf.Atan2(local.z, local.y) * Mathf.Rad2Deg;
            angle = Mathf.Clamp(raw, Mathf.Min(restAngle, pulledAngle), Mathf.Max(restAngle, pulledAngle));
        }
        else if (springBack)
        {
            angle = Mathf.Lerp(angle, restAngle, 1f - Mathf.Exp(-springSpeed * Time.deltaTime));
        }

        transform.localRotation = Quaternion.Euler(angle, 0, 0);
        value = Mathf.InverseLerp(restAngle, pulledAngle, angle);

        if (!pulled && value > 0.9f) { pulled = true; onPulled.Invoke(); }
        else if (pulled && value < 0.2f) { pulled = false; onReleased.Invoke(); }
    }
}