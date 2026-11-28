using SafeALife.UI;
using TMPro;
using UnityEngine;

namespace SafeALife.ThemeOverview
{
    public class LoadThemes : MonoBehaviour
    {
        [SerializeField] private GameObject themeButtonPrefab;
        
        private void Start()
        {
            TextAsset savedJson = Resources.Load<TextAsset>("Themes");
            ThemesFormat themes = JsonUtility.FromJson<ThemesFormat>(savedJson.text);

            foreach (string theme in themes.Themes)
            {
                GetComponent<RectTransform>().sizeDelta += new Vector2(0, 240);
                
                GameObject themeButton = Instantiate(themeButtonPrefab, transform);
                themeButton.GetComponentInChildren<TMP_Text>().text = theme.Replace('_', ' ');
                themeButton.GetComponent<ThemeOverviewButton>().SetTheme(theme);
            }
            
            GetComponent<RectTransform>().position = new Vector3(GetComponent<RectTransform>().position.x, -GetComponent<RectTransform>().sizeDelta.y / 2, 0);
        }
    }
}