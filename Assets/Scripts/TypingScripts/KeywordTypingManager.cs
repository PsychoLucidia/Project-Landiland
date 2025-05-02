using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class KeywordTypingManager : MonoBehaviour
{



    private List<WordData> remainingWordPool;
    private bool gameOver = false;

    [Header("Word Falling Settings")]
    public GameObject wordPrefab; // Prefab with TextMeshProUGUI
    public RectTransform canvasTransform;
    public float fallSpeed = 20f;
    public float bottomThresholdY = -400f;

    [Header("Word Source")]
    public List<WordData> wordDataList;

    [Header("Runtime Tracking")]
    private List<WordInstance> activeWords = new List<WordInstance>();
    private WordInstance currentTarget = null;
    private string currentInput = "";
    public List<WordData> completedWords = new List<WordData>();

    [Header("Spawn Settings")]
    public float spawnInterval = 2f;
    private float spawnTimer = 0f;




    void Start()
    {
        // Clone original list so original WordDataList stays unchanged
        remainingWordPool = new List<WordData>(wordDataList);
    }

    void Update()
    {
        HandleWordSpawning();
        HandleTypingInput();
        HandleWordFalling();
        CheckForMissedWords();
    }

    // Spawns new words from the WordData list
    void HandleWordSpawning()
    {
        if (gameOver || remainingWordPool.Count == 0) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnRandomWord();

            // Stop spawning if no more words left
            if (remainingWordPool.Count == 0 && activeWords.Count == 0)
            {
                EndGame();
            }
        }
    }
    void SpawnRandomWord()
    {
        if (remainingWordPool.Count == 0) return;

        int index = Random.Range(0, remainingWordPool.Count);
        WordData data = remainingWordPool[index];
        remainingWordPool.RemoveAt(index); // remove from pool

        GameObject wordObj = Instantiate(wordPrefab, canvasTransform);
        RectTransform rt = wordObj.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(Random.Range(-300f, 300f), 400f);

        TextMeshProUGUI text = wordObj.GetComponent<TextMeshProUGUI>();
        WordInstance wordInstance = new WordInstance(data, wordObj, text, rt);
        activeWords.Add(wordInstance);

        if (currentTarget == null)
            currentTarget = wordInstance;

        UpdateWordDisplay(wordInstance, 0);
    }


    // Handles keyboard typing input
    void HandleTypingInput()
    {
        if (currentTarget == null) return;

        foreach (char c in Input.inputString)
        {
            currentInput += c;
            string word = currentTarget.data.word;

            if (word.StartsWith(currentInput))
            {
                UpdateWordDisplay(currentTarget, currentInput.Length);

                if (currentInput == word)
                {
                    completedWords.Add(currentTarget.data);
                    Destroy(currentTarget.wordObject);
                    activeWords.Remove(currentTarget);
                    currentInput = "";
                    currentTarget = activeWords.Count > 0 ? activeWords[0] : null;
                }
            }
            else
            {
                // Incorrect character — reset input
                currentInput = "";
                UpdateWordDisplay(currentTarget, 0);
            }
        }
    }

    // Moves all words downward on screen
    void HandleWordFalling()
    {
        foreach (var word in activeWords)
        {
            word.rectTransform.anchoredPosition -= new Vector2(0, fallSpeed * Time.deltaTime);
        }
    }

    // Checks if any word has fallen below the threshold
    void CheckForMissedWords()
    {
        for (int i = activeWords.Count - 1; i >= 0; i--)
        {
            if (activeWords[i].rectTransform.anchoredPosition.y <= bottomThresholdY)
            {
                Debug.Log("Missed word: ???");
                Destroy(activeWords[i].wordObject);
                activeWords.RemoveAt(i);

                if (currentTarget != null && currentInput.Length > 0)
                    currentInput = "";

                currentTarget = activeWords.Count > 0 ? activeWords[0] : null;
            }
        }

        if (remainingWordPool.Count == 0 && activeWords.Count == 0 && !gameOver)
        {
            EndGame();
        }
    }
    void EndGame()
    {
        gameOver = true;
        Debug.Log("Game Over! All words completed or missed.");

        // Optional: show a Game Over screen, disable input, or trigger event
    }


    // Highlights typed characters
    void UpdateWordDisplay(WordInstance word, int typedCount)
    {
        string wordText = word.data.word;
        string typed = wordText.Substring(0, typedCount);
        string remaining = wordText.Substring(typedCount);
        word.textComponent.text = $"<color=orange>{typed}</color>{remaining}";
    }

    // WordInstance to track each falling word
    private class WordInstance
    {
        public WordData data;
        public GameObject wordObject;
        public TextMeshProUGUI textComponent;
        public RectTransform rectTransform;

        public WordInstance(WordData data, GameObject obj, TextMeshProUGUI text, RectTransform rect)
        {
            this.data = data;
            this.wordObject = obj;
            this.textComponent = text;
            this.rectTransform = rect;
        }
    }
}
