using UnityEngine;
using UnityEngine.UI;

public class SuccessImageHandler : MonoBehaviour
{
    [SerializeField] CanvasGroup _canvasGroup;
    [SerializeField] Image _image;
    [SerializeField] AudioSource _sound;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _image = GetComponent<Image>();
        _sound = GetComponentInChildren<AudioSource>();
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnDateSuccess += DateSuccess;
    }
    
    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnDateSuccess -= DateSuccess;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnDateSuccess -= DateSuccess;
    }

    void DateSuccess(Sprite image)
    {
        _image.sprite = image;
        _canvasGroup.alpha = 0;
        LeanTween.alphaCanvas(_canvasGroup, 1, 0.5f).setOnComplete(() => {
            LeanTween.alphaCanvas(_canvasGroup, 0, 0.5f).setDelay(1f);
        });

        if (_sound != null)
            _sound.Play();
    }
}
