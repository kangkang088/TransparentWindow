using Nexweron.Core.MSK;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class Toggle : MonoBehaviour
{
    private string video_idle = Application.streamingAssetsPath + "/Idle.mp4";
    private string video_a = Application.streamingAssetsPath + "/1.mp4";
    private string video_b = Application.streamingAssetsPath + "/2.mp4";
    private string video_c = Application.streamingAssetsPath + "/BeforeIdle.mp4";

    private VideoPlayer videoPlayer;

    private ChromaKey_Alpha_General chromaKeyAlphaGeneral;

    public Image idleImage;

    private void Start()
    {
        chromaKeyAlphaGeneral = GetComponentInChildren<ChromaKey_Alpha_General>();
        chromaKeyAlphaGeneral.keyColor = new Color(82f / 255f, 249f / 255f, 0f / 255f, 1f);
        videoPlayer = GetComponent<VideoPlayer>();
        videoPlayer.url = video_idle;
        videoPlayer.isLooping = true;

        videoPlayer.loopPointReached += (VideoPlayer vp) =>
        {
            if (videoPlayer.url == video_a || videoPlayer.url == video_b || videoPlayer.url == video_c)
            {

                videoPlayer.url = video_idle;
                videoPlayer.isLooping = true;
                videoPlayer.Play();
                chromaKeyAlphaGeneral.keyColor = new Color(82f / 255f, 249f / 255f, 0f / 255f, 1f);
            }
        };
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            idleImage.color = new Color(1f, 1f, 1f, 0f);

            // videoPlayer.url = video_a;
            // videoPlayer.isLooping = false;
            // videoPlayer.Play();
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            videoPlayer.url = video_c;
            videoPlayer.isLooping = false;
            videoPlayer.Play();
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            videoPlayer.url = video_a;
            videoPlayer.isLooping = false;
            videoPlayer.Play();
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            videoPlayer.url = video_b;
            videoPlayer.isLooping = false;
            videoPlayer.Play();
        }
    }
}
