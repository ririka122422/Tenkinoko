using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// === 商店街 ===
public class LE_ShoppingStreet : Location, IStoreController
{
    public static LE_ShoppingStreet Instance;

    string sunnyBgiName = "BGI_ShopingStreet";
    string cloudBgiName = "BGI_ShopingStreet";
    string RainBgiName = "BGI_ShopingStreet";

    [SerializeField] Image Bgi;

    [Header("外部引用")]
    [SerializeField] ConfirmationPopup confirmPopup; 

    [Header("右側資訊面板 UI")]
    public TextMeshProUGUI hoveredStoreNameText;
    public TextMeshProUGUI hoveredStoreDescText;
    public GameObject infoPanel;

    [Header("功能按鈕")]
    [SerializeField] Button Button_GoHome;

    [Header("商店資料")]
    public Store DrinkStore;
    public Store Bar;
    public Store ACG_Store;
    public Store SuperMarket;
    public Store ClothStore;

    [Header("商店按鈕 (請掛上 UI 物件)")]
    [SerializeField] GameObject BtnObj_DrinkStore;
    [SerializeField] GameObject BtnObj_Bar;
    [SerializeField] GameObject BtnObj_ACG_Store;
    [SerializeField] GameObject BtnObj_SuperMarket;
    [SerializeField] GameObject BtnObj_ClothStore;

    // === [新增] 對應的資訊面板位置 (請在 Inspector 拉入空的 GameObject Transform) ===
    [Header("資訊面板顯示位置")]
    [SerializeField] Transform Pos_DrinkStore;
    [SerializeField] Transform Pos_Bar;
    [SerializeField] Transform Pos_ACG_Store;
    [SerializeField] Transform Pos_SuperMarket;
    [SerializeField] Transform Pos_ClothStore;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    protected override void initilize()
    {
        // [修改] 初始化時，把對應的 Transform 也傳進去
        SetupStoreButton(BtnObj_DrinkStore, DrinkStore, Pos_DrinkStore);
        SetupStoreButton(BtnObj_Bar, Bar, Pos_Bar);
        SetupStoreButton(BtnObj_ACG_Store, ACG_Store, Pos_ACG_Store);
        SetupStoreButton(BtnObj_SuperMarket, SuperMarket, Pos_SuperMarket);
        SetupStoreButton(BtnObj_ClothStore, ClothStore, Pos_ClothStore);

        // 預設清空並隱藏
        ClearInfoText();
        Button_GoHome.onClick.AddListener(OnGoHomeClicked);
    }

    // [修改] 增加 Transform 參數
    void SetupStoreButton(GameObject btnObj, Store data, Transform targetPos)
    {
        if (btnObj == null) return;

        StoreTrigger trigger = btnObj.GetComponent<StoreTrigger>();
        if (trigger == null) trigger = btnObj.AddComponent<StoreTrigger>();

        // 傳入位置
        trigger.Init(this, data, targetPos);
    }

    void OnGoHomeClicked()
    {
        StartCoroutine(goHome());
    }

    IEnumerator goHome()
    {
        yield return GameController.Instance.PlayDynamicDialog(
                    $"從商店街回家",
                    new DynamicDialogLine("OS", "要回家了嗎?")
                );
        List<DailyEvent> subTopics = new List<DailyEvent>
        {
            new TpToHome(),
            new Cancel()
        };
        GameController.Instance.ShowDailyEventSelectPanel(name ,subTopics);
    }

    // === [修改] 當滑鼠懸浮在商店上 ===
    // 實作介面 IStoreController 的方法 (記得介面也要改)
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
                // 使用 transform.position (世界座標) 確保對齊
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
        if (store == ClothStore)
        {
            ShopManager.Instance.OpenShop(store);
            confirmPopup.Show(
                "【換裝 DLC 尚未安裝】\n\n換裝系統目前尚未開放，\n無法前往服裝店。",
                onConfirm: () => ShopManager.Instance.CloseShop(),
                onCancel: () => ShowDemoNotAvailable(),
                confirmText: "關閉",
                cancelText: "前往購買"
            );
            return;
        }

        if (store == ACG_Store)
        {
            ShopManager.Instance.OpenShop(store);
            confirmPopup.Show(
                "【安麗美特送禮系統 DLC 尚未安裝】\n\n送禮系統目前尚未開放，\n無法前往 ACG 店。",
                onConfirm: () => ShopManager.Instance.CloseShop(),
                onCancel: () => ShowDemoNotAvailable(),
                confirmText: "關閉",
                cancelText: "前往購買"
            );
            return;
        }

