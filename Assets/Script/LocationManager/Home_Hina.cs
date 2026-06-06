using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[System.Serializable]
public class HinaState
{
    public string ConfigName; // 僅供開發者識別用 (例如："晴天上午")

    [Header("圖片設定")]
    public Sprite Hina_Img;
    public Sprite Hina_HoverImg;
    public RectTransform Hina_RectTransform;
    public Vector3 scale;
    public AnimationClip clip; // 你設定好的動畫片段
}

public class Home_Hina : MonoBehaviour
{
    public static Home_Hina Instance;

    [Header("房間霏那")]
    public Animator HomeHinaAnimator;
    public Image Hina_Img;
    public Image Hina_HoverImg;// 【新增】提示圖標設定
    public Button Button_Hina;// 【新增】提示圖標設定

    [Header("提示圖標設定")]
    public Image InteractHint;
    public Vector2 interactHintOffset = new Vector2(-20f, 20f); // 可以在 Inspector 自由調整的偏移量
    private Vector3[] hinaCorners = new Vector3[4]; // 用來存放四個角落座標的陣列

    [Header("光度設定")]
    public Color Morning_Sunny = Color.white;
    public Color AfterNoon_Sunny = Color.white;
    public Color Cloudy = Color.white;
    public Color Rain = Color.white;
    public Color NightLight = Color.white;
    public Color NightDark = Color.white;

    [Header("動畫替換設定")]
    [Tooltip("基礎 Animator Controller 中，被當作替換目標的 Animation Clip 名稱")]
    public string baseClipName = "BaseHinaClip";
    [Tooltip("基礎 Animator Controller 中，播放該 Clip 的 State 節點名稱")]
    public string baseStateName = "BaseHinaState";

    [Header("躺著")]
    public HinaState HinaSleep;
    [Header("坐著")]
    public HinaState HinaSit;
    [Header("上前")]
    public HinaState HinaFront;
    [Header("窗外")]
    public HinaState HinaStandOut;
    [Header("坐地")]
    public HinaState HinaSitFloor;
    [Header("站著")]
    public HinaState HinaStanding;

    // 【新增】用於動態替換動畫的控制器
    private AnimatorOverrideController overrideController;
    private Check Check = new Check();
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        GameController.Instance.OnDisplay_DayTimeChange += UpdateHomeHinaColor;
        GameController.Instance.OnDisplay_WeatherChange += UpdateHomeHinaColor;

        // 綁定滑鼠懸停事件
        BindHoverEvents();

