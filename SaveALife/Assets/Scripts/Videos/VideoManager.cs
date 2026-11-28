using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace SafeALife.Videos
{
    public class VideoManager : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button exitButton;

        [SerializeField] private Button backgroundButton;

        [SerializeField] private Sprite[] playButtonSprites;

        private bool _onPlay = false;
        
        private void Awake()
        {
            playButton.onClick.AddListener(() =>
            {
                _onPlay = !_onPlay;
                
                if (_onPlay)
                {
                    GetComponent<VideoPlayer>().Play();
                    Invoke(nameof(HideUI), 3f);

                    playButton.GetComponent<Image>().sprite = playButtonSprites[1];
                }
                else
                {
                    GetComponent<VideoPlayer>().Pause();
                    CancelInvoke();

                    playButton.GetComponent<Image>().sprite = playButtonSprites[0];
                }
            });

            backgroundButton.onClick.AddListener(() =>
            {
                CancelInvoke();
                ShowUI();

                if (_onPlay && !playButton.gameObject.activeSelf)
                {
                    GetComponent<VideoPlayer>().Pause();
                    _onPlay = false;

                    playButton.GetComponent<Image>().sprite = playButtonSprites[0];
                }
                else
                    Invoke(nameof(HideUI), 3f);
            });

            GetComponent<VideoPlayer>().loopPointReached += HandleVideoEnd;
        }

        private void OnDestroy()
        {
            GetComponent<VideoPlayer>().loopPointReached -= HandleVideoEnd;
        }

        private void ShowUI()
        {
            playButton.gameObject.SetActive(true);
            exitButton.gameObject.SetActive(true);
        }

        private void HideUI()
        {
            playButton.gameObject.SetActive(false);
            exitButton.gameObject.SetActive(false);
        }

        private void HandleVideoEnd(VideoPlayer player)
        {
            CancelInvoke();
            ShowUI();

            playButton.GetComponent<Image>().sprite = playButtonSprites[0];
        }
    }
}