using UnityEngine;
using TMPro;

public class QuizResult : MonoBehaviour
{
    public TMP_Text resultText;       // untuk "2/2 soal benar"
    public TMP_Text numericScoreText; // 🔹 UI baru untuk "100"

    void Start()
    {
        int score = PlayerPrefs.GetInt("QuizScore", 0);
        int total = PlayerPrefs.GetInt("QuizTotal", 0);
        int numericScore = PlayerPrefs.GetInt("QuizNumericScore", 0);

        // 🔹 Tampilkan hasil
        resultText.text = $"{score}/{total} soal benar";
        numericScoreText.text = numericScore.ToString(); // misal "90" atau "100"
    }
}
