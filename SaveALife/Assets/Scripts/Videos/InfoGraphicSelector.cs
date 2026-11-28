using UnityEngine;
using UnityEngine.UI;

namespace SafeALife.Videos
{
    public class InfoGraphicSelector : MonoBehaviour
    {
        private void Start()
        {
            Sprite graphic = Resources.Load<Sprite>(PlayerPrefs.GetString("CurTheme"));

            GetComponent<Image>().sprite = graphic;
        }
    }
}