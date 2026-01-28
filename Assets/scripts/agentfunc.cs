using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class agentfunc : MonoBehaviour
{
    // =================== GARBAGE VARIABLES ===================
    [Header("Garbage Variables")]
    [SerializeField] public float airPollution;          // A (0–100)
    [SerializeField] public int visibleWasteCount;        // W
    [SerializeField] public float humanDensity;           // C (0–3)
    [SerializeField] public float maxHumanDensity = 3f;   // Cmax
    [SerializeField] public float areaSensitivity = 1f;   // S (0–1)

    // =================== TREE VARIABLES ===================
    [Header("Plant Tree Variables")]
    [SerializeField] public float rainfall;               // p (mm/day)
    [SerializeField] public float temperature = 22f;      // T (°C)
    [SerializeField] public float soilHumidity;            // H (%)
    [SerializeField] public float treeDensity;             // D (0–1)

    // =================== WATER VARIABLES ===================
    [Header("Water Variables")]
    [SerializeField] public float currentTemperature;
    [SerializeField] public float optimalTemperature = 22f;

    // =================== REFERENCES ===================
    private NavMeshAgent agent;
    public Transform waterPoint;
    public GameObject treePrefab;
    public TextMeshProUGUI uiText;

    // =================== GARBAGE SETTINGS ===================
    [Header("Garbage Detection")]
    public float garbageDetectionRange = 8f;
    public LayerMask garbageLayer;
    public Vector3 garbageCarryOffset = new Vector3(0, 0, -1.5f);

    // =================== INTERNAL STATE ===================
    private bool isBusy = false;
    private GameObject carriedGarbage;

    private enum AgentState
    {
        PlantTree,
        WaterPlants,
        CollectGarbage
    }

    private AgentState currentState;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (isBusy) return;

        ChooseBestAction();
        ExecuteAction();
        UpdateUI();
    }

    // =================== UTILITY FUNCTIONS ===================

    float UtilityCollectGarbage()
    {
        float W = visibleWasteCount;
        float A = Mathf.Clamp01(airPollution / 100f);
        float C = humanDensity;
        float S = areaSensitivity;

        return (W / (W + 1f)) * Mathf.Pow(A, 2f) * (1f + C / maxHumanDensity) * S;
    }

    float UtilityPlantTree()
    {
        float p = rainfall / (rainfall + 10f);
        float H = soilHumidity / 100f;
        float tempFactor = Mathf.Exp(-Mathf.Pow(temperature - 22f, 2f) / 22f);

        return (1f - treeDensity) * p * H * tempFactor;
    }

    float UtilityWaterPlants()
    {
        float k = 0.3f;
        float x = currentTemperature - optimalTemperature;
        return 1f / (1f + Mathf.Exp(-k * x));
    }

    // =================== DECISION MAKING ===================

    void ChooseBestAction()
    {
        float g = UtilityCollectGarbage();
        float p = UtilityPlantTree();
        float w = UtilityWaterPlants();

        float max = Mathf.Max(g, p, w);

        if (max == g) currentState = AgentState.CollectGarbage;
        else if (max == p) currentState = AgentState.PlantTree;
        else currentState = AgentState.WaterPlants;
    }

    // =================== ACTION EXECUTION ===================

    void ExecuteAction()
    {
        switch (currentState)
        {
            case AgentState.CollectGarbage:
                TryCollectGarbage();
                break;

            case AgentState.PlantTree:
                TryPlantTree();
                break;

            case AgentState.WaterPlants:
                StartCoroutine(WaterRoutine());
                break;
        }
    }

    // =================== COLLECT GARBAGE ===================

    void TryCollectGarbage()
    {
        if (carriedGarbage != null) return;

        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, garbageDetectionRange, garbageLayer))
        {
            carriedGarbage = hit.collider.gameObject;
            carriedGarbage.transform.SetParent(transform);
            carriedGarbage.transform.localPosition = garbageCarryOffset;

            Collider col = carriedGarbage.GetComponent<Collider>();
            if (col) col.enabled = false;

            visibleWasteCount = Mathf.Max(0, visibleWasteCount - 1);
            airPollution = Mathf.Max(0, airPollution - 5f);

            Debug.Log("🗑 Garbage collected");
        }
    }

    // =================== PLANT TREE ===================

    void TryPlantTree()
    {
        Vector3 randomPos = transform.position + Random.insideUnitSphere * 5f;
        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomPos, out hit, 3f, NavMesh.AllAreas))
        {
            Instantiate(treePrefab, hit.position, Quaternion.identity);
            treeDensity = Mathf.Clamp01(treeDensity + 0.05f);

            Debug.Log("🌱 Tree planted");
        }
    }

    // =================== WATER PLANTS ===================

    IEnumerator WaterRoutine()
    {
        isBusy = true;
        agent.SetDestination(waterPoint.position);

        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
            yield return null;

        yield return new WaitForSeconds(2f);

        soilHumidity = Mathf.Clamp(soilHumidity + 10f, 0f, 100f);
        Debug.Log("💧 Plants watered");

        isBusy = false;
    }

    // =================== UI ===================

    void UpdateUI()
    {
        if (!uiText) return;

        uiText.text =
            $"State: {currentState}\n" +
            $"Garbage Utility: {UtilityCollectGarbage():0.00}\n" +
            $"Plant Utility: {UtilityPlantTree():0.00}\n" +
            $"Water Utility: {UtilityWaterPlants():0.00}";
    }
}
