using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines.Interpolators;
using UnityEngine.UI;
using UnityEngine.Video;

public class Cutscene : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public VideoClip opening;
    public VideoClip ending;
    public RawImage videoScreen;
    public float fadeDurtation;
    public bool test;

    public static bool gameComeplete = false;

    void Start()
    {
        if (!gameComeplete)
        {
            videoPlayer.clip = opening;
        }
        else
        {
            videoPlayer.clip = ending;
        }

        StartCoroutine(PlayCutscene());
    }

    private void Update()
    {
        if(videoScreen.color.a > 0f)
        {
            bool clicked = (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

            test = clicked;

            if (clicked)
            {
                StopCoroutine(PlayCutscene());
                videoPlayer.Stop();
                StartCoroutine(OnCutsceneEnd());
            }
        }
        else
        {

        }
       
    }

    public IEnumerator PlayCutscene()
    {
        Color currentColor = videoScreen.color;
        currentColor.a = 1f;

        videoPlayer.Prepare();
        while (!videoPlayer.isPrepared)
        {
            Debug.Log("Preparing Video");
            yield return null;
        }

        videoScreen.color = currentColor;

        videoPlayer.Play();

        while (!videoPlayer.isPlaying)
        {
            Debug.Log("Waiting for Video to start playing");
            yield return null;
        }

        while (videoPlayer.isPlaying)
        {
            Debug.Log("Video is playing");
            yield return null;
        }

        StartCoroutine(OnCutsceneEnd());
    }

    public IEnumerator OnCutsceneEnd()
    {
       Debug.Log("Cutscene has ended");
        StartCoroutine(LerpImageAlpha(0f, fadeDurtation));
       yield return null;
    }

    public IEnumerator LerpImageAlpha(float targetAlpha, float duration)
    {
        Color currentColor = videoScreen.color;
        float startAlpha = currentColor.a;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);

            currentColor.a = Mathf.Lerp(startAlpha, targetAlpha, t);
            videoScreen.color = currentColor;

            yield return null;
        }

        yield return null;
    }
}
