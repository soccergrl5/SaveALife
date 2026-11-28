using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SafeALife.Questions
{
    public class QuestionDisplay : MonoBehaviour
    {
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private TMP_Text answer1Text;
        [SerializeField] private TMP_Text answer2Text;
        [SerializeField] private TMP_Text answer3Text;

        [SerializeField] private Toggle answer1Toggle;
        [SerializeField] private Toggle answer2Toggle;
        [SerializeField] private Toggle answer3Toggle;

        [SerializeField] private Image answer1Background;
        [SerializeField] private Image answer2Background;
        [SerializeField] private Image answer3Background;

        [SerializeField] private Image background;

        [SerializeField] private Button explainButton;

        private int _correctAnswer = -1;
        private int _currentAnswer = 0;

        private string _explanation;

        private Color _greenHighlight = new Color(0.3882353f, 0.6666667f, 0.5019608f);
        private Color _redHighlight = new Color(0.8078431f, 0.345098f, 0.345098f);
        
        private void Awake()
        {
            answer1Toggle.onValueChanged.AddListener(activated =>
            {
                if (!activated)
                {
                    if (_currentAnswer == 1)
                        _currentAnswer = 0;
                    return;
                }

                _currentAnswer = 1;
                
                answer2Toggle.isOn = false;
                answer3Toggle.isOn = false;
            });
            
            answer2Toggle.onValueChanged.AddListener(activated =>
            {
                if (!activated)
                {
                    if (_currentAnswer == 2)
                        _currentAnswer = 0;
                    return;
                }

                _currentAnswer = 2;

                answer1Toggle.isOn = false;
                answer3Toggle.isOn = false;
            });
            
            answer3Toggle.onValueChanged.AddListener(activated =>
            {
                if (!activated)
                {
                    if (_currentAnswer == 3)
                        _currentAnswer = 0;
                    return;
                }

                _currentAnswer = 3;
                
                answer1Toggle.isOn = false;
                answer2Toggle.isOn = false;
            });

            explainButton.onClick.AddListener(() =>
            {
                ExplainPopUp.Instance.Show(_explanation);
            });
        }

        private void Start()
        {
            explainButton.gameObject.SetActive(false);
        }

        public void EnterInformation(string question, string answer1, string answer2, string answer3, int correctAnswer, string explanation)
        {
            questionText.text = question;
            answer1Text.text  = answer1;
            answer2Text.text  = answer2;
            answer3Text.text  = answer3;

            _correctAnswer = correctAnswer;
            _explanation   = explanation;
        }
        
        public bool IsCorrect() => _currentAnswer == _correctAnswer;

        public void ChangeBackground()
        {
            bool correct = IsCorrect();
            
            answer1Toggle.interactable = false;
            answer2Toggle.interactable = false;
            answer3Toggle.interactable = false;
            
            explainButton.gameObject.SetActive(true);

            switch (_currentAnswer)
            {
                case 1:
                    answer1Background.enabled = true;
                    answer1Background.color   = correct ? _greenHighlight : _redHighlight;

                    answer1Text.color = Color.white;
                    break;

                case 2:
                    answer2Background.enabled = true;
                    answer2Background.color   = correct ? _greenHighlight : _redHighlight;
                    
                    answer2Text.color = Color.white;
                    break;

                case 3:
                    answer3Background.enabled = true;
                    answer3Background.color   = correct ? _greenHighlight : _redHighlight;
                    
                    answer3Text.color = Color.white;
                    break;
            }
            
            if (correct) return;
            
            switch (_correctAnswer)
            {
                case 1:
                    answer1Background.enabled = true;
                    answer1Background.color   = _greenHighlight;
                    
                    answer1Text.color = Color.white;
                    break;

                case 2:
                    answer2Background.enabled = true;
                    answer2Background.color   = _greenHighlight;
                    
                    answer2Text.color = Color.white;
                    break;

                case 3:
                    answer3Background.enabled = true;
                    answer3Background.color   = _greenHighlight;
                    
                    answer3Text.color = Color.white;
                    break;
            }
        }
    }
}