        // 【新增】初始化 AnimatorOverrideController
        if (HomeHinaAnimator != null && HomeHinaAnimator.runtimeAnimatorController != null)
        {
            // 基於原本的 AnimatorController 建立一個 Override 版
            overrideController = new AnimatorOverrideController(HomeHinaAnimator.runtimeAnimatorController);
            // 將 Animator 的控制器替換為 Override 版
            HomeHinaAnimator.runtimeAnimatorController = overrideController;
        }
    }

    private void BindHoverEvents()
    {
        EventTrigger trigger = Hina_Img.gameObject.GetComponent<EventTrigger>();
        if (trigger == null) trigger = Hina_Img.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry entryEnter = new EventTrigger.Entry();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((data) =>
        {
            if (Home_HinaInfoPanel.Instance != null && Hina_Img.gameObject.activeSelf)
            {
                Home_HinaInfoPanel.Instance.ShowPanel();
            }
        });
        trigger.triggers.Add(entryEnter);

        EventTrigger.Entry entryExit = new EventTrigger.Entry();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((data) =>
        {
            if (Home_HinaInfoPanel.Instance != null)
            {
                Home_HinaInfoPanel.Instance.HidePanel();
            }
        });
        trigger.triggers.Add(entryExit);
    }

    // 省略 Switch 區塊... (維持你原本的寫法即可)
    public void ChangeState(HinaHomeState state)
    {
        switch (state)
        {
            case HinaHomeState.sleep:
                ChangeState(HinaSleep);
                break;
            case HinaHomeState.sit:
                ChangeState(HinaSit);
                break;
            case HinaHomeState.forward:
                ChangeState(HinaFront);
                break;
            case HinaHomeState.HinaStandOut:
                ChangeState(HinaStandOut);
                break;
            case HinaHomeState.HinaSitFloor:
                ChangeState(HinaSitFloor);
                break;
            case HinaHomeState.HinaStanding:
                ChangeState(HinaStanding);
                break;
            case HinaHomeState.NotHome:
                NotAtHome();
                break;
            default:
                NotAtHome();
                break;
        }
    }
    private void ChangeState(HinaState state)
    {
        Hina_Img.gameObject.SetActive(true);
        Hina_Img.sprite = state.Hina_Img;
        Hina_HoverImg.sprite = state.Hina_HoverImg;
        Hina_Img.rectTransform.position = state.Hina_RectTransform.position;
        Hina_Img.rectTransform.localScale = state.scale;

        
        // 動態替換並播放動畫
        if (overrideController != null && state.clip != null)
        {
            overrideController[baseClipName] = state.clip;
            if (HomeHinaAnimator.gameObject.activeInHierarchy)
                HomeHinaAnimator.Play(baseStateName, 0, 0f);
        }
        
        // 先設定好正確的大小與顏色
        Hina_Img.SetNativeSize();
        Hina_HoverImg.SetNativeSize();
        UpdateHomeHinaColor();

        // 【修改】將檢查提示顯示移到這裡 (確保圖片大小位置都更新好了)
        chackInteractHintShow();

        // 【新增】檢查完如果提示有打開，就更新它的位置
        UpdateInteractHintPosition();
    }

    public void UpdateHomeHinaColor()
    {
        // ... 維持原本的寫法 ...
        Color currentLight = Morning_Sunny;
        DayTime currentDatTime = TimeFlowSystem.Instance.GetCurrentDayTime();
        WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

        if (currentDatTime == DayTime.Morning || currentDatTime == DayTime.Noon)
        {
            if (currentWeather == WeatherType.Sunny)
                currentLight = Morning_Sunny;
            if (currentWeather == WeatherType.Rainy)
                currentLight = Rain;
            if (currentWeather == WeatherType.Cloudy)
                currentLight = Cloudy;
        }
        if (currentDatTime == DayTime.Afternoon)
        {
            if (currentWeather == WeatherType.Sunny)
                currentLight = AfterNoon_Sunny;
            if (currentWeather == WeatherType.Rainy)
                currentLight = Rain;
            if (currentWeather == WeatherType.Cloudy)
                currentLight = Cloudy;
        }
        if (currentDatTime == DayTime.Night)
        {
            if (Check.isNowSleepTime()) { currentLight = NightDark; }
            else currentLight = NightLight;
        }
        if (currentDatTime == DayTime.Midnight)
        {
            currentLight = NightDark;
        }

        Hina_Img.color = currentLight;
    }

    public void NotAtHome()
    {
        Hina_Img.gameObject.SetActive(false);
    }
    public void chackInteractHintShow()
    {
        InteractHint.gameObject.SetActive(false);

        // 如果霏那正在睡覺，通常不顯示一般對話提示 (維持你原本的邏輯)
        if (Hina.Instance.currentHomeState != HinaHomeState.sleep)
        {
            // 取得綁定在霏那身上的所有事件
            var hinaEvents = InteractableObjectManager.Instance.Obj_home_Hina.events;

            if (hinaEvents != null)
            {
                // 遍歷所有事件
                foreach (var evt in hinaEvents)
                {
                    // 如果該事件目前可以顯示在目錄上，且它本身是高亮事件 (或其子選項有高亮)
                    if (evt.CanOptionShow() && evt.isHighlightEvent)
                    {
                        InteractHint.gameObject.SetActive(true);
                        break; // 只要找到任何一個需要高亮的事件，就直接顯示提示並跳出迴圈
                    }
                }
            }
        }
    }
    // 【修改】計算並更新提示圖標的位置
    private void UpdateInteractHintPosition()
    {
        if (InteractHint == null || Hina_Img == null || !InteractHint.gameObject.activeSelf) return;

        // 1. 取得 Hina_Img 在世界座標中的四個角落 (0:左下, 1:左上, 2:右上, 3:右下)
        Hina_Img.rectTransform.GetWorldCorners(hinaCorners);
        Vector3 topLeftPosition = hinaCorners[1];

        // 2. 解決「飛太遠」的問題：
        // 將你輸入的 offset (局部像素) 乘上 UI 的整體縮放值 (lossyScale)，轉成真正的世界座標偏移量
        Vector3 scaledOffset = new Vector3(
            interactHintOffset.x * InteractHint.rectTransform.lossyScale.x,
            interactHintOffset.y * InteractHint.rectTransform.lossyScale.y,
            0f
        );

        // 3. 套用位置
        InteractHint.rectTransform.position = topLeftPosition + scaledOffset;
    }
}