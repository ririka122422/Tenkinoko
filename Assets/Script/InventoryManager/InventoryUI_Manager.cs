using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI_Manager : MonoBehaviour
{
    public static InventoryUI_Manager Instance;

    [Header("Panel Control")]
    public GameObject bagPanelRoot;
    public Button closeBagButton;

    [Header("Category Filters (分類按鈕)")]
    public Button foodFilterBtn;    // 食物 (含食材)
    public Button drinkFilterBtn;   // 飲料
    public Button clothesFilterBtn; // 衣服
    public Button giftFilterBtn;    // 禮物
    public Button otherFilterBtn;   // 其他 (消耗品、關鍵道具、服務)

    [Header("Scroll View Setting")]
    public ScrollRect bagScrollRect;
    public Transform gridContent;
    public GameObject slotPrefab;

    [Header("Tooltip View (浮動提示框)")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipName;
    public TextMeshProUGUI tooltipDesc;
    public TextMeshProUGUI tooltipCount;
    public Vector3 tooltipOffset = new Vector3(20, -20, 0);

    private List<InventorySlotPanel> spawnedSlots = new List<InventorySlotPanel>();

    // === [新增] 用來記憶上一次的分類狀態 ===
    private List<ItemType> lastSelectedFilters = new List<ItemType>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        InventoryManager.Instance.OnInventoryChanged += RefreshUI;
        if (closeBagButton) closeBagButton.onClick.AddListener(ClosePanel);

        // === 綁定五大分類按鈕，分配對應的 ItemType ===
        if (foodFilterBtn)
            foodFilterBtn.onClick.AddListener(() => ChangeCategory(new List<ItemType> { ItemType.Food, ItemType.Ingredients }));

        if (drinkFilterBtn)
            drinkFilterBtn.onClick.AddListener(() => ChangeCategory(new List<ItemType> { ItemType.Drink }));

        if (clothesFilterBtn)
            clothesFilterBtn.onClick.AddListener(() => ChangeCategory(new List<ItemType> { ItemType.Clothes }));

        if (giftFilterBtn)
            giftFilterBtn.onClick.AddListener(() => ChangeCategory(new List<ItemType> { ItemType.Gift }));

        if (otherFilterBtn)
            otherFilterBtn.onClick.AddListener(() => ChangeCategory(new List<ItemType> { ItemType.Consumable, ItemType.KeyItem, ItemType.Service }));

        // 預設狀態：第一次打開時顯示食物類
        lastSelectedFilters = new List<ItemType> { ItemType.Food, ItemType.Ingredients };

        tooltipPanel.SetActive(false);
        bagPanelRoot.SetActive(false);
    }

    void Update()
    {
        // 提示框跟隨滑鼠位置
        if (tooltipPanel != null && tooltipPanel.activeSelf)
        {
            tooltipPanel.transform.position = Input.mousePosition + tooltipOffset;
        }
    }

    public void ChangeCategory(List<ItemType> types)
    {
        lastSelectedFilters = types; // 記住玩家這次選的分類

        // 只有在「主動切換分類」時，才將捲軸重置到最上方
        if (bagScrollRect != null) bagScrollRect.verticalNormalizedPosition = 1f;

        RefreshUI();
    }

    public void ShowPanel()
    {
        bagPanelRoot.SetActive(true);

        // 注意：這裡移除了捲軸置頂的程式碼！
        // 這樣不僅會記住上次的分類，連上次往下滑到一半的位置都能記住
        RefreshUI();
    }

    public void ClosePanel()
    {
        bagPanelRoot.SetActive(false);
        HideTooltip();
    }

    void RefreshUI()
    {
        foreach (Transform child in gridContent) Destroy(child.gameObject);
        spawnedSlots.Clear();

        // 讀取「記憶中的分類」來拿取資料
        List<InventorySlot> filteredBag = InventoryManager.Instance.GetItemsByTypes(lastSelectedFilters);

        foreach (InventorySlot slot in filteredBag)
        {
            GameObject newSlot = Instantiate(slotPrefab, gridContent);
            InventorySlotPanel slotUI = newSlot.GetComponent<InventorySlotPanel>();

            slotUI.Setup(slot, (clickedPanel) => Debug.Log($"點擊了 {clickedPanel.GetSlot().item.itemName}"));
            spawnedSlots.Add(slotUI);
        }

        HideTooltip();
    }

    public void ShowTooltip(InventorySlot slot)
    {
        tooltipPanel.SetActive(true);
        if (tooltipName) tooltipName.text = slot.item.itemName;
        if (tooltipDesc) tooltipDesc.text = slot.item.description;
        if (tooltipCount) tooltipCount.text = $"持有: {slot.quantity}";
    }

    public void HideTooltip()
    {
        if (tooltipPanel != null) tooltipPanel.SetActive(false);
    }
}