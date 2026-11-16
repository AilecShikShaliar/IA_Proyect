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
        FindCover();
    }
    public override TransitionType OnUpdate()
    {
       return TransitionType.None;
    }

    void FindCover()
    {
        Collider[] covers = Physics.OverlapSphere(agent.transform.position, coverLayer);
        if(covers.Length <= 0) return;
        //Buscar la posición  dentro de la NavMesh más cersana a la posición de la cobertura
        if(NavMesh.SamplePosition(covers[0].transform.position, out NavMeshHit hit, agent.height * 2, agent.areaMask))
        {
            Vector3 coverPos = hit.position;
            //Buscar la arista de la NavMesh más cersana a la posición de la cobertura
            //La arista guarda ña normal de la superficie, que es lo que nos interesa
            if (NavMesh.FindClosestEdge(covers[0].transform.position, out hit, agent.areaMask))
            {
                agent.SetDestination(hit.position);
            }
        }
       

    }
    public override void DrawGizmos()
    {
        Gizmos.color = Color.papayaWhip;
        Gizmos.DrawWireSphere(agent.transform.position, searchRange);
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