using UnityEngine;
using UnityEngine.Video;

namespace SafeALife.Videos
{
    public class VideoSelector : MonoBehaviour
    {
        private void Start()
        {
            VideoClip clip = Resources.Load<VideoClip>(PlayerPrefs.GetString("CurTheme"));

            GetComponent<VideoPlayer>().clip = clip;
        }
    }
}