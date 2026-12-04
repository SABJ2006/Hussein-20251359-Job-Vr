// SocketTagCheck: on a socket. Accepts only objects with the right tag (fires onCorrect);

// otherwise fires onWrong and ejects the object.

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
public class SocketTagCheck : MonoBehaviour
{
    [SerializeField] string acceptedTag;
    [SerializeField] UnityEvent onCorrect, onWrong;
    public void Check(SelectEnterEventArgs args)
    {
        if (args.interactableObject.transform.CompareTag(acceptedTag))
        {
            onCorrect.Invoke();
            return;
        }
        onWrong.Invoke();
        var socket = (XRSocketInteractor)args.interactorObject;
        socket.interactionManager.SelectExit(args.interactorObject, args.interactableObject);
    }
}