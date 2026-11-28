using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SafeALife.Questions
{
    public class ExplainPopUp : MonoBehaviour
    {
        public static ExplainPopUp Instance { get; private set; }
        
        [SerializeField] private TMP_Text explainText;
        [SerializeField] private Button closeButton;

        private void Awake()
        {
            Instance = this;
            
            closeButton.onClick.AddListener(Hide);
        }

        private void Start()
        {
            Hide();
        }

        private void Hide() => gameObject.SetActive(false);

        public void Show(string text)
        {
            explainText.text = text;
            gameObject.SetActive(true);
        }
    }
}