using UnityEngine;

public class AB_VitalNecessity : StateMachineBehaviour
{
    private AnimalNPC npc;
    private float timer;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Como esto no es MonoBehaviour NO puede hacer GetComponent. Se tiene que hacer através del Animator
        npc = animator.GetComponent<AnimalNPC>();
        timer = Random.Range(npc.poopingTimerRange.x, npc.poopingTimerRange.y);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            //Cambiar al estado PATROL usando la propia transición
            animator.SetBool("IsIdle", true);
        }
        //En este estado va a dar vueltas
        animator.transform.Rotate(0, 500 * Time.deltaTime, 0);
    }


    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("IsSayori", false);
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
