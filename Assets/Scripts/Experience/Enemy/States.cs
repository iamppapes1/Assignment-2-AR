using UnityEngine;

public class State
{
    protected Enemy enemy;
    protected StateMachine stateMachine;

    public State(Enemy enemy, StateMachine stateMachine)
    {
        this.enemy = enemy;
        this.stateMachine = stateMachine;
    }

    public virtual void EnterState(){}
    public virtual void ExitState(){}
    public virtual void FixedUpdate(){}
}

public class Alive : State
{
    public Alive(Enemy enemy, StateMachine stateMachine): base (enemy, stateMachine){}

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        enemy.Move();

        Vector3 magnitude = Camera.main.transform.position - enemy.transform.position;
        float distanceFromPlayer = magnitude.magnitude;

        if (distanceFromPlayer <= 2)
        {
            enemy.stateMachine.ChangeState(enemy.attackingState);
        }
    }
}

public class Attacking : State
{
    public Attacking(Enemy enemy, StateMachine stateMachine): base (enemy, stateMachine){}

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        Vector3 magnitude = Camera.main.transform.position - enemy.transform.position;
        float distanceFromPlayer = magnitude.magnitude;

        if (distanceFromPlayer > 2)
        {
            enemy.stateMachine.ChangeState(enemy.aliveState);
        }
    }
}

public class Dead : State
{
    public Dead(Enemy enemy, StateMachine stateMachine): base (enemy, stateMachine){}

    public override void EnterState()
    {
        base.EnterState();

        enemy.Die();
    }
}