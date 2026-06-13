using UnityEngine;
using UnityEngine.Video;

public class VideoPingPong : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    private bool playingForward = true;

    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        videoPlayer.isLooping = false; 
        
        // Мы просто проверяем, поддерживает ли формат видео реверс
        if (!videoPlayer.canSetPlaybackSpeed)
        {
            Debug.LogWarning("Это видео не поддерживает смену скорости или реверс!");
        }
    }

    void Update()
    {
        // Если видео еще не готово или возникла ошибка, ничего не делаем
        if (!videoPlayer.isPrepared) return;

        if (playingForward)
        {
            // Если дошли до конца
            if (videoPlayer.time >= videoPlayer.length - 0.1f)
            {
                playingForward = false;
                videoPlayer.playbackSpeed = -1f; // Реверс
            }
        }
        else
        {
            // Если вернулись в начало
            if (videoPlayer.time <= 0.1f)
            {
                playingForward = true;
                videoPlayer.playbackSpeed = 1f; // Обычный ход
            }
        }
    }
}