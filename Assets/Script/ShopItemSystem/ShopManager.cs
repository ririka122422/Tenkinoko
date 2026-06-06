using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;

    [Header("Popup Reference")]
    public PurchaseSuccessPopup successPopup;

    [Header("Settings")]
    public GameObject shopPanelRoot;
    public ScrollRect shopScrollRect;

    private List<ShopItemUI> spawnedItemUIs = new List<ShopItemUI>();
    private List<ItemData> currentShopItems;

    [Header("Grid UI")]
    public Transform gridContainer;
    public GameObject itemPrefab;
    public Button closeShopBtn;
    public TextMeshProUGUI PlayerMoney;
    public TextMeshProUGUI ShopName;
    public Image ShopIcon;

    [Header("購買UI")]
    public GameObject BuyRootPanel;
    public TextMeshProUGUI detailNameText;
    public TextMeshProUGUI detailDescText;
    public TextMeshProUGUI PlayerHaveCount; // 玩家持有數
    public TextMeshProUGUI quantityText;
    public TextMeshProUGUI totalPriceText;
    public Image ItemImage;//商品圖
    public Button plusBtn;
    public Button minusBtn;
    public Button buyBtn;
    public Button CancelBtn; // 取消購買按鈕
    public TextMeshProUGUI playerBalanceText;

    private ItemData selectedItem;
    private int currentQuantity = 1;

    public ItemData freeFood;
    public ItemData freeDoll;

    // === 庫存記錄系統 ===
    public static Dictionary<string, int> GlobalPurchaseRecords = new Dictionary<string, int>();
    private Dictionary<string, int> VisitPurchaseRecords = new Dictionary<string, int>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void initilize(GameSaveData gameSaveData)
    {
        LoadShopRecords(gameSaveData.shopRecords);

        plusBtn.onClick.AddListener(() => ChangeQuantity(1));
        minusBtn.onClick.AddListener(() => ChangeQuantity(-1));
        buyBtn.onClick.AddListener(BuyItem);
        closeShopBtn.onClick.AddListener(CloseShop);

        if (CancelBtn != null) CancelBtn.onClick.AddListener(CloseBuyPanel);

        shopPanelRoot.SetActive(false);
        if (BuyRootPanel != null) BuyRootPanel.SetActive(false);
    }

    public void OpenShop(Store storeData)
    {
        currentShopItems = storeData.StoreItems;
        VisitPurchaseRecords.Clear();

        if (shopPanelRoot != null) shopPanelRoot.SetActive(true);
        if (BuyRootPanel != null) BuyRootPanel.SetActive(false);

        if (ShopName != null) ShopName.text = storeData.StoreName;

        ShopThemePackSO shopTheme = storeData.shopThemePack;

        CameraSetting.Instance.SetBlurTo(15, 0.2f);
        UpdatePlayerBalanceUI();
        RefreshGrid();
        SetUpShopTheme(shopTheme);

        if (shopScrollRect != null)
        {
            shopScrollRect.horizontalNormalizedPosition = 0f;
        }

        selectedItem = null;
    }

    public void CloseShop()
    {
        HomePageUIManagr.Instance.UpdateHomePageUI();
        CameraSetting.Instance.SetBlurTo(0, 0.2f);
        if (shopPanelRoot != null) shopPanelRoot.SetActive(false);
        if (BuyRootPanel != null) BuyRootPanel.SetActive(false);
    }

    void RefreshGrid()
    {
        foreach (Transform child in gridContainer) Destroy(child.gameObject);
        spawnedItemUIs.Clear();

        if (currentShopItems == null || currentShopItems.Count == 0) return;

        foreach (ItemData item in currentShopItems)
        {
            GameObject obj = Instantiate(itemPrefab, gridContainer);
            ShopItemUI itemUI = obj.GetComponent<ShopItemUI>();

            bool isSoldOut = CheckIsSoldOut(item);
            int stock = GetRemainingStock(item);

            itemUI.Setup(item, this, isSoldOut, stock);
            spawnedItemUIs.Add(itemUI);
        }
    }

    void UpdatePurchasePanel()
    {
        if (selectedItem == null) return;

        // 讀取並顯示玩家當前持有數量
        if (PlayerHaveCount != null)
        {
            int ownedCount = 0;
            if (InventoryManager.Instance != null)
            {
                var slot = InventoryManager.Instance.myBag.Find(x => x.item == selectedItem);
                if (slot != null)
                {
                    ownedCount = slot.quantity;
                }
            }
            PlayerHaveCount.text = $"已持有: {ownedCount}";
        }

        if (CheckIsSoldOut(selectedItem))
        {
            quantityText.text = "0";
            totalPriceText.text = "已售罄";
            buyBtn.interactable = false;
            return;
        }

        quantityText.text = currentQuantity.ToString();
        int totalCost = selectedItem.price * currentQuantity;
        totalPriceText.text = $"購買 : ${totalCost}";

        int playerMoney = Player.Instance.Money;
        PlayerMoney.text = $"金錢：{playerMoney} $";
        bool hasEnoughMoney = (playerMoney >= totalCost);

        int currentStock = GetRemainingStock(selectedItem);
        bool hasEnoughStock = (selectedItem.limitType == PurchaseLimitType.Unlimited) || (currentStock >= currentQuantity);

        bool validQuantity = currentQuantity > 0;

        buyBtn.interactable = hasEnoughMoney && hasEnoughStock && validQuantity;
    }

    bool CheckIsSoldOut(ItemData item)
    {
        if (item.limitType == PurchaseLimitType.Unlimited) return false;

        int boughtCount = 0;

        if (item.limitType == PurchaseLimitType.Global)
        {
            if (GlobalPurchaseRecords.ContainsKey(item.id))
                boughtCount = GlobalPurchaseRecords[item.id];
        }
        else if (item.limitType == PurchaseLimitType.PerVisit)
        {
            if (VisitPurchaseRecords.ContainsKey(item.id))
                boughtCount = VisitPurchaseRecords[item.id];
        }

        return boughtCount >= item.maxStock;
    }

    int GetRemainingStock(ItemData item)
    {
        if (item.limitType == PurchaseLimitType.Unlimited) return 999;

        int boughtCount = 0;
        if (item.limitType == PurchaseLimitType.Global)
        {
            GlobalPurchaseRecords.TryGetValue(item.id, out boughtCount);
        }
        else if (item.limitType == PurchaseLimitType.PerVisit)
        {
            VisitPurchaseRecords.TryGetValue(item.id, out boughtCount);
        }

        return Mathf.Max(0, item.maxStock - boughtCount);
    }

    public void BuyItem()
    {
        StartCoroutine(BuyItemRoutine());
    }

    IEnumerator BuyItemRoutine()
    {
        if (selectedItem == null) yield break;

        int remaining = GetRemainingStock(selectedItem);
        if (remaining < currentQuantity && selectedItem.limitType != PurchaseLimitType.Unlimited)
        {
            Debug.Log("庫存不足！");
            yield break;
        }

        int totalCost = selectedItem.price * currentQuantity;

        if (Player.Instance.Money >= totalCost)
        {
            Player.Instance.addMoney(-totalCost);
            UpdatePlayerBalanceUI();

            InventoryManager.Instance.AddItem(selectedItem, currentQuantity);
            RecordPurchase(selectedItem, currentQuantity);

            yield return successPopup.ShowPurchaseSuccess(selectedItem.itemName, currentQuantity, selectedItem.icon);

            RefreshGrid();

            // 購買完成後再次呼叫 SelectItem，觸發 UpdatePurchasePanel 來刷新最新的「持有數量」
            SelectItem(selectedItem);
        }
    }

    void RecordPurchase(ItemData item, int quantity)
    {
        if (item.limitType == PurchaseLimitType.Unlimited) return;

        if (item.limitType == PurchaseLimitType.Global)
        {
            if (GlobalPurchaseRecords.ContainsKey(item.id))
                GlobalPurchaseRecords[item.id] += quantity;
            else
                GlobalPurchaseRecords[item.id] = quantity;
        }
        else if (item.limitType == PurchaseLimitType.PerVisit)
        {
            if (VisitPurchaseRecords.ContainsKey(item.id))
                VisitPurchaseRecords[item.id] += quantity;
            else
                VisitPurchaseRecords[item.id] = quantity;
        }
    }

    public void SelectItem(ItemData data)
    {
        selectedItem = data;
        currentQuantity = 1;

        if (detailNameText != null) detailNameText.text = data.itemName;
        if (detailDescText != null) detailDescText.text = data.description;

        // [新增] 更新商品圖
        if (ItemImage != null && data.icon != null)
        {
            ItemImage.sprite = data.icon;
            // 如果你的商品圖 UI 框大小不一，建議加上 SetNativeSize()，這樣圖片就不會被拉伸變形
            //ItemImage.SetNativeSize();
        }

        if (BuyRootPanel != null) BuyRootPanel.SetActive(true);

        foreach (var ui in spawnedItemUIs)
        {
            bool isTarget = (ui.GetData() == data);
            ui.SetSelected(isTarget);
        }

        UpdatePurchasePanel();
    }

    public void CloseBuyPanel()
    {
        if (BuyRootPanel != null) BuyRootPanel.SetActive(false);
        selectedItem = null;

        foreach (var ui in spawnedItemUIs)
        {
            ui.SetSelected(false);
        }
    }

    void ChangeQuantity(int amount)
    {
        if (selectedItem == null) return;

        int nextQuantity = currentQuantity + amount;
        int maxCanBuy = GetRemainingStock(selectedItem);

        if (nextQuantity < 1) nextQuantity = 1;
        if (selectedItem.limitType != PurchaseLimitType.Unlimited && nextQuantity > maxCanBuy)
            nextQuantity = maxCanBuy;

        if (maxCanBuy == 0) nextQuantity = 0;

        currentQuantity = nextQuantity;
        UpdatePurchasePanel();
    }

    void UpdatePlayerBalanceUI()
    {

        int playerMoney = Player.Instance.Money;
        PlayerMoney.text = $"金錢：{playerMoney} $";
        //if (playerBalanceText != null) playerBalanceText.text = $"餘額: ${Player.Instance.Money}";
    }

    void SetUpShopTheme(ShopThemePackSO shopTheme)
    {
        // [修改] 更新商店圖並設定為 Native Size
        if (ShopIcon != null && shopTheme != null && shopTheme.ShopIcon != null)
        {
            ShopIcon.sprite = shopTheme.ShopIcon;
            ShopIcon.SetNativeSize(); // 讓商店圖自動維持原始大小
        }
    }

    public void LoadShopRecords(List<ShopSaveData> saveDatas)
    {
        GlobalPurchaseRecords.Clear();

        foreach (var data in saveDatas)
        {
            if (!GlobalPurchaseRecords.ContainsKey(data.ItemID))
            {
                GlobalPurchaseRecords.Add(data.ItemID, data.BoughtCount);
            }
        }
    }

    public List<ShopSaveData> GetShopSaveData()
    {
        List<ShopSaveData> saveDatas = new List<ShopSaveData>();

        foreach (var pair in GlobalPurchaseRecords)
        {
            ShopSaveData data = new ShopSaveData();
            data.ItemID = pair.Key;
            data.BoughtCount = pair.Value;
            saveDatas.Add(data);
        }

        return saveDatas;
    }
}