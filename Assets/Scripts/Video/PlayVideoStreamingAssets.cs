using UnityEngine;
using UnityEngine.Video;
using UnityEngine.Networking;
using System.IO;
using System.Collections;

public class PlayVideoStreamingAssets : MonoBehaviour
{
    [SerializeField] VideoPlayer videoPlayer;
    [SerializeField] string fileName;
    [SerializeField] GameObject blackScreen;

    void Start()
    {
        PlayFromStreamingAssets();
    }

    void PlayFromStreamingAssets()
    {
        if (videoPlayer == null)
        {
            Debug.LogError("Video player is null");
            return;
        }
        videoPlayer.prepareCompleted += PlayOnPrepared;

        StartCoroutine(NextCutscene());

#if UNITY_WEBGL
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        videoPlayer.url = path;
        videoPlayer.Prepare();

#else
        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        videoPlayer.url = "file://" + path;
        videoPlayer.Prepare();
#endif
    }

    void OnDestroy()
    {
        videoPlayer.prepareCompleted -= PlayOnPrepared;
    }

    void PlayOnPrepared(VideoPlayer source)
    {
        blackScreen.SetActive(false);
        videoPlayer.Play();
    }

    IEnumerator NextCutscene()
    {
        yield return new WaitForSeconds(2f);

        while (videoPlayer.isPlaying)
        {
            yield return null;
        }
        GameSceneManager.Instance.LoadSceneAsync("Typing");
    }

}
