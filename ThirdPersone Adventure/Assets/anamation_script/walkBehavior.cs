    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.AI;
    public class walkBehavior : StateMachineBehaviour
    {
        private float timer;
        private List<Transform> points = new List<Transform>();
        private NavMeshAgent agent;
        private Transform player;
        private float chaseRange = 10;
        // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
        override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
         timer = 0;
         GameObject[] pointsObject = GameObject.FindGameObjectsWithTag("Point");
         foreach (GameObject t in pointsObject)
         {
             points.Add(t.transform);
         }
         agent = animator.GetComponent<NavMeshAgent>();
         agent.SetDestination(points[0].position);
         
         player = GameObject.FindGameObjectWithTag("Player").transform;
        }

        // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
        override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (agent.remainingDistance <= agent.stoppingDistance)
            {
                agent.SetDestination(points[Random.Range(0, points.Count)].position);
            }
            
            timer += Time.deltaTime;
            if (timer >= 5)
            {
                animator.SetBool("isPatrolling", true);
            }
            
            float distance = Vector3.Distance(player.position, agent.transform.position);
            if (distance < chaseRange)
            {
                animator.SetBool("isChase", true);
            }
        }

        // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
        override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
           agent.SetDestination(agent.transform.position); 
        }
        
    }
