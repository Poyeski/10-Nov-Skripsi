using UnityEngine;

public class SceneSettings : MonoBehaviour
{
    [Tooltip("Centang = scene combat (bisa menembak). Kosong = scene eksplor.")]
    public bool enablePlayer = true;
    public bool enableUI = true;
    public bool enableCombat;
}