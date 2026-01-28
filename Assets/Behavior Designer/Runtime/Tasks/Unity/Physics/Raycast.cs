using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics
{
    [TaskCategory("Custom")]
    [TaskDescription("Checks if a tree is in front of the agent.")]
    public class IsTreeInSight : Conditional
    {
        public float detectionRange = 15f;
        public string treeTag = "tree";

       

        public override TaskStatus OnUpdate()
        {
            RaycastHit hit;
            Vector3 position = transform.position + Vector3.up * 0.5f;

            // Draw debug ray
            Debug.DrawRay(position, transform.forward * detectionRange, Color.green, Time.deltaTime);

            if (Physics.Raycast(position, transform.forward, out hit, detectionRange))
            {
                if (hit.collider.CompareTag(treeTag))
                {

                    Debug.Log($"Tree detected: {hit.collider.gameObject.name}");
                    return TaskStatus.Success;
                }
            }
            
                return TaskStatus.Failure;
            
        }
    }
}