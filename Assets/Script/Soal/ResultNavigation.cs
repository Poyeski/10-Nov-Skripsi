using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultNavigation : MonoBehaviour
{
    // 🔹 Pindah ke scene soal (quiz)
    public void GoToSoal()
    {
        SceneManager.LoadScene("F_Soal");
    }

    // 🔹 Pindah ke main menu
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
