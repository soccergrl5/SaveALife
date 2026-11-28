using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SafeALife.Questions
{
    public class QuestionManager : MonoBehaviour
    {
        public static QuestionManager Instance { get; private set; }

        [SerializeField] private Button checkButton;
        [SerializeField] private Button leaveButton;

        private readonly List<QuestionDisplay> _questions = new List<QuestionDisplay>();
        
        private void Awake()
        {
            Instance = this;

            checkButton.onClick.AddListener(CheckAnswers);

            leaveButton.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("ThemeDetail");
            });

            leaveButton.gameObject.SetActive(false);
        }
        
        public void AddQuestion(QuestionDisplay question) => _questions.Add(question);

        private void CheckAnswers()
        {
            checkButton.gameObject.SetActive(false);
            leaveButton.gameObject.SetActive(true);

            int correctAmount = 0;
            
            foreach (QuestionDisplay question in _questions)
            {
                if (question.IsCorrect())
                    correctAmount++;
                
                question.ChangeBackground();
            }
            
            LoadQuestions.Instance.ResetBodyPosition();
            
            DateTime curDate = DateTime.Now;
            ProgressFormat progress = new ProgressFormat
            {
                CorrectAnswers = correctAmount,
                Year           = curDate.Year,
                Month          = curDate.Month,
                Day            = curDate.Day
            };

            string progressJson = JsonUtility.ToJson(progress);
            string path = Application.persistentDataPath + "/" + PlayerPrefs.GetString("CurTheme") + ".json";
            File.WriteAllText(path, progressJson);
        }
    }
}