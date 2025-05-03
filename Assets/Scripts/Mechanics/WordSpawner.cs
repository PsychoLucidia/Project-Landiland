using System.Collections.Generic;
using UnityEngine;

public class WordSpawner : MonoBehaviour
{
    [SerializeField] List<string> _wordsToSpawn;
    [SerializeField] GameObject _wordPrefab;
    [SerializeField] Vector2 _spawnXStartRange;
    [SerializeField] Vector2 _spawnXEndRange;
    [SerializeField] float _spawnYPosition = 400;

    [ContextMenu("Spawn Word")]
    public void SpawnWord()
    {
        GameObject wordInstance = Instantiate(_wordPrefab, this.transform);
        RectTransform rt = wordInstance.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(Random.Range(_spawnXStartRange.x, _spawnXEndRange.x), _spawnYPosition);
        rt.localScale = new Vector3(1, 1, 1);
        TextHandler textHandler = wordInstance.GetComponent<TextHandler>();

        textHandler.TextToMatch = _wordsToSpawn[0];
        _wordsToSpawn.RemoveAt(0);
    }
}
