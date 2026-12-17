using UnityEngine;
using UnityEngine.InputSystem;

public class Shoot : MonoBehaviour
{
    public float cooldown = 0.25f;
    public float lastShot = 0;
    private AudioClip shotgunSFX;
    private AudioSource audioSource;
    void Start()
    {
        shotgunSFX = Resources.Load<AudioClip>("Sound/ShotGunSFX");
        audioSource = gameObject.GetComponent<AudioSource>();
    }
    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
        if (Time.time - lastShot >= cooldown)
            {
                lastShot = Time.time;
                audioSource.PlayOneShot(shotgunSFX);
                RaycastHit hit;
                if (Physics.Raycast(gameObject.transform.position, gameObject.transform.forward, out hit, 10))
                {
                    Enemy enemy = hit.transform.gameObject.GetComponent<Enemy>();
                    enemy.Damage(1);
                }
            }
    }
}
