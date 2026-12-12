using UnityEngine;
using UnityEngine.Video;

public class IntroMovie : MonoBehaviour
{
	private int mStaggeredOperationsPerUpdates;

	public VideoPlayer videoPlayer;

    public AudioSource audioSource;

    public VideoClip Glu_logo_1024x768;

    public VideoClip Glu_logo_960x640;

	public VideoClip Glu_logo_480x320;


    bool isPlaying;

    // Kalau video gagal diputar di suatu HP, game tetap lanjut (tidak diam di layar hitam).
    private const float kStartTimeout = 8f;
    private float mStartTime;
    private bool mLeaving;

	private void Start()
	{
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer.SetTargetAudioSource(0, audioSource);

        mStartTime = Time.realtimeSinceStartup;
        videoPlayer.errorReceived += OnVideoError;
    }

    private void OnDestroy()
    {
        if (videoPlayer != null) videoPlayer.errorReceived -= OnVideoError;
    }

    private void OnVideoError(VideoPlayer source, string message)
    {
        UnityEngine.Debug.LogWarning("IntroMovie: video gagal diputar: " + message);
        GoNext();
    }

    private void GoNext()
    {
        if (mLeaving) return;
        mLeaving = true;
        UnityEngine.SceneManagement.SceneManager.LoadScene("StoryMoviePre");
    }

	private void Update()
	{
		mStaggeredOperationsPerUpdates++;
		switch (mStaggeredOperationsPerUpdates)
		{
		case 4:
			NUF.AllowPortrait(false);
			break;
		case 8:
			StartMovie();
			break;
		case 15:
			NUF.AllowPortrait(true);
			break;
		case 21:
			Debug.Log("IntroMovie: main menu load");
			//Application.LoadLevel("StoryMoviePre");
			break;
		}

        if (!isPlaying)
        {
            if (videoPlayer.isPlaying) isPlaying = true;
            else if (Time.realtimeSinceStartup - mStartTime > kStartTimeout) GoNext();
            return;
        }
        if (!videoPlayer.isPlaying || Input.GetMouseButton(0) || Input.GetKeyDown(KeyCode.Space))
		{
            GoNext();
        }
    }

	private void StartMovie()
	{
        if (Screen.width >= 1024)
        {
            videoPlayer.clip = Glu_logo_1024x768;
            videoPlayer.Play();
        }
        else if (Screen.width >= 960 && Screen.width < 1024)
		{
			videoPlayer.clip = Glu_logo_960x640;
			videoPlayer.Play();
        }
        else if (Screen.width >= 0 && Screen.width < 960)
        {
            videoPlayer.clip = Glu_logo_480x320;
            videoPlayer.Play();
        }
    }

#if UNITY_EDITOR
    void OnApplicationQuit()
    {
        videoPlayer.targetTexture.Release();
    }
#endif
}
