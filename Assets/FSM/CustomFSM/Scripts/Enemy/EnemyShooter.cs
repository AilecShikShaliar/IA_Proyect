using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("STATES")]
    [SerializeField] private PatrolState _patrol;
    [SerializeField] private CombatState _combat;
    [SerializeField] private AlertState _alert;
    [SerializeField] private FindCoverState _findCover;


    private StateMachine _stateMachine;
  

    void Start()
    {
        //Crear y guardar una máquina de estado
        _stateMachine = new StateMachine();
        //Empezar en un estado
        _stateMachine.ChangeState(_findCover);

        //Configurar las transiciones
        //PATROL --> ALERT
        _stateMachine.AddTransition(_patrol, _alert, TransitionType.PlayerDetected);
        //ALERT --> COMBAT
        _stateMachine.AddTransition(_alert, _combat, TransitionType.PlayerDetected);
        //ALERT --> PATROL
        _stateMachine.AddTransition(_alert, _patrol, TransitionType.PlayerDetected);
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
