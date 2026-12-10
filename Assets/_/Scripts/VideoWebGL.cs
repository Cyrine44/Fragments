using UnityEngine;
using UnityEngine.Video;

// Plays a video from the StreamingAssets folder. Needed for WebGL builds,
// which cannot play a VideoClip dropped directly into the Video Player.
[RequireComponent(typeof(VideoPlayer))]
public class VideoWebGL : MonoBehaviour
{
    public string fileName = "fin.mp4";   // exact name of the file inside Assets/StreamingAssets

    void Start()
    {
        VideoPlayer vp = GetComponent<VideoPlayer>();
        vp.source = VideoSource.Url;
        vp.url = Application.streamingAssetsPath + "/" + fileName;
        vp.Play();
    }
}
