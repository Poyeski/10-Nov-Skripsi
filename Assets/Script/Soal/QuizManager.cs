using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    [Header("Daftar Soal (drag & drop di Inspector)")]
    public QuizQuestionSO[] questions;

    private int currentQuestionIndex = 0;
    private int score = 0;

    [Header("UI References")]
    public TMP_Text questionText;
    public Image questionImage;
    public Button[] answerButtons; // drag 4 button
    public TMP_Text[] answerTexts; // drag 4 text (untuk label a,b,c,d)
    public Button nextButton;

    private int selectedAnswerIndex = -1;

    void Start()
    {
        nextButton.interactable = false;
        ShowQuestion();
    }

    void ShowQuestion()
    {
        if (currentQuestionIndex >= questions.Length)
        {
            EndQuiz();
            return;
        }

        QuizQuestionSO q = questions[currentQuestionIndex];
        questionText.text = q.questionText;

        if (q.questionImage != null)
        {
            questionImage.gameObject.SetActive(true);
            questionImage.sprite = q.questionImage;
        }
        else
        {
            questionImage.gameObject.SetActive(false);
        }

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerTexts[i].text = q.answers[i];
            int index = i; // penting supaya delegate benar
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => SelectAnswer(index));
        }

        selectedAnswerIndex = -1;
        nextButton.interactable = false;
    }

    void SelectAnswer(int index)
    {
        selectedAnswerIndex = index;
        nextButton.interactable = true;
    }

    public void OnNextQuestion()
    {
        if (selectedAnswerIndex == questions[currentQuestionIndex].correctAnswerIndex)
        {
            score++;
        }

        currentQuestionIndex++;
        ShowQuestion();
    }

    void EndQuiz()
    {
        // Simpan nilai untuk scene berikutnya
        PlayerPrefs.SetInt("QuizScore", score);
        PlayerPrefs.SetInt("QuizTotal", questions.Length);

        // 🔹 Hitung nilai angka (0–100)
        int numericScore = Mathf.RoundToInt(((float)score / questions.Length) * 100f);
        PlayerPrefs.SetInt("QuizNumericScore", numericScore); // simpan juga nilai angka

        PlayerPrefs.Save();

        SceneManager.LoadScene("F_Result"); // bikin scene hasil
    }

}
