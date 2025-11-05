using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterIntro", menuName = "History/Character Introduction")]
public class CharacterIntroData : ScriptableObject
{
    public string title;
    public Sprite realLifeImage;
    [TextArea(4, 10)] public string description;
}
