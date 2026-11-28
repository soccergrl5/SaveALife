using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SafeALife.Videos
{
    public class ExitVideoButton : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                SceneManager.LoadScene("ThemeDetail");
            });
        }
    }
}