        if (store == Bar)
        {
            if (Kaoru.Instance.Favorability < 60)
            {
                StartBarWarningSequence();
                return;
            }
        }

        ShopManager.Instance.OpenShop(store);
    }

    void ShowDemoNotAvailable()
    {
        ShopManager.Instance.CloseShop();
        confirmPopup.Show(
            "【體驗版不開放】\n\n此功能於完整版才能使用，\n敬請期待！",
            onConfirm: null,
            showCancelButton: false
        );
    }

    // === [新增] 三階段警告流程 ===
    public void StartBarWarningSequence()
    {
        // 第一階段
        confirmPopup.Show(
            "這裡不是你該去的地方，你確定要去嗎?",
            () => {
                // 按下確定後，進入第二階段
                ShowSecondWarning();
            },
            () => {
                // 按下取消，什麼都不做 (下次點擊會從第一階段重新開始)
                Debug.Log("玩家放棄了進入 Bar");
            }
        );
    }

    void ShowSecondWarning()
    {
        // 第二階段 (使用 Rich Text 變紅字)
        confirmPopup.Show(
            "這裡不是你該去的地方，<color=red>你真的確定要去嗎?</color>",
            () => {
                // 按下確定後，進入第三階段
                ShowThirdWarning();
            },
            () => {
                Debug.Log("玩家在第二階段放棄了");
            }
        );
    }

    void ShowThirdWarning()
    {
        // 第三階段
        confirmPopup.Show(
            "你真的真的要去嗎?\n<size=80%>提示：將無法反悔。</size>",
            () => {
                // 三次都確認了，播放劇情
                PlayBarEvent();
            },
            () => {
                Debug.Log("玩家在最後關頭放棄了");
            }
        );
    }

    void PlayBarEvent()
    {
        Debug.Log("=== 觸發 Bar 特殊劇情 ===");
        StartCoroutine(EndingManager.Instance.TriggerEndingCoroutine(EndingType.MeetKaoruTooFast));
    }

    void ClearInfoText()
    {
        if (hoveredStoreNameText != null) hoveredStoreNameText.text = "";
        if (hoveredStoreDescText != null) hoveredStoreDescText.text = "";
    }

    // ... (ShowGameContent, UpdateLocationMap, GetLocationEnterDialogInfo, GetBgiSprit 保持不變) ...



    public override IEnumerator OnEnterLocation()
    {
        SetBgm();
        AudioManager.Instance.SwichBgm("商店街", true, 1);
        yield return EventManager.Instance.TryExecuteStory(EventKey.ArriveShopping);
        //yield return GameController.Instance.PlayScenario("事件：去商店街");
    }
    public override IEnumerator OnExitLocation()
    {
        ShopManager.Instance.CloseShop();
        SetMapInteractable(false);
        yield break;
    }
    public override IEnumerator StayLocation()
    {
        yield return EventManager.Instance.TryExecuteStory(EventKey.StayShopping);
    }

    public override void UpdateLocation()
    {
        SetBgm();
        Bgi.sprite = GetBgiSprit(DayTime.Noon, WeatherType.Sunny);
    }

    private void SetBgm()
    {
        DayTime dayTime = TimeFlowSystem.Instance.GetCurrentDayTime();
        if (dayTime == DayTime.Morning || dayTime == DayTime.Noon || dayTime == DayTime.Afternoon)
            AudioManager.Instance.SwichBgm("商店街", true, 1);
        else if (dayTime == DayTime.Night || dayTime == DayTime.Midnight)
            AudioManager.Instance.SwichBgm("商店街", true, 1);

        if (WeatherManager.Instance.CurrentWeather == WeatherType.Rainy || WeatherManager.Instance.CurrentWeather == WeatherType.Typhoon)
            AudioManager.Instance.SwitchEnvironment("Evm_Rain_OutSide");
        else
            AudioManager.Instance.PauseBGM();
    }

    public override Sprite GetBgiSprit(DayTime time, WeatherType weather)
    {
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
        switch (weather)
        {
            case WeatherType.Sunny: return (sunnyBgiName);
            case WeatherType.Cloudy: return (cloudBgiName);
            case WeatherType.Rainy: return (RainBgiName);
            default: return (sunnyBgiName);
        }
    }
}
