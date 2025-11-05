using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterUIDescription : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TMP_Text charNameText;
    public Image charImage;
    public TMP_Text charDescriptionText;
    public GameObject panelRoot; // drag CharacterDescriptionPage ke sini dari Inspector
    

    public void SetCharacterInfo(string name, Sprite image, string description)
    {
        charNameText.text = name;
        charImage.sprite = image;
        charDescriptionText.text = description;
    }

    public void Clear()
    {
        charNameText.text = "";
        charImage.sprite = null;
        charDescriptionText.text = "";

        if (panelRoot != null)
            panelRoot.SetActive(false);
    }
}
