using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using DG.Tweening;

public class CourseVideoPlayer : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public Image FaderImage;
    public string[] videoPaths = {
        "course1.mp4",
        "course2.mp4",
        "course3.mp4",
        "course4.mp4",
        "course5.mp4"
    };

    private int currentVideoIndex = 0;

    void Start()
    {
        videoPlayer.loopPointReached += OnVideoFinished; // Listen for end event
        //PlayVideo(currentVideoIndex);

        //videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        //    videoPlayer.EnableAudioTrack(0, true);
        //    videoPlayer.SetTargetAudioSource(0, GetComponent<AudioSource>());


    }

    public void PlayVideo(int index)
    {
        currentVideoIndex = index;
        videoPlayer.gameObject.SetActive(true);
        FaderImage.gameObject.SetActive(true );
        FaderImage.DOFade(0f, 3f).OnComplete(() =>
        {
            FaderImage.gameObject.SetActive(false);
            Color color = FaderImage.color;
            color.a = 1f;
            FaderImage.color= color;
        });
            videoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, videoPaths[index]);
            videoPlayer.Play();
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        videoPlayer.gameObject.SetActive(false); // Disable when done
        Debug.Log("Video finished");
    }

    public void PlayNext()
    {
        if (currentVideoIndex < videoPaths.Length - 1)
        {
            PlayVideo(++currentVideoIndex);
        }
    }

    public void closeVideo_btnPressed()
    {
        videoPlayer.gameObject.SetActive(false); // Disable when done
    }
}
