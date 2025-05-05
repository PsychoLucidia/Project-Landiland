using System.Collections.Generic;
using UnityEngine;

public class WordSpawner : MonoBehaviour
{
    public static WordSpawner Instance { get; private set; }

    [SerializeField] GameObject _wordPrefab;
    [SerializeField] Vector2 _spawnXStartRange;
    [SerializeField] Vector2 _spawnXEndRange;
    [SerializeField] float _spawnYPosition = 400;
    [SerializeField] float _minFallSpeed = 20f;
    [SerializeField] float _maxFallSpeed = 40f;
    [SerializeField] float speedMultiplier = 2.25f;


    void Awake()
    {
        SingletonInit();
    }

    void SingletonInit()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    [ContextMenu("Spawn Word")]
    public void SpawnWord(string word, NPCData npcData)
    {
        GameObject wordInstance = Instantiate(_wordPrefab, this.transform);
        RectTransform rt = wordInstance.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(Random.Range(_spawnXStartRange.x, _spawnXEndRange.x), _spawnYPosition);
        rt.localScale = new Vector3(1, 1, 1);
        TextHandler textHandler = wordInstance.GetComponent<TextHandler>();

        textHandler.TextToMatch = word;
        textHandler.data = npcData;
        textHandler.SetFallSpeed(Random.Range(_minFallSpeed * (1 + (speedMultiplier * GameManager.Instance.speedModifier)), _maxFallSpeed * (1 + (speedMultiplier * GameManager.Instance.speedModifier))));
    }
}
