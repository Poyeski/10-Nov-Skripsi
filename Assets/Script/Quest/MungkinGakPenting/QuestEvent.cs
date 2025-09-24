using System;
using UnityEngine;

public static class QuestEvents
{
    public static Action<string> OnEnemyDefeated;
    public static Action<string> OnBossDefeated;
    public static Action OnVIPSurvived;

    // Lama: berdasarkan ID
    public static Action<string> OnObjectShot;
    // Baru: langsung dari GameObject
    //public static Action<GameObject> OnObjectShotObject;
    public static event Action<GameObject> OnObjectShotObject;

    public static void ObjectShotObject(GameObject go) => OnObjectShotObject?.Invoke(go);

    public static void EnemyDefeated(string enemyID) => OnEnemyDefeated?.Invoke(enemyID);
    public static void BossDefeated(string bossID) => OnBossDefeated?.Invoke(bossID);
    public static void VIPSurvived() => OnVIPSurvived?.Invoke();
    public static void ObjectShot(string objectID) => OnObjectShot?.Invoke(objectID);
    public static void ObjectShot(GameObject obj) => OnObjectShotObject?.Invoke(obj);
    // 🆕 Tambah event baru
    public static Action<string> OnLocationReached; // ✅ baru

    // Event lain yang sudah ada...
    public static System.Action<string> OnNPCTalked;
    

}
