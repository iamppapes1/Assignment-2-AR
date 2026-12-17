using System.Collections.Generic;
using UnityEngine;

public class Cacodemon : Enemy
{
    private DoomExperience experience;
    public float speed = 1;

    public void Init(DoomExperience experience)
    {
        this.experience = experience;
    }

    public override void Die()
    {
        base.Die();
        experience.currentlySpawned.Remove(gameObject);

        Destroy(gameObject);
    }

    public override void Move()
    {
        base.Move();

        transform.position += transform.forward * (Time.fixedDeltaTime * speed);
    }
}
