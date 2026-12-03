using UnityEngine;

public class ShootGun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePos;
    public ParticleSystem muzzleFlash;
    public AudioSource audioSource;
    public AudioClip shotSound;
    public float bulletSpeed = 20f;
    public float bulletTime = 5f;
    public float fireDelay = 0.5f;
    public bool gundelay = true;  
    public void FireBullet()
    {
        if (!gundelay) return; 

        GameObject newBullet = Instantiate(bulletPrefab, firePos.position, firePos.rotation);
        newBullet.GetComponent<Rigidbody>().linearVelocity = firePos.forward * bulletSpeed;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (audioSource != null && shotSound != null)
            audioSource.PlayOneShot(shotSound);

        Destroy(newBullet, bulletTime);

        gundelay = false;
        StartCoroutine(GunDelayCoroutine());
    }

    private System.Collections.IEnumerator GunDelayCoroutine()
    {
        yield return new WaitForSeconds(fireDelay);
        gundelay = true;
    }
}
