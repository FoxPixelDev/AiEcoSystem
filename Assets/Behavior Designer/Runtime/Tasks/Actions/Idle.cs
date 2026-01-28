using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks
{
    [TaskDescription("Wanders randomly until interrupted.")]
    [TaskIcon("{SkinColor}IdleIcon.png")]
    public class Wander : Action
    {
        public float wanderRadius = 20f;
        public float wanderTimer = 5f;
        private NavMeshAgent agent;
        private float timer;
        private bool hasDestination = false;

        public override void OnStart()
        {
            // Get the NavMeshAgent component
            agent = GetComponent<NavMeshAgent>();

            // Reset timer
            timer = wanderTimer;
            hasDestination = false;

            // Set initial random destination
            SetRandomDestination();
        }

        public override TaskStatus OnUpdate()
        {
            // If we have a destination and we've reached it
            if (hasDestination && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                // Start waiting timer
                timer += Time.deltaTime;

                // After waiting, set a new destination
                if (timer >= wanderTimer)
                {
                    SetRandomDestination();
                    timer = 0;
                }
            }
            // If we don't have a destination (shouldn't happen, but just in case)
            else if (!hasDestination)
            {
                SetRandomDestination();
            }

            // We're always running until interrupted
            return TaskStatus.Running;
        }

        void SetRandomDestination()
        {
            Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
            randomDirection += transform.position;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
                hasDestination = true;
            }
            else
            {
                // If we can't find a valid position, try again next frame
                hasDestination = false;
            }
        }

        public override void OnEnd()
        {
            // Optional: Stop the agent when this task ends
            if (agent != null)
            {
                agent.ResetPath();
            }
        }
    }
}