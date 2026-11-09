using UnityEngine;

//abstract srive para indicar que esta clase sólo sirve para heredar de ella
[System.Serializable]

public abstract class State
{
    public string name = "State";

    //estado a al que tiene que cambiar para que se cumpla la condición
    public State stateToChange;

    //La máquina de estados con la que debe cambiar de uno a otro
    protected StateMachine sm;

    public void Setup(StateMachine stateMachine, State state)
    {
        sm = stateMachine;
        stateToChange = state;
    }
    public virtual void OnEnter()
    {

    }
    public virtual void OnUpdate()
    {

    }
    public virtual void OnExit()
    {

    }
}
