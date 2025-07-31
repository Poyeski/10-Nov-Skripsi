using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuestDescriptionUI : MonoBehaviour
{
    public TMP_Text questNameText;
    public Image questImage;
    public TMP_Text questDescriptionText;

    public static QuestDescriptionUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Clear(); // kosongkan saat awal
    }

    public void SetQuestDetail(Quest quest)
    {
        if (quest == null)
        {
            Clear();
            return;
        }

        questNameText.text = quest.questName;
        questDescriptionText.text = quest.description;
        questImage.sprite = quest.questImage; // nanti kita tambahkan di Quest.cs
    }

    public void Clear()
    {
        questNameText.text = "";
        questDescriptionText.text = "";
        questImage.sprite = null;
        questImage.color = new Color(1, 1, 1, 0); // hide image
    }

    public void ShowImage()
    {
        questImage.color = new Color(1, 1, 1, 1); // show image
    }
}
