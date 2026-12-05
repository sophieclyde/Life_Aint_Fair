using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class PlayExternalVideo : MonoBehaviour
{
    [SerializeField]
    string filename;

    [SerializeField]
    VideoPlayer videoPlayer;
    public VideoPlayer VideoPlayer { get { return videoPlayer; } }
    public VideoPlayer CurrentVideoPlayer { get { return currentVideoPlayer; } set { currentVideoPlayer = value; } }
    CanvasGroup canvasGroup;

    VideoPlayer currentVideoPlayer;
    CanvasGroup currentCanvasGroup;
    VideoPlayer alternateVideoPlayer;
    CanvasGroup alternateCanvasGroup;

    public CanvasGroup CurrentCanvasGroup { set { currentCanvasGroup = value; } }
    public VideoPlayer AlternateVideoPlayer { set { alternateVideoPlayer = value; } }
    public CanvasGroup AlternateCanvasGroup { set { alternateCanvasGroup = value; } }

    bool isVideoLoaded = false;
    public bool IsVideoLoaded {  get { return isVideoLoaded; } }

    [SerializeField]
    PlayExternalVideo otherVideoPlayer;
    CanvasGroup otherCanvasGroup;

    [SerializeField]
    float fadeTime = 1f;

    [SerializeField]
    bool reloadOriginalWhenStopped = false;

    // Start is called before the first frame update
    void Start()
    {
        currentVideoPlayer = videoPlayer;

        if (otherVideoPlayer != null)
        {
            currentVideoPlayer = videoPlayer;
            alternateVideoPlayer = otherVideoPlayer.VideoPlayer;
            canvasGroup = currentVideoPlayer.GetComponent<CanvasGroup>();
            currentCanvasGroup = canvasGroup;
            currentCanvasGroup.alpha = 1;
            otherCanvasGroup = otherVideoPlayer.VideoPlayer.GetComponent<CanvasGroup>();
            alternateCanvasGroup = otherCanvasGroup;
            alternateCanvasGroup.alpha = 0;
        }

        currentVideoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, filename);
        currentVideoPlayer.Prepare();
        StartCoroutine(WaitForInitialVideoLoad());
    }

    IEnumerator WaitForInitialVideoLoad()
    {
        bool done = false;
        while (!done)
        {
            yield return new WaitForEndOfFrame();

            if (currentVideoPlayer.isPrepared)
            {
                isVideoLoaded = true;
                currentVideoPlayer.Play();
                //StartCoroutine(UpdateCrossFade());
                done = true;
            }
        }

    }

    IEnumerator WaitForVideoLoad()
    {
        bool done = false;
        while ( !done)
        {
            yield return new WaitForEndOfFrame();

            if (alternateVideoPlayer.isPrepared)
            {
                isVideoLoaded = true;
                alternateVideoPlayer.Play();
                StartCoroutine(UpdateCrossFade());
                done = true;
            }
        }

    }

    IEnumerator UpdateCrossFade()
    {
        yield return new WaitForSeconds(0.1f);  // don't start cross fading immediately to avoid seeing video loading

        //Debug.Log("POST current canvasGroup:" + currentCanvasGroup.name + " has alpha="+ currentCanvasGroup.alpha);
        //Debug.Log("POST alternate canvasGroup:" + alternateCanvasGroup.name + " has alpha=" + alternateCanvasGroup.alpha);
        var crossFadeTimestamp = Time.time;
        bool done = false;
        while (!done)
        {
            yield return new WaitForEndOfFrame();

            float alpha = Mathf.Clamp((Time.time - crossFadeTimestamp) / fadeTime, 0f, 1f);
            float oneMinusAlpha = 1f - alpha;
            currentCanvasGroup.alpha = oneMinusAlpha;
            currentVideoPlayer.SetDirectAudioVolume(0, oneMinusAlpha);
            currentVideoPlayer.SetDirectAudioVolume(1, oneMinusAlpha);
            currentVideoPlayer.SetDirectAudioVolume(2, oneMinusAlpha);
            alternateCanvasGroup.alpha = alpha;
            alternateVideoPlayer.SetDirectAudioVolume(0, alpha);
            alternateVideoPlayer.SetDirectAudioVolume(1, alpha);
            alternateVideoPlayer.SetDirectAudioVolume(2, alpha);

            if ( alpha == 1f )
            {
                //Debug.Log("MORE current canvasGroup:" + currentCanvasGroup.name + " has alpha=" + currentCanvasGroup.alpha);
                //Debug.Log("MORE alternate canvasGroup:" + alternateCanvasGroup.name + " has alpha=" + alternateCanvasGroup.alpha);

                currentVideoPlayer.Stop();

                // swap current and alternate
                var temp = alternateVideoPlayer;
                alternateVideoPlayer = currentVideoPlayer;
                currentVideoPlayer = temp;
                var temp2 = alternateCanvasGroup;
                alternateCanvasGroup = currentCanvasGroup;
                currentCanvasGroup = temp2;

                otherVideoPlayer.AlternateVideoPlayer = alternateVideoPlayer;
                otherVideoPlayer.CurrentVideoPlayer = currentVideoPlayer;
                otherVideoPlayer.AlternateCanvasGroup = alternateCanvasGroup;
                otherVideoPlayer.CurrentCanvasGroup = currentCanvasGroup;

                //Debug.Log("FIN  current canvasGroup:" + currentCanvasGroup.name + " has alpha=" + currentCanvasGroup.alpha);
                //Debug.Log("FIN  alternate canvasGroup:" + alternateCanvasGroup.name + " has alpha=" + alternateCanvasGroup.alpha);

                done = true;
            }
        }
    }

    public void Play(string filename)
    {
        Debug.Log("PLAY: "+filename+ "   ...alternateVideoPlayer=" + alternateVideoPlayer);
        if (otherVideoPlayer != null)
        {
            //Debug.Log(alternateVideoPlayer.name + "@PlayExternalVideo.Play(" + filename + ")");
            //Debug.Log("PRE  current canvasGroup:" + currentCanvasGroup.name + " has alpha=" + currentCanvasGroup.alpha);
            //Debug.Log("PRE  alternate canvasGroup:" + alternateCanvasGroup.name + " has alpha=" + alternateCanvasGroup.alpha);
            alternateVideoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, filename);
            alternateVideoPlayer.Prepare();
            StartCoroutine(WaitForVideoLoad());
        }
        else
        {
            //Debug.Log(alternateVideoPlayer.name + "@PlayExternalVideo.PLAYYYY(" + filename + ")");
            currentVideoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, filename);
            currentVideoPlayer.Prepare();
            StartCoroutine(WaitForInitialVideoLoad());
        }
    }

    public void Stop()
    {
        if (reloadOriginalWhenStopped && otherVideoPlayer != null )
        {
            alternateVideoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, filename);
            alternateVideoPlayer.Prepare();
            StartCoroutine(WaitForVideoLoad());
        }
        else
        {
            currentVideoPlayer.Stop();
        }
    }
}
