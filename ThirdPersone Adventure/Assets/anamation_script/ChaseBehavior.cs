using UnityEngine;
using UnityEngine.AI;
public class ChaseBehavior : StateMachineBehaviour
{
    Transform player;
    private NavMeshAgent agent;
    private float attackRange = 2;
    private float chaseRange = 10;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();
        agent.speed = 4;
        
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent.SetDestination(player.position);
        float distance = Vector3.Distance(player.position, animator.transform.position);
        if (distance < attackRange)
        {
            animator.SetBool("isAttack", true);
        }

        if (distance > chaseRange)
        {
          animator.SetBool("isChase", false);  
          animator.SetBool("isPatrolling", false);  
        }
    }
    
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent.SetDestination(agent.transform.position);
        agent.speed = 2;
    }
}
