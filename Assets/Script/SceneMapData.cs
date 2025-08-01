using UnityEngine;

[CreateAssetMenu(menuName = "Map/Scene Map Data")]
public class SceneMapData : ScriptableObject
{
    public string sceneName;              // Harus sama dengan nama scene di Unity
    public Sprite sceneMapImage;          // Screenshot Map
    public bool showMap = true;           // Bisa di-off-kan
}

