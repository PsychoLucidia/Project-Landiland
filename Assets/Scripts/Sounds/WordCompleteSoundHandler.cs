using UnityEngine;

public class WordCompleteSoundHandler : MonoBehaviour
{
    [SerializeField] AudioSource _wordCompleteSound;

    void Awake()
    {
        _wordCompleteSound = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnWordCompleted += PlayWordCompleteSound;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnWordCompleted -= PlayWordCompleteSound;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnWordCompleted -= PlayWordCompleteSound;
    }

    void PlayWordCompleteSound(string word)
    {
        if (_wordCompleteSound != null)
        {
            _wordCompleteSound.Play();
        }
    }
}
