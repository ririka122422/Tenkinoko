using UnityEngine;
using UnityEngine.UI;
using TMPro; // �p�G�A�� TextMeshPro

public class IngredientSlotUI : MonoBehaviour
{
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI amountText;
    public TextMeshProUGUI difficultyText; // 連結到 Prefab 內的難度文字元件
    public Button selectButton;

    private ItemData myItemData;

    public void SetupSlot(InventorySlot slot)
    {
        myItemData = slot.item;
        iconImage.sprite = slot.item.icon;

        if (nameText != null) nameText.text = slot.item.itemName;
        if (amountText != null) amountText.text = "x" + slot.quantity;

        if (difficultyText != null)
        {
            int diff = slot.item.cookingDifficulty;
            difficultyText.text = new string('★', diff) + new string('☆', 5 - diff);
        }

        // �M���ª���ť���A�j�w�I���ƥ�
        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(() =>
        {
            CookingGameController.Instance.SelectIngredient(myItemData);
        });
    }
}