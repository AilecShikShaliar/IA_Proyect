using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class AlertState : State
{
    //rango del Overlap
    public float hearingRange = 6;
    //Angulo de visión
    public float visionAngle = 90;
    public LayerMask detectionLayer;
    public NavMeshAgent agent;
    private Transform player;
    public override void OnEnter()
    {
        //Va a la última posición en la que vió al jugador (la posición en la que esté en ese momento)
        player = GameObject.FindWithTag("Player").transform;
        //Va a la última posición den la que vio al juador (la posición en la que esté en ese momento)
        agent.SetDestination(player.position);
    }

    public override void OnUpdate()
    {
        DetectPlayer();
    }
    
    void DetectPlayer()
    {
        //Primero comprueba alrededor con un Overlap
        Collider[] targets = Physics.OverlapSphere(agent.transform.position, hearingRange);
        if(targets.Length > 0 )
        {
            //Calcula la direción hacia el obj detectado (player)
            Vector3 dirToTarget = player.position - agent.transform.position;
            dirToTarget.y = 0;
            //Calcular el producto escalar entre la dirección en la que mira y donde esta el obj
            float dotProduct = Vector3.Dot(agent.transform.position, dirToTarget.normalized);
            //Comprobar si está en un grado de visión
            if(dotProduct > Mathf.Cos(visionAngle * 0.5f * Mathf.Deg2Rad))
            {
                //si detecta al objetivo cambia de estado
                sm.ChangeState(stateToChange);
            }
        }
    }


}
