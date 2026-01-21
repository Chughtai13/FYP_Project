using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.IO;

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        public string questionText;
        public string[] options; // 4 options
        public int correctAnswerIndex;
    }

    [System.Serializable]
    public class QuizData
    {
        public Question[] questions;
    }

    public Text questionText;
    public Button[] optionButtons;
    public Text feedbackText;

    private QuizData quizData;
    private int currentQuestionIndex = 0;
    private int score = 0;

    // Array of labels for options
    private string[] optionLabels = { "A", "B", "C", "D" };

    void OnEnable()
    {
        LoadQuizFromJSON();
        DisplayQuestion();
    }

    void LoadQuizFromJSON()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("Quiz/questions");
        if (jsonFile != null)
        {
            quizData = JsonUtility.FromJson<QuizData>(jsonFile.text);
        }
        else
        {
            Debug.LogError("Quiz JSON file not found in Resources/Quiz!");
        }
    }

    void DisplayQuestion()
    {
        var q = quizData.questions[currentQuestionIndex];
        //questionText.text = $"Q{currentQuestionIndex + 1}: {q.questionText}";
        questionText.text = q.questionText;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            var optionText = optionButtons[i].GetComponentInChildren<Text>();
            optionText.text = $"{optionLabels[i]}. {q.options[i]}"; // Add A, B, C, D labels

            int index = i;
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => OnOptionSelected(index));
        }

        feedbackText.text = "";
    }

    void OnOptionSelected(int selectedIndex)
    {
        if (selectedIndex == quizData.questions[currentQuestionIndex].correctAnswerIndex)
        {
            feedbackText.text = "Correct! 🎉";
            score++;
        }
        else
        {
            feedbackText.text = "Wrong ❌";
        }

        currentQuestionIndex++;

        if (currentQuestionIndex < quizData.questions.Length)
        {
            Invoke(nameof(DisplayQuestion), 1.5f);
        }
        else
        {
            EndQuiz();
        }
    }

    void EndQuiz()
    {
        questionText.text = "🎉 Quiz Completed!";
        feedbackText.text = $"Your Score: {score}/{quizData.questions.Length}";
        foreach (Button btn in optionButtons)
            btn.gameObject.SetActive(false);
    }
}
