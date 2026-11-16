using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("STATES")]
    [SerializeField] private PatrolState _patrol;
    [SerializeField] private CombatState _combat;
    [SerializeField] private AlertState _alert;

    private StateMachine _stateMachine;
  

    void Start()
    {
        //Crear y guardar una máquina de estado
        _stateMachine = new StateMachine();
        //Empezar en un estado
        _stateMachine.ChangeState(_patrol);
        //Asignar los estados a cambiar cuando se cumplan condiciones 
        _patrol.Setup(_stateMachine, _alert);
        _alert.Setup(_stateMachine, _combat);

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
