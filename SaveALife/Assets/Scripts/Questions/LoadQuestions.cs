using UnityEngine;

namespace SafeALife.Questions
{
    public class LoadQuestions : MonoBehaviour
    {
        public static LoadQuestions Instance { get; private set; }
        
        [SerializeField] private GameObject questionPrefab;
        [SerializeField] private GameObject questionsBody;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            string theme = PlayerPrefs.GetString("CurTheme");
            
            TextAsset savedJson = Resources.Load<TextAsset>(theme);
            QuestionFormat questions = JsonUtility.FromJson<QuestionFormat>(savedJson.text);

            for (int i = 0; i < questions.Questions.Length; i++)
            {
                questionsBody.GetComponent<RectTransform>().sizeDelta += new Vector2(0, 540);
                
                GameObject questionObject = Instantiate(questionPrefab, questionsBody.transform);
                questionObject.GetComponent<QuestionDisplay>().EnterInformation(questions.Questions[i], questions.FirstAnswers[i], questions.SecondAnswers[i], questions.ThirdAnswers[i], questions.CorrectAnswers[i], questions.Explanations[i]);
                
                QuestionManager.Instance.AddQuestion(questionObject.GetComponent<QuestionDisplay>());
            }

            ResetBodyPosition();
        }

        public void ResetBodyPosition()
        {
            questionsBody.GetComponent<RectTransform>().position = new Vector3(questionsBody.GetComponent<RectTransform>().position.x, -questionsBody.GetComponent<RectTransform>().sizeDelta.y / 2, 0);
        }
    }
}