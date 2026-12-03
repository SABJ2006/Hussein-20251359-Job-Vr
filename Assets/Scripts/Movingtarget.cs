using UnityEngine;
public class Movingtarget : MonoBehaviour
{
    public float moveDistance = 3f;
    public float moveSpeed = 2f;
    Vector3 startPos;
    void Start() => startPos = transform.position;
    void Update()
    {
        float offset = Mathf.PingPong(Time.time * moveSpeed, moveDistance) - moveDistance / 2f;
        transform.position = startPos + transform.right * offset;
    }
}


