using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("STATES")]
    [SerializeField] private PatrolState _patrol;
    [SerializeField] private CombatState _combat;
    [SerializeField] private AlertState _alert;
    [SerializeField] private FindCoverState _findCover;
    [SerializeField] private RecoveringState _recovering;



    private StateMachine _stateMachine;
  

    void Start()
    {
        //Crear y guardar una máquina de estado
        _stateMachine = new StateMachine();
        //Empezar en un estado
        _stateMachine.ChangeState(_patrol);

        //Configurar las transiciones
        //PATROL --> ALERT
        _stateMachine.AddTransition(_patrol, _alert, TransitionType.PlayerDetected);
        //ALERT --> COMBAT
        _stateMachine.AddTransition(_alert, _combat, TransitionType.PlayerDetected);
        //ALERT --> PATROL
        _stateMachine.AddTransition(_alert, _patrol, TransitionType.PlayerLost);
        //FIND COVER ----> RECOVERING
        _stateMachine.AddTransition(_findCover, _recovering, TransitionType.BehindCover);
        //RECOVERING ---> COMBAT
        _stateMachine.AddTransition(_recovering,_combat, TransitionType.Timeout);
        //COMBAT ---> FIND COVER
        _stateMachine.AddTransition(_combat, _findCover, TransitionType.OutOfCombat);
    }

  
    void Update()
    {
        //Se llama a la función Update de la másquena de estados
        _stateMachine.Update();
    }

    private void OnDrawGizmos()
    {
        //Rango de alerta
        Gizmos.color = Color.darkRed;
        Gizmos.DrawWireSphere(transform.position, _combat.attackRange);

        //Rango de detección
        Gizmos.color = Color.navajoWhite;
        Gizmos.DrawWireSphere(transform.position, _patrol.detectionRange);

        //Rango de visión
        Gizmos.color = Color.blueViolet;
        Gizmos.DrawWireSphere(transform.position, _alert.hearingRange);
    }
}
