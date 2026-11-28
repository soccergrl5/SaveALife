using System;
using System.IO;
using SafeALife.Questions;
using SafeALife.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SafeALife.ThemeDetail
{
    public class LoadProgress : MonoBehaviour
    {
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private TMP_Text answersText;

        private void Start()
        {
            TextAsset questions = Resources.Load<TextAsset>(PlayerPrefs.GetString("CurTheme"));
            QuestionFormat questionObject = JsonUtility.FromJson<QuestionFormat>(questions.text);

            if (!questionObject.HasVideo)
            {
                ThemeDetailVideoButton.Instance.ChangeToInfoGraphic();
            }
            
            string path = Application.persistentDataPath + "/" + PlayerPrefs.GetString("CurTheme") + ".json";
            
            if (!File.Exists(path))
            {
                progressText.text = "Never done before!";
                GetComponent<Image>().color = new Color(0.8078431f, 0.345098f, 0.345098f);

                answersText.text = "0 / " + questionObject.Questions.Length;
                
                return;
            }
            
            string savedJson        = File.ReadAllText(path);
            ProgressFormat progress = JsonUtility.FromJson<ProgressFormat>(savedJson);

            progressText.text = "Last Done: " + progress.Day + "." + progress.Month + "." + progress.Year;
            GetComponent<Image>().color = new Color(0.3882353f, 0.6666667f, 0.5019608f);
            
            answersText.text = progress.CorrectAnswers + " / " + questionObject.Questions.Length;
            
            if (progress.CorrectAnswers < questionObject.Questions.Length ||
                CurrentDateOverAMonth(progress.Year, progress.Month, progress.Day))
                GetComponent<Image>().color = new Color(0.8627451f, 0.7137255f, 0.3294118f);
            
            if (progress.CorrectAnswers == 0 || CurrentDateOverAYear(progress.Year, progress.Month, progress.Day))
                GetComponent<Image>().color = new Color(0.8078431f, 0.345098f, 0.345098f);
        }

        private bool CurrentDateOverAMonth(int doneYear, int doneMonth, int doneDay)
        {
            DateTime curDate = DateTime.Now;

            if (doneYear < curDate.Year - 1)
                return true;

            if (doneYear == curDate.Year - 1)
            {
                if (doneMonth != 12)
                    return true;

                if (curDate.Month != 1)
                    return true;

                if (doneDay < curDate.Day)
                    return true;

                return false;
            }

            if (doneMonth < curDate.Month - 1)
                return true;

            if (doneMonth == curDate.Month - 1)
            {
                if (doneDay < curDate.Day)
                    return true;
            }
            
            return false;
        }

        private bool CurrentDateOverAYear(int doneYear, int doneMonth, int doneDay)
        {
            DateTime curDate = DateTime.Now;

            if (doneYear < curDate.Year - 1)
                return true;

            if (doneYear == curDate.Year - 1)
            {
                if (doneMonth < curDate.Month)
                    return true;

                if (doneMonth == curDate.Month)
                {
                    if (doneDay < curDate.Day)
                        return true;
                }
            }

            return false;
        }
    }
}