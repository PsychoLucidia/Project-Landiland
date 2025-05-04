using UnityEngine;

public class MultisoundHandler : MonoBehaviour
{
    [SerializeField] AudioSource[] _sounds;
    
    void Awake()
    {
        _sounds = GetAudioSourcesFromChildren();
    }
    
    public void PlaySoundRandom()
    {
        if (_sounds.Length == 0) return;
        
        int randomIndex = Random.Range(0, _sounds.Length);
        AudioSource selectedSound = _sounds[randomIndex];
        
        selectedSound.Play();
    }

    AudioSource[] GetAudioSourcesFromChildren()
    {
        AudioSource[] audioSources = GetComponentsInChildren<AudioSource>();
        if (audioSources.Length == 0)
        {
            Debug.LogWarning("No AudioSource components found in children.");
            return null;
        }
        return audioSources;
    }
}

