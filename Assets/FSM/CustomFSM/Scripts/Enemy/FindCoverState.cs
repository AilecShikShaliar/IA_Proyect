using UnityEngine;
using UnityEngine.AI;

[System.Serializable]

public class FindCoverState : State
{
    public float searchRange = 20;
    public LayerMask coverLayer;
    public float speedModifier = 3;
    public NavMeshAgent agent;
    //Escala el mínimo que considerará una cobertura
    public float minimunDotProduct = -.5f;
    //Caundo busca cobertura en el lado contrario del obk, caunto desplaza la posición 
    public float normalDisplacement = 2f;
    public Transform player;
    
    

    public override void OnEnter()
    {
        if(player == null)
        {
            player = GameObject.FindWithTag("Player").transform;
        }
        FindCover();
    }
    public override TransitionType OnUpdate()
    {
        //Si llega a la posición donde se esnconde : Zanka
        if (agent.remainingDistance <= agent.stoppingDistance * 0.1f)
        {
            //677676767676 ESCONDIDO67676767696969696969676767
            return TransitionType.BehindCover;
        }

        return TransitionType.None;
    }

    void FindCover()
    {
        Collider[] covers = Physics.OverlapSphere(agent.transform.position, coverLayer);
        if(covers.Length <= 0) return;

       

        //Buscar la posición  dentro de la NavMesh más cersana a la posición de la cobertura
        if(NavMesh.SamplePosition(covers[0].transform.position, out NavMeshHit hit, agent.height * 2, agent.areaMask))
        {
            //Calcular la posición de la cobertura ya dentro de NavMesh
            Vector3 coverPos = hit.position;
            //calcular la dirección de la cobertura hacia el juagador
            Vector3 dirToTarget = (player.position - coverPos).normalized;

            //Buscar la arista de la NavMesh más cersana a la posición de la cobertura
            //La arista guarda ña normal de la superficie, que es lo que nos interesa
            if (NavMesh.FindClosestEdge(covers[0].transform.position, out hit, agent.areaMask))
            {
                //Si es una cobertura válida, se mueve hacia allí
                if(IsValidCover(dirToTarget, hit.normal) == true)
                {
                    agent.SetDestination(hit.position);
                }
                //Si no es una cobertura válida hay que buscar una posición en el borde contrario
                else
                {
                    //67676767676767
                    FindOppositeEdge(coverPos, hit.normal);
                }
            }
        }

    }
    //Busca ina cobertura en el borde contrario al que se haya econtrado primero
    void FindOppositeEdge(Vector3 coverPos, Vector3 normalDir)
    {
        //Desplazar la posición de la cobertura hacia el lado contrario para encontrar ese borde
        coverPos -= normalDir * normalDisplacement;
        if (NavMesh.SamplePosition(coverPos, out NavMeshHit hit, agent.height * 2, agent.areaMask))
        {
            //Calcular la posición de la cobertura ya dentro de NavMesh
            coverPos = hit.position;
            //67
            //calcular la dirección de la cobertura hacia el juagador
            Vector3 dirToTarget = (player.position - coverPos).normalized;

            //Buscar la arista de la NavMesh más cersana a la posición de la cobertura
            //La arista guarda ña normal de la superficie, que es lo que nos interesa
            if (NavMesh.FindClosestEdge(coverPos, out hit, agent.areaMask))
            {
                //Si es una cobertura válida, se mueve hacia allí
                if (IsValidCover(dirToTarget, hit.normal) == true)
                {
                    agent.SetDestination(hit.position);
                }

            }
        }

        
    }
       

    private bool IsValidCover(Vector3 dirToTarget, Vector3 coverNormal)
    {
        //Calcular El prodcuto escalar entre la dirección de la cobertura dal jugador y la normal de la cobertura67
        float dotProduct = Vector3.Dot(dirToTarget, coverNormal);
        //Si ambas direcciones son contrarias, la cobertura válida67
        return dotProduct < minimunDotProduct;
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