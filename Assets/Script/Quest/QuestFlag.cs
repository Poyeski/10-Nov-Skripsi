using UnityEngine;

[CreateAssetMenu(fileName = "New QuestFlag", menuName = "Quest/Flag")]
public class QuestFlag : ScriptableObject
{
    [Tooltip("ID unik untuk flag ini, misalnya 'after_mallaby_dead'")]
    public string flagID;

    [Tooltip("Status awal flag (biasanya false)")]
    public bool defaultValue = false;
}
