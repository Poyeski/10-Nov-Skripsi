using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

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
    private bool isFeedbackActive = false; // ⬅️ supaya gak bisa spam klik saat feedback
    private Coroutine feedbackCoroutine;

    [Header("Waktu Delay Otomatis (detik)")]
    public float autoNextDelay = 3f; // bisa diatur di inspector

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

        //if (q.questionImage != null)
        //{
        //    questionImage.gameObject.SetActive(true);
        //    questionImage.sprite = q.questionImage;
        //}
        //else
        //{
        //    questionImage.gameObject.SetActive(false);
        //}

        //for (int i = 0; i < answerButtons.Length; i++)
        //{
        //    answerTexts[i].text = q.answers[i];
        //    int index = i; // penting supaya delegate benar
        //    answerButtons[i].onClick.RemoveAllListeners();
        //    answerButtons[i].onClick.AddListener(() => SelectAnswer(index));
        //}

        questionImage.gameObject.SetActive(q.questionImage != null);
        if (q.questionImage != null) questionImage.sprite = q.questionImage;

        // Reset semua tombol
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerTexts[i].text = q.answers[i];
            int index = i;
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => SelectAnswer(index));
            answerButtons[i].interactable = true;

            // Reset warna visual tombol (bukan ColorBlock)
            answerButtons[i].image.color = Color.white;
        }


        selectedAnswerIndex = -1;
        nextButton.interactable = false;
        isFeedbackActive = false;
    }

    void SelectAnswer(int index)
    {
        if (isFeedbackActive) return;

        selectedAnswerIndex = index;
        nextButton.interactable = true;

        // 🔹 Set semua tombol ke putih dulu
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].image.color = Color.white;
        }

        // 🔹 Jadikan tombol yang dipilih abu-abu
        answerButtons[index].image.color = new Color(0.8f, 0.8f, 0.8f);
    }

    public void OnNextQuestion()
    {
        // Kalau sedang feedback, artinya pemain ingin SKIP cepat
        if (isFeedbackActive)
        {
            if (feedbackCoroutine != null)
                StopCoroutine(feedbackCoroutine);

            ProceedToNextQuestion();
            return;
        }

        if (selectedAnswerIndex == -1) return; // belum pilih jawaban

        // Mulai proses feedback
        feedbackCoroutine = StartCoroutine(ShowFeedbackAndNext());


        //if (selectedAnswerIndex == questions[currentQuestionIndex].correctAnswerIndex)
        //{
        //    score++;
        //}

        //currentQuestionIndex++;
        //ShowQuestion();
    }

    private IEnumerator ShowFeedbackAndNext()
    {
        isFeedbackActive = true;

        QuizQuestionSO q = questions[currentQuestionIndex];
        bool isCorrect = (selectedAnswerIndex == q.correctAnswerIndex);

        // 🔹 Kunci semua tombol dan tampilkan warna hasil
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].interactable = false;

            if (i == q.correctAnswerIndex)
                answerButtons[i].image.color = Color.green;
            else if (i == selectedAnswerIndex)
                answerButtons[i].image.color = Color.red;
            else
                answerButtons[i].image.color = Color.white;
        }

        // Tambah skor jika benar
        if (isCorrect) score++;

        // Tunggu delay otomatis
        float timer = 0f;
        while (timer < autoNextDelay)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        ProceedToNextQuestion();
    }

    private void ProceedToNextQuestion()
    {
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
