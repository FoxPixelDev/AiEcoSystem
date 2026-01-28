using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class agentfsm : MonoBehaviour
{
    // ------------ FSM States --------------------
    enum State { Walking, Collecting, Emptying }
    State currentState = State.Walking; // Default state

    // ------------ Agent Properties --------------
    public float wanderRadius = 20f;
    public float wanderTimer = 5f;
    public float garbageDetectionRange = 10f;
    public float detectionAngle = 60f; // 60-degree cone
    public int maxGarbageCapacity = 5;

    // ------------ Garbage Management ------------
    public int currentGarbageCount = 0;
    public List<GameObject> collectedGarbage = new List<GameObject>();
    public Transform garbageBin;
    private NavMeshAgent agent;
    private float timer;

    // ------------ UI Canvas ---------------------
  
    public TextMeshProUGUI uiText;

    // ------------ Garbage Positioning -----------
    public Vector3 garbageOffset = new Vector3(0, 0, -2f);

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        timer = wanderTimer;
        SetRandomDestination();

       
        
    }

    void Update()
    {
        // Store previous state for comparison
        State previousState = currentState;

        switch (currentState)
        {
            case State.Walking:
                HandleWalkingState();
                CheckForGarbage(); // Always check while walking
                break;

            case State.Collecting:
                HandleCollectingState();
                break;

            case State.Emptying:
                HandleEmptyingState();
                break;
        }

        // Update UI text
        UpdateUI();

        // Log state changes
        if (previousState != currentState)
        {
            Debug.Log($"Agent switched to: {currentState}");
        }
    }

    void HandleWalkingState()
    {
        // Check if we've reached destination
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            timer += Time.deltaTime;

            if (timer >= wanderTimer)
            {
                SetRandomDestination();
                timer = 0;
            }
        }
    }

    void HandleCollectingState()
    {
        // Just collected, check capacity and decide next state
        if (currentGarbageCount >= maxGarbageCapacity)
        {
            currentState = State.Emptying;
        }
        else
        {
            currentState = State.Walking;
        }
    }

    void HandleEmptyingState()
    {
        // If we don't have a garbage bin, return to walking
        if (garbageBin == null)
        {
            currentState = State.Walking;
            return;
        }

        // Set destination to garbage bin
        agent.SetDestination(garbageBin.position);

        // Check if we've reached the bin
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            EmptyGarbage();
            currentState = State.Walking;
            SetRandomDestination();
        }
    }

    void SetRandomDestination()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void CheckForGarbage()
    {
        // Skip if already full or not in walking state
        if (currentGarbageCount >= maxGarbageCapacity || currentState != State.Walking)
            return;

        // Get all garbage objects in range
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, garbageDetectionRange);

        foreach (var collider in hitColliders)
        {
            if (collider.gameObject.layer == LayerMask.NameToLayer("Garbage"))
            {
                // Check if it's within the 60-degree cone in front of agent
                Vector3 directionToGarbage = collider.transform.position - transform.position;
                float angle = Vector3.Angle(transform.forward, directionToGarbage);

                if (angle <= detectionAngle / 2)
                {
                    // Check if we can reach it (not blocked)
                    RaycastHit hit;
                    if (Physics.Raycast(transform.position, directionToGarbage.normalized, out hit, garbageDetectionRange))
                    {
                        if (hit.collider.gameObject == collider.gameObject)
                        {
                            // Found garbage! Collect it
                            CollectGarbage(collider.gameObject);
                            currentState = State.Collecting;
                            return; // Collect only one at a time
                        }
                    }
                }
            }
        }
    }

    void CollectGarbage(GameObject garbage)
    {
        // Make the garbage a child of the agent
        garbage.transform.SetParent(transform);

        // Position it behind the agent with stacking
        Vector3 positionBehind = garbageOffset;
        positionBehind.y += currentGarbageCount * 0.3f;
        garbage.transform.localPosition = positionBehind;

        // Add to collection
        collectedGarbage.Add(garbage);
        currentGarbageCount++;

        // Disable physics/collider
        Collider garbageCollider = garbage.GetComponent<Collider>();
        if (garbageCollider != null)
            garbageCollider.enabled = false;

        Debug.Log($"Collected garbage. Total: {currentGarbageCount}/{maxGarbageCapacity}");
    }

    void EmptyGarbage()
    {
        if (currentGarbageCount == 0) return;

        // Destroy all collected garbage
        foreach (GameObject garbage in collectedGarbage)
        {
            Destroy(garbage);
        }

        // Clear the list and reset counter
        collectedGarbage.Clear();
        currentGarbageCount = 0;

        Debug.Log("Emptied all garbage!");
    }

    

    void UpdateUI()
    {
        if (uiText != null)
        {
            uiText.text = $"Agent\n" +
                         $"State: {currentState}\n" +
                         $"Garbage: {currentGarbageCount}/{maxGarbageCapacity}";
        }
    }

    // Gizmos for visualization
    void OnDrawGizmosSelected()
    {
        // Draw detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, garbageDetectionRange);

        // Draw 60-degree cone
        Gizmos.color = Color.green;
        Vector3 leftBoundary = Quaternion.Euler(0, -detectionAngle / 2, 0) * transform.forward * garbageDetectionRange;
        Vector3 rightBoundary = Quaternion.Euler(0, detectionAngle / 2, 0) * transform.forward * garbageDetectionRange;

        Gizmos.DrawRay(transform.position, leftBoundary);
        Gizmos.DrawRay(transform.position, rightBoundary);
        Gizmos.DrawLine(transform.position + leftBoundary, transform.position + rightBoundary);
    }
}