using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class PatrolState : State
{
    [Header("MOVEMENT")]
    public NavMeshAgent agent;

    public Vector2 idleTimeIntevral = new Vector2(1, 2);

    //ruta que sigue el enemigos
    public Transform[] waypoints;

    private int waypointsIndex;

    private float timer;

    [Header("DETECTION")]
    public float detectionRange = 8;

    public LayerMask detectionLayer;


    public override void OnEnter()
    {
        //Iniciar el recorrido desde el primer waypoint
        waypointsIndex = 0;
        //Inicializar el tiempo de Idle
        timer = Random.Range(idleTimeIntevral.x, idleTimeIntevral.y);
        agent.SetDestination(waypoints[waypointsIndex].position);


    }
    public override void OnUpdate()
    {
        Vector3 direction = waypoints[waypointsIndex].position - agent.transform.position;
        direction.y = 0;
        if (direction.sqrMagnitude <= agent.stoppingDistance + 0.01f)
        {
            //timer para eque este quieto
            timer -= Time.deltaTime;

            //cuando acaba el timer; pasa al siguiente waypoint
            if (timer <= 0)
            {
                //Reiniciar
                timer = Random.Range(idleTimeIntevral.x, idleTimeIntevral.y);
                waypointsIndex++;
                //Si ha llegado al último punto, vuelve a empezar desde el primero.
                if (waypointsIndex >= waypoints.Length)
                {
                    waypointsIndex = 0;
                }
                agent.SetDestination(waypoints[waypointsIndex].position);
            }

        }
        //Detectar target continuamente
        DetectTarget();
    }

    void DetectTarget()
    {
        //Detecta a su alrededor con un Overlap.Si detecta al jugador , cambia de estado
        Collider[] targets = Physics.OverlapSphere(agent.transform.position, detectionRange, detectionLayer);
        if (targets.Length > 0)
        {
            sm.ChangeState(stateToChange);

        }
    }

  




}
