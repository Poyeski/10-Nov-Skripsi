using System;

public static class QuestEvents
{
    public static Action<string> OnEnemyDefeated; // param: enemy name/ID
    public static Action<string> OnBossDefeated;  // param: boss name/ID
    public static Action OnVIPSurvived;
    public static Action<string> OnObjectShot;    // param: object name/ID

    public static void EnemyDefeated(string enemyID) => OnEnemyDefeated?.Invoke(enemyID);
    public static void BossDefeated(string bossID) => OnBossDefeated?.Invoke(bossID);
    public static void VIPSurvived() => OnVIPSurvived?.Invoke();
    public static void ObjectShot(string objectID) => OnObjectShot?.Invoke(objectID);
}
