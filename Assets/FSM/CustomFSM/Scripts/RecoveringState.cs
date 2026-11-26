using UnityEngine;

public class RecoveringState : State
{
    public override TransitionType OnUpdate()
    {
        return TransitionType.None;
    }
}
