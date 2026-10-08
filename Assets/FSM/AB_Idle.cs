using UnityEngine;

public class AB_Idle : StateMachineBehaviour
{
    private AnimalNPC npc;
    private float timer;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //Como esto no es MonoBehaviour NO puede hacer GetComponent. Se tiene que hacer através del Animator
        npc = animator.GetComponent<AnimalNPC>();
        timer = Random.Range(npc.idleTimerRange.x, npc.idleTimerRange.y);
    }


    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            //Cambiar al estado PATROL usando la propia transición
            animator.SetBool("IsPatroling", true);
        }
    }

}
