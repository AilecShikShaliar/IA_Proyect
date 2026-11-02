using UnityEngine;

public class AB_Flee : StateMachineBehaviour
{
    private AnimalNPC npc;
    private Vector3 destination;


    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        npc = animator.GetComponent<AnimalNPC>();
        //cuando intenta huir , hay una probabilidad de que se ponga nervioso y se vaya a hacerse el  Sayori (cagar)
        if(Random.Range(1, 11) <= 2)
        {
            animator.SetBool("IsSayori", true);
            return;
        }
        //huir en cuanto entra en este estado
        destination = GetRunAwayPosition(animator);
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
        if (direction.sqrMagnitude <= npc.agent.stoppingDistance + 0.5)
        {
            //Cuando llega a su destino, comprueba si tiene algún tipo de peligro cerca
            //Si no l tiene, va al estado de IDLE
            if(npc.DetectDanger() == null)
            {
                animator.SetBool("IsIdle", true);
            }
            else //Si cuando huye sugue tieneindo un objt peligroso cerca, vuelve a huirss
            {
                destination= GetRunAwayPosition(animator);
                npc.agent.SetDestination(destination);
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("IsFlee", false);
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

    private Vector3 GetRunAwayPosition(Animator anim)
    {
        if (npc.DetectDanger() == null)
        {
            
            return npc.GetRandomPosition();
        }
        //Calcular la direcció en la que e encuentra el objeto peligroso
        Vector3 direction = anim.transform.position - npc.DetectDanger().position;
        //Calcular rotación aleatoria
        int randomRotation = Random.Range(0, Mathf.RoundToInt (npc.runAwayAngle * 0.5f));
        //Aplicar una rotación a la dirección de huida. IMPORTANTE: Mantener el orden de lo elementos 
        direction = Quaternion.Euler(0, randomRotation, 0) * direction.normalized;
        //Calcular y devolver la posición sumando la nueva dirección a la posición actual 
        return anim.transform.position + direction.normalized * npc.runAwayDistance;

    }
}
