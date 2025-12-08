using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Kirim data hasil quiz (nama, nilai) ke Google Apps Script (Spreadsheet).
/// Attach ke GameObject yang ada di scene F_Result (atau di persistent Core).
/// </summary>
public class QuizResultSender : MonoBehaviour
{
    [Header("Google Apps Script URL (Web App)")]
    [Tooltip("Ganti dengan URL Web App hasil deploy Apps Script mu")]
    public string googleScriptUrl = "https://script.google.com/macros/s/AKfycbx.../exec";

    [Header("Options")]
    public bool autoSendOnStart = false; // kalau true, akan coba kirim otomatis ketika scene F_Result terbuka
    public int maxRetries = 2; // berapa kali mencoba ulang jika gagal

    // Public method yang bisa dipanggil dari kode lain
    public void SendResult(string playerName, int numericScore, string details = "")
    {
        StartCoroutine(PostToGoogle(playerName, numericScore, details));
    }

    // Coroutine yang melakukan POST
    private IEnumerator PostToGoogle(string name, int score, string details)
    {
        // Construct payload
        var payload = new Payload { nama = name, nilai = score, details = details };
        string json = JsonUtility.ToJson(payload);
        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

        int attempts = 0;
        UnityWebRequest www = null;

        while (attempts <= maxRetries)
        {
            attempts++;
            www = new UnityWebRequest(googleScriptUrl, "POST");
            www.uploadHandler = new UploadHandlerRaw(body);
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");

            yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            bool hasError = www.result != UnityWebRequest.Result.Success;
#else
            bool hasError = www.isNetworkError || www.isHttpError;
#endif

            if (!hasError)
            {
                Debug.Log("[QuizResultSender] Successfully sent result to Google Sheet.");
                Debug.Log("[QuizResultSender] Response: " + www.downloadHandler.text);
                yield break;
            }
            else
            {
                Debug.LogWarning($"[QuizResultSender] Attempt {attempts} failed: {www.error}");
                // jika sudah mencapai limit retry, log error dan exit
                if (attempts > maxRetries)
                {
                    Debug.LogError("[QuizResultSender] All attempts failed. Last response: " + www.downloadHandler.text);
                    yield break;
                }
                else
                {
                    // tunggu sejenak sebelum retry
                    yield return new WaitForSeconds(1.0f);
                }
            }
        }
    }

    // Opsional auto-send
    private void Start()
    {
        if (autoSendOnStart)
        {
            // Ambil nilai yang disimpan oleh QuizResult (PlayerPrefs)
            string playerName = PlayerPrefs.GetString("PlayerName", "Pemain");
            int numericScore = PlayerPrefs.GetInt("QuizNumericScore", 0);
            SendResult(playerName, numericScore, "autoSendOnStart");
        }
    }

    [System.Serializable]
    private class Payload
    {
        public string nama;
        public int nilai;
        public string details;
        public Payload(string n = "", int s = 0, string d = "") { nama = n; nilai = s; details = d; }
    }
}
