using UnityEngine;

public class UIManagerHelper : MonoBehaviour
{
    void Awake()
    {
        SingletonChecker();
    }

    void SingletonChecker()
    {
        if (UIManager.Instance == null)
            Debug.LogError("UIManagerHelper (" + gameObject.name + ") could not find UIManager.");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
