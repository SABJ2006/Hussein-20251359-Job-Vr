using UnityEngine;
public class BulletDetection : MonoBehaviour
{
    public int points = 10;
    public int penaltyPoints = 15;
    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Target")) 
            return;

        Vector3 hitPosition = collision.contacts[0].point;

        TargetInfo info = collision.gameObject.GetComponent<TargetInfo>();
        bool isPenalty = info != null && info.Penalty;
        
        if (isPenalty)
            Score.Instance.addScore(-penaltyPoints);
        else
            Score.Instance.addScore(points);

        TargetSpawner.Instance.TargetDestroyed(isPenalty);
        
        if (info != null && info.DestroyEffect != null)
            Instantiate(info.DestroyEffect, hitPosition, Quaternion.identity);
        
        if (info != null && info.hitSound != null)
            AudioSource.PlayClipAtPoint(info.hitSound, hitPosition);
        
        Destroy(collision.gameObject);
        Destroy(gameObject);
    }
}
