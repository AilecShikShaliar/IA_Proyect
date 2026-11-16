using UnityEngine;
using UnityEngine.AI;

[System.Serializable]

public class FindCoverState : State
{
    public float searchRange = 20;
    public LayerMask coverLayer;
    public float speedModifier = 3;
    public NavMeshAgent agent;

    public override void OnEnter()
    {
        
    }
    public override TransitionType OnUpdate()
    {
       return TransitionType.None;
    }
}
//Fanfic 
//Zanka x Jabber = esclavista
//Zanka: * camina por la esi *
//Jabber: Q PASA BRA
//Zanka: * gime del susto *
//Jabber : * se relame los labios y frota la palma de sus manos bra*
//Zanka: NO ME TOQUES * le pega un palazo *
//Jabber: * gime del golpe y cae al suelo *
//Zanka: ahora eres mi esclavo
//Jabber: SIIIIIIIIIIIIIIII owo
//FIN