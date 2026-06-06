using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// === 夜市 ===
public class LE_NightMarket : Location, IStoreController
{
    public static LE_NightMarket Instance;

    string sunnyBgiName = "BGI_NightMarket";
    string cloudBgiName = "BGI_NightMarket";
    string RainBgiName = "BGI_NightMarket";

    [Header("背景")]
    [SerializeField] Image Bgi;

    [Header("右側資訊面板 UI")]
    public TextMeshProUGUI hoveredStoreNameText; // 顯示店名的 UI
    public TextMeshProUGUI hoveredStoreDescText; // 顯示介紹的 UI
    public GameObject infoPanel; // 可以用來控制資訊欄是否顯示

    [Header("功能按鈕")]
    [SerializeField] Button Button_GoHome;

    [Header("商店資料")]
    public Store ClothesVendors;
    public Store DrinkVendors;
    public Store FoodVendors;
    public Store GameVendors;

    [Header("商店按鈕 (請掛上 UI 物件)")]
    [SerializeField] GameObject BtnObj_ClothesVendors;
    [SerializeField] GameObject BtnObj_DrinkVendors;
    [SerializeField] GameObject BtnObj_FoodVendors;
    [SerializeField] GameObject BtnObj_GameVendors;

    // === [新增] 對應的資訊面板位置 (請在 Inspector 拉入空的 GameObject Transform) ===
    [Header("資訊面板顯示位置")]
    [SerializeField] Transform Pos_ClothesVendors;
    [SerializeField] Transform Pos_DrinkVendors;
    [SerializeField] Transform Pos_FoodVendors;
    [SerializeField] Transform Pos_GameVendors;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    protected override void initilize()
    {
        // [修改] 初始化：把對應的 Transform 也傳進去
        SetupStoreButton(BtnObj_ClothesVendors, ClothesVendors, Pos_ClothesVendors);
        SetupStoreButton(BtnObj_DrinkVendors, DrinkVendors, Pos_DrinkVendors);
        SetupStoreButton(BtnObj_FoodVendors, FoodVendors, Pos_FoodVendors);
        SetupStoreButton(BtnObj_GameVendors, GameVendors, Pos_GameVendors);

        // 預設清空並隱藏
        ClearInfoText();
        Button_GoHome.onClick.AddListener(OnGoHomeClicked);
    }

    // [修改] 增加 Transform 參數
    void SetupStoreButton(GameObject btnObj, Store data, Transform targetPos)
    {
        if (btnObj == null) return;

        // 自動添加 StoreTrigger 元件 (如果沒有的話)
        StoreTrigger trigger = btnObj.GetComponent<StoreTrigger>();
        if (trigger == null) trigger = btnObj.AddComponent<StoreTrigger>();

        // 傳入位置
        trigger.Init(this, data, targetPos);
    }

    void OnGoHomeClicked()
    {
        /*
        GoHome goHomeEvent = new GoHome();

        if (goHomeEvent.CanInteractable())
        {
            StartCoroutine(goHomeEvent.EventEnter());
        }
        else
        {
            Debug.Log("現在無法回家 (可能體力不足或天氣限制)");
        }*/
    }

    // === [修改] 當滑鼠懸浮在商店上 ===
    // 實作介面 IStoreController 的方法
    public void OnStoreHoverEnter(Store store, Transform targetPos)
    {
        if (store == null) return;

        // 1. 顯示面板
        if (infoPanel != null)
        {
            infoPanel.SetActive(true);

            // 2. [新增] 移動面板到指定位置
            if (targetPos != null)
            {
                infoPanel.transform.position = targetPos.position;
            }
        }

        // 3. 更新文字
        if (hoveredStoreNameText != null) hoveredStoreNameText.text = store.StoreName;
        if (hoveredStoreDescText != null) hoveredStoreDescText.text = store.StoreDescription;
    }

    // === [修改] 當滑鼠離開商店 ===
    public void OnStoreHoverExit()
    {
        ClearInfoText();

        // [新增] 離開時隱藏面板
        if (infoPanel != null)
        {
            infoPanel.SetActive(false);
        }
    }

    public void OnStoreClick(Store store)
    {
        ShopManager.Instance.OpenShop(store);
    }

    void ClearInfoText()
    {
        if (hoveredStoreNameText != null) hoveredStoreNameText.text = "";
        if (hoveredStoreDescText != null) hoveredStoreDescText.text = "";
    }

    // ... (保留原本的 ShowGameContent, UpdateLocationMap, GetLocationEnterDialogInfo, GetBgiSprit) ...

    public override IEnumerator OnEnterLocation()
    {
        SetBgm();
        yield return EventManager.Instance.TryExecuteStory(EventKey.ArriveNightMarket);
    }
    public override IEnumerator OnExitLocation()
    {
        yield break;
    }
    public override IEnumerator StayLocation()
    {
        SetBgm();
        Bgi.sprite = GetBgiSprit();
        yield return EventManager.Instance.TryExecuteStory(EventKey.StayNightMarket);
    }
    private void SetBgm()
    {
        DayTime dayTime = TimeFlowSystem.Instance.GetCurrentDayTime();
        if (dayTime == DayTime.Morning || dayTime == DayTime.Noon || dayTime == DayTime.Afternoon)
            AudioManager.Instance.SwichBgm("商店街", true, 1);
        else if (dayTime == DayTime.Night || dayTime == DayTime.Midnight)
            AudioManager.Instance.SwichBgm("商店街", true, 1);
    }

    public override Sprite GetBgiSprit(DayTime time = DayTime.Night, WeatherType weather = WeatherType.Sunny)
    {
        // 為了符合你的 Location 基底類別，這裡可能需要稍微調整參數預設值
        switch (weather)
        {
            case WeatherType.Sunny: return ImageManager.Instance.GetCgByName(sunnyBgiName);
            case WeatherType.Cloudy: return ImageManager.Instance.GetCgByName(cloudBgiName);
            case WeatherType.Rainy: return ImageManager.Instance.GetCgByName(RainBgiName);
            default: return ImageManager.Instance.GetCgByName(sunnyBgiName);
        }
    }

    public override string GetBgiName(DayTime time, WeatherType weather)
    {
        // 為了符合你的 Location 基底類別，這裡可能需要稍微調整參數預設值
        switch (weather)
        {
            case WeatherType.Sunny: return (sunnyBgiName);
            case WeatherType.Cloudy: return (cloudBgiName);
            case WeatherType.Rainy: return (RainBgiName);
            default: return (sunnyBgiName);
        }
    }
}