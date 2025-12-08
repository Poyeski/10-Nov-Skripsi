using UnityEngine;
using TMPro;

public class QuizResult : MonoBehaviour
{
    public TMP_Text resultText;        // "2/2 soal benar"
    public TMP_Text numericScoreText;  // "100"
    public TMP_Text playerNameText;    // 🔹 Tambahan baru

    void Start()
    {
        int score = PlayerPrefs.GetInt("QuizScore", 0);
        int total = PlayerPrefs.GetInt("QuizTotal", 0);
        int numericScore = PlayerPrefs.GetInt("QuizNumericScore", 0);
        string playerName = PlayerPrefs.GetString("PlayerName", "Pemain"); // default "Pemain"

        resultText.text = $"{score}/{total} soal benar";
        numericScoreText.text = numericScore.ToString();

        // 🔹 Tampilkan nama di UI hasil
        if (playerNameText != null)
            playerNameText.text = $"Nama: {playerName}";

        // === kirim hasil ke Google Sheet (opsional: bisa dimatikan) ===
        var sender = FindObjectOfType<QuizResultSender>();
        if (sender != null)
        {
            sender.SendResult(playerName, numericScore, $"{score}/{total}");
        }
        else
        {
            Debug.LogWarning("[QuizResult] QuizResultSender tidak ditemukan di scene. Jika mau kirim, taruh GameObject dengan QuizResultSender di scene F_Result.");
        }
    }
}
