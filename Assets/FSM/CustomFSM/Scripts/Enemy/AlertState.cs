using Unity.VisualScripting;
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

    //Capas para los obstaculos que tapan la visión
    public LayerMask obstacleLayer;
    //
    public Vector3 eyePosOffset;

    private Transform player;
   
    public override void OnEnter()
    {
        
        //Va a la última posición en la que vió al jugador (la posición en la que esté en ese momento)
        player = GameObject.FindWithTag("Player").transform;
        //Va a la última posición den la que vio al juador (la posición en la que esté en ese momento)
        agent.SetDestination(player.position);
    }

    public override TransitionType OnUpdate()
    {
  
        //Primero comprueba alrededor con un Overlap
        Collider[] targets = Physics.OverlapSphere(agent.transform.position, hearingRange);
        if (targets.Length > 0)
        {
            //Calcula la direción hacia el obj detectado (player)
            Vector3 dirToTarget = player.position - agent.transform.position;
            dirToTarget.y = 0;
            //Calcular el producto escalar entre la dirección en la que mira y donde esta el obj
            float dotProduct = Vector3.Dot(agent.transform.position, dirToTarget.normalized);
            //Comprobar si está en un grado de visión
            if (dotProduct > Mathf.Cos(visionAngle * 0.5f * Mathf.Deg2Rad))
            {
                if(IsTagetInSight(dirToTarget) == true)
                {
                    //Si detecta al jugador (Zanka)devue+lve transición a PLAYER* DETECTED*
                    return TransitionType.PlayerDetected;

                }
                
            }
        }
        //Si llega a la posición donde ve a : Zanka
        if(agent.remainingDistance <= agent.stoppingDistance * 0.1f)
        {
            //677676767676
            return TransitionType.PlayerLost;
        }

        //6TU1 PADRE61  BOMB67IIL6A7S 67QUE 6T7NEO6 7Q67UE67N6NJ7LÑ666J7KL6SDN76JKLA7S6DN76S7a67ña6sdj767a67DJSK67676


        return TransitionType.None;
    }
    //Devuelve true o flase según si tiene línea de visión con el objetivo o no
    bool IsTagetInSight(Vector3 dirToTarget)
    {
        Debug.DrawRay(agent.transform.position + eyePosOffset, dirToTarget, Color.bisque);
        //el jugador es visible si el rayo que compruba obstáculos No detecta mada
        return Physics.Raycast(agent.transform.position + eyePosOffset, 
            dirToTarget.normalized, dirToTarget.magnitude, obstacleLayer);
    }
    
   


}
