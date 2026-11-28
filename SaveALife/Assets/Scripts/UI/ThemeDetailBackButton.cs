using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SafeALife.UI
{
    public class ThemeDetailBackButton : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                SceneManager.LoadScene("ThemeOverview");
            });
        }
    }
}