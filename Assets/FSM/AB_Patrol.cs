using UnityEngine;

public class AB_Patrol : StateMachineBehaviour
{
    private AnimalNPC npc;
    private Vector3 destination;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        npc = animator.GetComponent<AnimalNPC>();
        //Mueve al agente a una posición aleatoria
        destination = npc.GetRandomPosition();
        npc.agent.SetDestination(destination);

    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Calcular dirección a destino
        Vector3 direction = destination - animator.transform.position;
        //Quitar altura de la dirección
        direction.y = 0;
        //comporbar si sea ha llegado al destino
        if(direction.sqrMagnitude <= npc.agent.stoppingDistance + 0.5)
        {
            ChooseAction(animator);
        }
        //Si deceta un objeto pegriloso en algún momento, pasa al estado FLEE
        if (npc.DetectDanger() != null)
        {
            animator.SetBool("IsFlee", true);
        }
    }

    void ChooseAction(Animator animator)
    {
        int choose = Random.Range(1, 11);
        //70% de probabilidad de hacer sus necesidades básicas, 30% de volver a IDLE
        if(choose <= 7)
        {
            animator.SetBool("IsSayori", true);
        }
        else
        {
            animator.SetBool("IsIdle", true);
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Cuando salga de este estado por la razón que sea, cambia el bool de IsPatroling a false
        animator.SetBool("IsPatroling", false);
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
