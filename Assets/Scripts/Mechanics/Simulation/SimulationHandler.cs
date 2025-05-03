using UnityEngine;

public class SimulationHandler : MonoBehaviour
{
    public static SimulationHandler Instance;

    [SerializeField] SimulationParts _currentPart;
    
    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(this); }
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnUpdateSimulationPart += SetCurrentPart;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnUpdateSimulationPart -= SetCurrentPart;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnUpdateSimulationPart -= SetCurrentPart;
    }

    void SetCurrentPart(SimulationParts part)
    {
        _currentPart = part;

        switch (part)
        {
            case SimulationParts.Prepare:
                break;
            case SimulationParts.Start:
                break;
            case SimulationParts.Compare:
                break;
            case SimulationParts.End:
                break;
        }
    }
}
