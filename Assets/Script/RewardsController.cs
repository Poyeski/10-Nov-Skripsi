using UnityEngine;

public class RewardsController : MonoBehaviour
{
    public static RewardsController Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)Instance = this;
        else Destroy(gameObject); // Ensure only one instance exists
    }

    public void GiveQuestReward(Quest quest)
    {
        if (quest?.questRewards == null) return;

        foreach (var reward in quest.questRewards)
        {
            switch (reward.type)
            {
                case RewardType.Item:
                    //GiveItemReward
                    GiveItemReward(reward.rewardID, reward.amount);
                    break;
                case RewardType.Gold:
                    //GiveItemReward
                    break;
                case RewardType.Experience:
                    //GiveItemReward
                    break;
                case RewardType.Custom:
                    //GiveItemReward
                    break;

            }
        }
    }

    public void GiveItemReward(int itemID, int amount)
    {
        // Implement logic to give item reward
        Debug.Log($"Giving {amount} of item ID {itemID}");

        var itemPrefab = FindAnyObjectByType<ItemDictionary>()?.GetItemPrefab(itemID);

        if (itemPrefab == null) return;

        for(int i = 0; i < amount; i++)
        {
            if (!InventoryController.Instance.AddItem(itemPrefab))
            {
                GameObject dropItem = Instantiate(itemPrefab, transform.position + Vector3.down, Quaternion.identity); //
                dropItem.GetComponent<BounceEffect>().StartBounce();
            }
            else
            {
                Debug.Log($"Item {itemID} added to inventory.");
                //show notif pop up
                itemPrefab.GetComponent<Item>().ShowPopUp();
            }
        }
    }
}
