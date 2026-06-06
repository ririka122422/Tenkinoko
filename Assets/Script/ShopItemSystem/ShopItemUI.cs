using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemUI : MonoBehaviour
{
    [Header("UI Components")]
    public Image itemIcon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;

    // 顯示剩餘庫存的文字
    public TextMeshProUGUI stockText;

    public Button button;

    [Header("Color Settings")]
    public Image backgroundImage;
    public Color normal = Color.white;
    public Color onSelect = Color.gray;

    [Header("Sold Out Settings")]
    public GameObject soldOutObj; // 建議這個物件上面不要有 "Image" 或 "CanvasRenderer" 會擋住射線，或者把它的 Raycast Target 取消勾選
    public TextMeshProUGUI soldOutText;

    private ItemData currentData;
    private ShopManager shopManager;

    public void Setup(ItemData data, ShopManager manager, bool isSoldOut, int remainingStock)
    {
        currentData = data;
        shopManager = manager;

        itemIcon.sprite = data.icon;
        nameText.text = data.itemName;

        // 設定剩餘數量文字
        if (stockText != null)
        {
            if (data.limitType == PurchaseLimitType.Unlimited)
                stockText.text = "";
            else
                stockText.text = $"剩餘: {remainingStock}";
        }

        // === [修改重點] ===
        if (isSoldOut)
        {
            priceText.text = "已售罄";

            // [關鍵修改] 即使售罄，按鈕依然要可以按，這樣才能查看詳情
            button.interactable = true;

            // 顯示售罄遮罩 (請確保這個遮罩的 Image Component 的 "Raycast Target" 是取消勾選的，不然會擋住點擊)
            if (soldOutObj != null) soldOutObj.SetActive(true);
        }
        else
        {
            priceText.text = $"${data.price}";
            button.interactable = true;
            if (soldOutObj != null) soldOutObj.SetActive(false);
        }
        // ================

        SetSelected(false);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClickItem);
    }

    void OnClickItem()
    {
        shopManager.SelectItem(currentData);
    }

    public void SetSelected(bool isSelected)
    {
        if (backgroundImage != null)
        {
            backgroundImage.color = isSelected ? onSelect : normal;
        }
    }

    public ItemData GetData()
    {
        return currentData;
    }
}