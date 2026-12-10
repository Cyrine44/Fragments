using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Video;

// Fades the screen to white, runs an event while it's fully white (swap night for day there),
// then fades back out. Starts by itself when the video ends, or call StartFade() from an event.
public class FadeToWhite : MonoBehaviour
{
    public Image whiteImage;                  // full-screen white Image on top of everything
    public VideoPlayer video;                 // optional: starts the fade when this video ends

    [Header("Timing (seconds)")]
    public float fadeInDuration = 2f;         // to white
    public float holdWhite = 0.5f;            // stay fully white
    public float fadeOutDuration = 2f;        // back to the scene

    [Header("Events")]
    public UnityEvent onFullWhite;            // hide the dark canvas, show the day scene here
    public UnityEvent onFinished;

    void Start()
    {
        SetAlpha(0f);
        if (video != null) video.loopPointReached += OnVideoEnd;
    }

    void OnDestroy()
    {
        if (video != null) video.loopPointReached -= OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        StartFade();
    }

    public void StartFade()
    {
        StopAllCoroutines();
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        yield return Fade(0f, 1f, fadeInDuration);
        onFullWhite.Invoke();
        yield return new WaitForSeconds(holdWhite);
        yield return Fade(1f, 0f, fadeOutDuration);
        onFinished.Invoke();
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            SetAlpha(Mathf.Lerp(from, to, t / duration));
            yield return null;
        }
        SetAlpha(to);
    }

    void SetAlpha(float a)
    {
        Color c = whiteImage.color;
        c.a = a;
        whiteImage.color = c;
    }
}
