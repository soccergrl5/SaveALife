using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SafeALife.UI
{
    public class ThemeDetailVideoButton : MonoBehaviour
    {
        public static ThemeDetailVideoButton Instance { get; private set; }

        [SerializeField] private Sprite imageIcon;

        private bool _hasVideo = true;

        private void Awake()
        {
            Instance = this;

            GetComponent<Button>().onClick.AddListener(() =>
            {
                SceneManager.LoadScene(_hasVideo ? "Video" : "InfoGraphic");
            });
        }

        public void ChangeToInfoGraphic()
        {
            GetComponentInChildren<TMP_Text>().text    = "Info-Graphic";
            GetComponentsInChildren<Image>()[1].sprite = imageIcon;

            _hasVideo = false;
        }
    }
}