using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ItemReaction
{
    [Header("目標物品")]
    public ItemData targetItem; // 指定某個特定物品

    [Header("反應數值")]
    public int favorabilityAdd; // 好感度增減
    public int moodAdd;         // 情緒/穩定度增減
    public int satietyAdd;      // 飽食度增減 (如果是食物)

    [Header("反應對話")]
    [TextArea] public string responseDialogue; // 角色說的話
    // public string animationName; // 如果未來要有動作反應可加在這
}

[CreateAssetMenu(fileName = "NewCharacterReaction", menuName = "Character/Reaction Data")]
public class CharacterReactionSO : ScriptableObject
{
    [Header("預設反應 (當物品不在特殊清單時)")]
    public ItemReaction defaultGiftReaction;
    public ItemReaction defaultFoodReaction;

    [Header("特殊物品反應清單")]
    public List<ItemReaction> specialReactions;

    // 搜尋反應的方法
    public ItemReaction GetReaction(ItemData item)
    {
        // 1. 先找有沒有特殊設定
        foreach (var reaction in specialReactions)
        {
            if (reaction.targetItem == item)
            {
                return reaction;
            }
        }

        // 2. 如果沒有，回傳預設值
        if (item.itemType == ItemType.Gift) return defaultGiftReaction;
        if (item.itemType == ItemType.Food || item.itemType == ItemType.Drink) return defaultFoodReaction;

        return defaultGiftReaction; // 萬用保底
    }
}   