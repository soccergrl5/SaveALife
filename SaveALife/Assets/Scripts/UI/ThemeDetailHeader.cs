using TMPro;
using UnityEngine;

namespace SafeALife.UI
{
    public class ThemeDetailHeader : MonoBehaviour
    {
        private void Start()
        {
            GetComponentInChildren<TMP_Text>().text = PlayerPrefs.GetString("CurTheme").Replace('_', ' ');
        }
    }
}