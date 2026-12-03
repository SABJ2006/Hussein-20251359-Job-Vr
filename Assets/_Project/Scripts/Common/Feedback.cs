using UnityEngine;
public class Feedback : MonoBehaviour
{
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip clip;
    [SerializeField] Renderer target;
    [SerializeField] Color color = Color.green;
    public void Play()
    {
        source.PlayOneShot(clip);
        target.material.color = color;
    }
}