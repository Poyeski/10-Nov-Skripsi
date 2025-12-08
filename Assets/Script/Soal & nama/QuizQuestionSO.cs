using UnityEngine;

[CreateAssetMenu(fileName = "NewQuizQuestion", menuName = "Quiz/Question")]
public class QuizQuestionSO : ScriptableObject
{
    [TextArea(2, 5)]
    public string questionText; // pertanyaan

    public Sprite questionImage; // opsional, bisa kosong kalau gak pakai gambar

    [Header("Pilihan Jawaban (isi 4 opsional)")]
    public string[] answers = new string[4]; // a,b,c,d

    [Header("Index Jawaban Benar (0 = a, 1 = b, dst)")]
    public int correctAnswerIndex;
}
