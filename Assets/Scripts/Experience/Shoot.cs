using UnityEngine;
using UnityEngine.InputSystem;

public class Shoot : MonoBehaviour
{
    public float cooldown = 0.25f;
    public float lastShot = 0;
    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
        if (Time.time - lastShot >= cooldown)
            {
                lastShot = Time.time;
                Debug.Log("Shot");
                RaycastHit hit;
                if (Physics.Raycast(gameObject.transform.position, gameObject.transform.forward, out hit, 10))
                {
                    Enemy enemy = hit.transform.gameObject.GetComponent<Enemy>();
                    enemy.Damage(1);
                }
            }
    }
}
