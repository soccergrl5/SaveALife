using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SafeALife.UI
{
    public class ThemeDetailVideoButton : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                SceneManager.LoadScene("Video");
            });
        }
    }
}