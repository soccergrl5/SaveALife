using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SafeALife.UI
{
    public class ThemeOverviewButton : MonoBehaviour
    {
        private string theme;
    
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                PlayerPrefs.SetString("CurTheme", theme);
                SceneManager.LoadScene("ThemeDetail");
            });
        }

        public void SetTheme(string newTheme) => theme = newTheme;
    }
}
