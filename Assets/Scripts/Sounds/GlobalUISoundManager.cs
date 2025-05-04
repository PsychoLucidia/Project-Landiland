using UnityEngine;

public class GlobalUISoundManager : MonoBehaviour
{
    public static GlobalUISoundManager Instance { get; private set; }
    [SerializeField] AudioSource _selectSound;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    public void PlaySelectSound()
    {
        if (_selectSound != null)
        {
            _selectSound.Play();
        }
        else
        {
            Debug.LogWarning("Select sound not assigned in GlobalUISoundManager.");
        }
    }
}
