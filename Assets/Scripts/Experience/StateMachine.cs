using UnityEngine;

public class StateMachine
{
    public State currentState;

    public void Init(State startState)
    {
        currentState = startState;
        startState.EnterState();
    }

    public void ChangeState(State state)
    {
        currentState.ExitState();
        currentState = state;
        currentState.EnterState();
    }
}
