using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Combat, Attacking, Blocking
}
public class ComplexEnemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [Header("COMBAT")]
    public EnemyState state;
    //Distancia en la cual empeizar a estar en rango de "combate" y moverse alrededor poco a poco
    [SerializeField] private float combatRange = 3;
    //Posibles valores de rotación para calcular  la posición alrededor del objetivo
    [SerializeField] private int[] rotationAroundValues = new int[] {-5,5,-10,10,-15,15};
    [SerializeField] private float lookAtTargetSpeed = 4;
    //tiempo de espera de morverse alrededor del objetivo
    [SerializeField] private Vector2 moveAroundTimeInterval = new Vector2(1.5f, 2);
    //velocidad del agente cuando se impulsa para atacar
    [SerializeField] private float impulseSpeed = 10;
    //velocidad del agente por defecto cuando esta en combate
    [SerializeField] private float combatMovementSpeed = 1.5f;
    //distancia a la que se parará cuadno se impulse a atacar
    [SerializeField] private float attackStopDistance = 1.5f;
    //tiempo aleatorio antes de atacar
    [SerializeField] private Vector2 attackTimeInterval = new Vector2(2, 3);
    //probabilidad de bloquear un ataque cuando lo detecta
    [SerializeField] private float blockChance = .5f;


    private float timeToMoveAround;
    private float timeToAttacK;

    private NavMeshAgent agent;
    private PlayerAttacktDetectror attacktDetectror;

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        attacktDetectror = GetComponent<PlayerAttacktDetectror>();
        //No queremos que el agente mire hacia donde se mueve mientras está en combate
        agent.updateRotation = false;
        agent.speed = combatMovementSpeed;
        //para que no ataque nada mas empezar el combate, se incializa el timer
        timeToAttacK = Time.time + Random.Range(attackTimeInterval.x, attackTimeInterval.y);
    }

   
    void Update()
    {
      
        switch (state)
        {
            //COMBAT
            case EnemyState.Combat:
                MoveAroundTarget();
                LookAttarget();
                TrytoAttack();
                DetectPlayerAttack();
                break;
            //ATACANDO
            case EnemyState.Attacking:
                break;
            //
            case EnemyState.Blocking
               :
                break;
        }

    }
    void TrytoAttack()
    {
        if (Time.time >= timeToAttacK)
        {
            Attack();
        }
    }
    void Attack()
    {
        state = EnemyState.Attacking;
        Vector3 dirToTarget = transform.position - target.position;
        dirToTarget.y = 0;
        Vector3 attackDestination = transform.position + dirToTarget.normalized * attackStopDistance;
        agent.speed = impulseSpeed;
        agent.SetDestination(attackDestination);
        Invoke("EndAttack", 2);
    }

    public void EndAttack()
    {
        state = EnemyState.Combat;
        agent.speed = combatMovementSpeed;

        //cuando ha terminado de atacar vuelve a inicializar el pene no se que ha dicho fran se me ha olvidado perdon my bañera no se
        timeToAttacK = Time.time + Random.Range(attackTimeInterval.x, attackTimeInterval.y);
    }

    void DetectPlayerAttack()
    {
        bool attacktDetected = attacktDetectror.Detect();
        if(attacktDetected == true)
        {
            TryToBlockAttack();
        }
    }
    void TryToBlockAttack()
    {
        //calcula si bloquea el ataque o no
        if(Random.Range(0f, 1)<= blockChance)
        {
           
            //Cambiamos el etado a BLOQUEANDO
            state = EnemyState.Blocking;
            //Activar a la animacion de bloqueo
            anim.SetTrigger("Block");
        }
    }

    public void EndBlock()
    {
        //Cambiamos el estado a COMBATE
        state = EnemyState.Combat;
    }

    void LookAttarget()
    {
        Vector3 dirToTarget = target.position - transform.position;
        dirToTarget.y = 0;
        transform.rotation = Quaternion.Lerp(transform.rotation,
            Quaternion.LookRotation(dirToTarget.normalized), 
            Time.deltaTime * lookAtTargetSpeed);
    }
    Vector3 CalculatePositioonAround()
    {
        Vector3 dirFromTarget = transform.position - target.position;
        dirFromTarget.y = 0;
        //Calcular una rotación aleatoria dentro de los valores posibles
        int rotationAmount= rotationAroundValues[Random.Range(0, rotationAroundValues.Length)];
        //Rotar la dirección para calcular una nueva posición alrededro del objetivo 
        dirFromTarget = Quaternion.Euler(0, rotationAmount,0)* dirFromTarget;
        //Calcular la posición exacta alreedor del objetivo, mas cerca o más lejos
        Vector3 positionAround = dirFromTarget.normalized * Random.Range(combatRange -1, combatRange);
        //Anñadir la posición del objetivo para que sea respescto a él y no al respecto 0,0,0
        positionAround += target.position;
        return positionAround;
    }

    void MoveAroundTarget()
    {
        if(Time.time >= timeToMoveAround)
        {
            timeToMoveAround = Time.time + Random.Range(moveAroundTimeInterval.x, moveAroundTimeInterval.y);
            agent.SetDestination(CalculatePositioonAround());
        }
    }

    private void OnDrawGizmos()
    {
        if(target != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(target.position, combatRange);
            Gizmos.color = Color.hotPink;
            Gizmos.DrawWireSphere(target.position, attackStopDistance);


        }

    }
}
