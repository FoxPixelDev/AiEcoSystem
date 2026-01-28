using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics
{
    [TaskCategory("Custom")]
    [TaskDescription("Checks if a cactus is in front of the agent.")]
    public class IsCactusInSight : Conditional
    {
        public float detectionRange = 15f;
        public string cactusTag = "cactus";

        

        public override TaskStatus OnUpdate()
        {
            RaycastHit hit;
            Vector3 position = transform.position + Vector3.up * 0.5f;

            // Draw debug ray
            Debug.DrawRay(position, transform.forward * detectionRange, Color.yellow, Time.deltaTime);

            if (Physics.Raycast(position, transform.forward, out hit, detectionRange))
            {
                if (hit.collider.CompareTag(cactusTag))
                {
                    
                    Debug.Log($"Cactus detected: {hit.collider.gameObject.name}");
                    return TaskStatus.Success;
                }
            }

            
                return TaskStatus.Failure;
        }
    
    }
}