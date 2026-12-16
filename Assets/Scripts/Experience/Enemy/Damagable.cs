using UnityEngine;

public interface Damagable
{
    float health {get; set;}
    float maxHealth {get; set;}

    void Damage(float value);
    void Die();
}
