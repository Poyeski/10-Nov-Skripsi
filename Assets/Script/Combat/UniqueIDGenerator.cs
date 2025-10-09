using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

[ExecuteInEditMode] // 🔹 jalan di Editor (bahkan tanpa Play)
public class UniqueIDGenerator : MonoBehaviour
{
    private void OnValidate()
    {
        // ==============================
        // 🔹 Untuk musuh biasa
        // ==============================
        New2EnemyController enemy = GetComponent<New2EnemyController>();
        if (enemy != null && string.IsNullOrEmpty(enemy.enemyID))
        {
            enemy.enemyID = $"{gameObject.scene.name}_{gameObject.name}_{System.Guid.NewGuid()}";
#if UNITY_EDITOR
            MarkDirty(enemy, "Enemy");
#endif
        }

        // ==============================
        // 🔹 Untuk Boss
        // ==============================
        BossController boss = GetComponent<BossController>();
        if (boss != null && string.IsNullOrEmpty(boss.bossID))
        {
            boss.bossID = $"{gameObject.scene.name}_{gameObject.name}_{System.Guid.NewGuid()}";
#if UNITY_EDITOR
            MarkDirty(boss, "Boss");
#endif
        }

        // ==============================
        // 🔹 Untuk Ally
        // ==============================
        AllyController ally = GetComponent<AllyController>();
        if (ally != null && string.IsNullOrEmpty(ally.allyID))
        {
            ally.allyID = $"{gameObject.scene.name}_{gameObject.name}_{System.Guid.NewGuid()}";
#if UNITY_EDITOR
            MarkDirty(ally, "Ally");
#endif
        }

        // ==============================
        // 🔹 Untuk VIP
        // ==============================
        VIPController vip = GetComponent<VIPController>();
        if (vip != null && string.IsNullOrEmpty(vip.vipID))
        {
            vip.vipID = $"{gameObject.scene.name}_{gameObject.name}_{System.Guid.NewGuid()}";
#if UNITY_EDITOR
            MarkDirty(vip, "VIP");
#endif
        }
    }

#if UNITY_EDITOR
    private void MarkDirty(Object target, string typeName)
    {
        EditorUtility.SetDirty(target);
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
        Debug.Log($"[UniqueIDGenerator] Generated {typeName} ID untuk {gameObject.name}");
    }
#endif
}
