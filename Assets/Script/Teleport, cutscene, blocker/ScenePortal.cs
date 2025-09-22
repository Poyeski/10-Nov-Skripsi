using UnityEngine;
using UnityEngine.SceneManagement;

public static class TravelContext
{
    // Diisi sebelum pindah ke scene gameplay pertama
    public static string TargetSpawnId;
    public static bool UseSpawnOverride;
}

public enum QuestCheckType
{
    Active,
    Complete
}

[RequireComponent(typeof(Collider2D))]
public class ScenePortal : MonoBehaviour
{
    [Header("Destination")]
    public string sceneName;     // nama scene tujuan (Build Settings)
    public string spawnId;       // ID spawn di scene tujuan (contoh: "FromPort", "FromHQ")

    [Header("Behavior")]
    public string playerTag = "Player";
    public bool useTrigger = true;     // true: pindah saat masuk trigger
    public bool saveBeforeLoad = true; // opsional

    [Header("Quest Requirement")]
    public bool requireQuest = false;          // aktifkan jika portal butuh quest
    public QuestCheckType questCheckType;      // tipe cek: active / complete
    public string questID;                     // quest ID (string)
    public Quest questSO;                      // reference ke ScriptableObject quest

    [Header("Debug / Bypass")]
    public bool bypassRequirements = false;    // jika true, portal bisa dipakai tanpa cek quest / player


    //private void Reset()
    //{
    //    var col3D = GetComponent<Collider2D>();
    //    if (col3D) col3D.isTrigger = true;
    //}
    private void Reset()
    {
        var col2D = GetComponent<Collider2D>();
        if (col2D) col2D.isTrigger = true;
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (useTrigger && other.CompareTag(playerTag)) UsePortal();
    //}
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (useTrigger && other.CompareTag(playerTag)) UsePortal();
    }

    // bisa dipanggil manual (input E, tombol UI, dsb.)
    public void UsePortal()
    {

        // Bypass dulu jika toggle diaktifkan
        if (bypassRequirements)
        {
            Debug.Log("[Portal] Bypass active. Portal can be used.");
            LoadScene();
            return;
        }
        // Cek quest requirement
        // Pinpoint: ScenePortal.cs, UsePortal() function
        if (requireQuest)
        {
            bool questMet = false;

            if (!string.IsNullOrEmpty(questID))
            {
                if (questCheckType == QuestCheckType.Active)
                    questMet = QuestController.Instance.IsQuestActive(questID);
                else if (questCheckType == QuestCheckType.Complete)
                    // Revisi: juga cek hand-in
                    questMet = QuestController.Instance.IsQuestCompleted(questID)
                               || QuestController.Instance.IsQuestHandedIn(questID);
            }

            if (!questMet && questSO != null)
            {
                if (questCheckType == QuestCheckType.Active)
                    questMet = QuestController.Instance.IsQuestActive(questSO.questID);
                else if (questCheckType == QuestCheckType.Complete)
                    // Revisi: juga cek hand-in
                    questMet = QuestController.Instance.IsQuestCompleted(questSO.questID)
                               || QuestController.Instance.IsQuestHandedIn(questSO.questID);
            }

            if (!questMet)
            {
                Debug.Log($"[Portal] Quest requirement not met. Cannot use portal '{sceneName}'.");
                return;
            }
        }
        // semua ok, lanjut load scene
        LoadScene();
    }

    private void LoadScene()
    {
        if (string.IsNullOrEmpty(sceneName)) return;

        TravelContext.TargetSpawnId = spawnId;
        TravelContext.UseSpawnOverride = !string.IsNullOrEmpty(spawnId);

        Debug.Log($"[Portal] To '{sceneName}' spawnId='{spawnId}' override={TravelContext.UseSpawnOverride}");
        SceneManager.LoadScene(sceneName);
    }

}