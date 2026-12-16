using UnityEngine;

public class Enemy : MonoBehaviour, Damagable, EnemyMove
{
    public float health {get; set;}
    [field: SerializeField] public float maxHealth {get; set;} = 3f;

    public StateMachine stateMachine;
    public Alive aliveState;
    public Attacking attackingState;
    public Dead deadState;

    private void Awake()
    {
        stateMachine = new StateMachine();
        aliveState = new Alive(this, stateMachine);
        attackingState = new Attacking(this, stateMachine);
        deadState = new Dead(this, stateMachine);
    }

    void Start()
    {
        health = maxHealth;
        transform.LookAt(Camera.main.transform);
        stateMachine.Init(aliveState);
    }

    void FixedUpdate()
    {
        stateMachine.currentState.FixedUpdate();
    }
    
    public void Damage(float value)
    {
        health -= value;

        if (health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        //TODO little scoring and death effect
        Destroy(gameObject);
    }

    public void Move(Vector3 direction, float force)
    {
        transform.position += direction * (Time.fixedDeltaTime * force);
    }
}
