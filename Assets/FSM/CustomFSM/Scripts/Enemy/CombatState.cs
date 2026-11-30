using UnityEngine;
using UnityEngine.AI;

[System.Serializable]

public class CombatState : State
{
    public NavMeshAgent agent;
    public Transform target;
    public float attackRange = 6;
    public float timeToAttack =.5f;
    public float rotationSpeed = 5;
    public EnemyShoot shoot;

    private float _attackTimer;
   

    public override void OnEnter()
    {
        //Si es la primera ves que entra al estado busca al jugador
        if(target == null)
        {
            target = GameObject.FindWithTag("Player").transform;
        }
        //Cambiar la stoppingDistance  por el rango de ataque para que pare cuando ataca
        agent.stoppingDistance += attackRange;
    }

    public override TransitionType OnUpdate()
    {
        agent.SetDestination(target.position);

        //Comprobar si esta en distancia de ataque
        Vector3 targetDir = target.position - agent.transform.position;
        targetDir.y = 0;
        if(targetDir.sqrMagnitude <= attackRange * attackRange)
        {
            Shoot();
        }

        //Mirar hacia el objetivo
        LookAtPlayer(targetDir);
        //si se queda sin balas , sale del estado con transición SALIR DEL COMBATE
        if(shoot.currentAmo <= 0)
        {
            return TransitionType.OutOfCombat;
        }

        return TransitionType.None;
    }
    public override void OnExit()
    {
        //Devolver la stoppingDistance a su valor origial
        agent.stoppingDistance -= attackRange;
    }

    void Shoot()
    {
        if(Time.time >= _attackTimer)
        {
            _attackTimer = Time.time + timeToAttack;
            shoot.ShootTarget(target);
        }
    }

    void LookAtPlayer(Vector3 playerDir)
    {
        //Calcular la rotación del Enemigo hacia el jugador 
        Quaternion rotation = Quaternion.LookRotation(playerDir);
        agent.transform.rotation = Quaternion.Slerp(agent.transform.rotation, rotation, Time.deltaTime * rotationSpeed);
    }

   
}
