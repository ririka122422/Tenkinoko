using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum GameTransitionType
{
    circleEnter,
    circleExit,
    clockEnter,
    clockExit,
    FadeIn,
    FadeOut
}

public enum GameTransitionBgiType
{
    Normal,
    ChangeColor
}

public class GameTransistion : MonoBehaviour
{
    public static GameTransistion Instance { get; private set; }

    [Header("【核心轉場動畫】 EnterExit")]
    [SerializeField] private Animator EnterExitAnimator;
    [SerializeField] private GameObject EnterExitRootCanvas;
    [SerializeField] private CanvasGroup EnterExitCanvasGroup;

    [Header("轉場動畫設定資料")]
    [SerializeField] private List<TransitionData> transitionList = new List<TransitionData>();
    [SerializeField] private string baseClipName = "BaseTransition"; // 必須與 Base Controller 裡的 Clip 名稱完全一致

    [System.Serializable]
    public struct TransitionData
    {
        public GameTransitionType Type;
        public AnimationClip Clip;
        [Tooltip("轉場動畫開始時，是否要阻擋玩家點擊？")]
        public bool isEnterBlockInteraction;
        [Tooltip("轉場動畫結束後，是否要保持阻擋玩家點擊？")]
        public bool isFinishBlockInteraction;
    }

    private AnimatorOverrideController overrideController;

    [System.Serializable]
    public struct DailyEventTransitionData
    {
        public DailyEventAnimationType Type;
        public AnimationClip Clip;
    }

    private AnimatorOverrideController dailyEventOverrideController;

    [Header("【背景】 轉場背景 (BGI) 雙控制器")]
    [SerializeField] private GameObject BgiRootCanvas; // 原本的 TransistionBgiAnimatorCanvas

    [Header("--- Normal 背景 ---")]
    [SerializeField] private CanvasGroup normalBgiCanvasGroup;
    [SerializeField] private Animator normalBgiAnimator;
    [Tooltip("Normal動畫在 Animator 裡的 State 名稱")]
    [SerializeField] private string normalBgiStateName = "NormalLoop";

    [Header("--- ChangeColor 背景 ---")]
    [SerializeField] private CanvasGroup changeColorBgiCanvasGroup;
    [SerializeField] private Animator changeColorBgiAnimator;
    [Tooltip("ChangeColor動畫在 Animator 裡的 State 名稱")]
    [SerializeField] private string changeColorBgiStateName = "ChangeColorLoop";

    [Header("--- 背景切換設定 ---")]
    [SerializeField, Tooltip("背景平滑過度需要的秒數")] private float bgiFadeDuration = 0.5f;

    private Coroutine bgiFadeCoroutine;

    [Header("【系統過場】 TimeFlowSystem")]
    public Animator TimeFlowAnimator;
    public GameObject TimeFlowAnimatorPanels;
    [SerializeField] TMP_Text TimePass;
    [SerializeField] Animator DailyEventAnimator;
    [SerializeField] Image DailyEventAnimationImage;//有傳入事件動畫名稱再顯示，預設None則隱藏
    [SerializeField] private List<DailyEventTransitionData> dailyEventTransitionList = new List<DailyEventTransitionData>();
    [SerializeField] private string dailyEventBaseClipName = "DailyEventAnimationBaseClip";
    [SerializeField] private string dailyEventStateName = "DailyEventAnimationBaseState";

    [Header("【系統過場】 WeatherManager")]
    public Animator PanelAnimator;
    [SerializeField] GameObject WeatherChangeAnimationPanel;
    [SerializeField] TextMeshProUGUI TMP_CurrentWeather;
    [SerializeField] TextMeshProUGUI TMP_PreviousWeather;
    [SerializeField] Image Image_CurrentWeather;
    [SerializeField] Image Image_PreviousWeather;
    [SerializeField] TextMeshProUGUI TMP_WeatherHint;
    [SerializeField] TextMeshProUGUI TMP_MoistureHint;

    [Header("【系統過場】 WeakDaysManager")]
    public Animator WeakDaysPanelAnimator;
    public GameObject WeakDaysPanel;
    [SerializeField] TextMeshProUGUI TMP_CurrentDate;
    [SerializeField] TextMeshProUGUI TMP_CurrentDayOfWeek;
    [SerializeField] TextMeshProUGUI TMP_WeakDaysHint;
    [SerializeField] TextMeshProUGUI TMP_PreviousRemainingDays;
    [SerializeField] TextMeshProUGUI TMP_CurrentRemainingDays;
    [SerializeField] Image Image_CurrentWeatherIcon;

    [Header("【系統過場】 LocationManager")]
    public Animator TransistionAnimator;
    [SerializeField] TMP_Text TargetLocation;
    public GameObject AnimatorCanvas;


    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        overrideController = new AnimatorOverrideController(EnterExitAnimator.runtimeAnimatorController);
        EnterExitAnimator.runtimeAnimatorController = overrideController;

        if (DailyEventAnimator != null)
        {
            dailyEventOverrideController = new AnimatorOverrideController(DailyEventAnimator.runtimeAnimatorController);
            DailyEventAnimator.runtimeAnimatorController = dailyEventOverrideController;
        }

        EnterExitRootCanvas.gameObject.SetActive(true);
        if (BgiRootCanvas != null) BgiRootCanvas.gameObject.SetActive(true);

        // 初始化背景透明度 (預設開啟 Normal)
        if (normalBgiCanvasGroup != null) normalBgiCanvasGroup.alpha = 1f;
        if (changeColorBgiCanvasGroup != null) changeColorBgiCanvasGroup.alpha = 0f;

        TimeFlowAnimatorPanels.gameObject.SetActive(false);
        WeatherChangeAnimationPanel.gameObject.SetActive(false);
        WeakDaysPanel.gameObject.SetActive(false);
        AnimatorCanvas.gameObject.SetActive(false);
    }

    // ==========================================
    // 核心轉場控制 (Core Transition)
    // ==========================================

    public IEnumerator PlayTransition(GameTransitionType type)
    {
        if (!TryGetTransitionData(type, out TransitionData data))
        {
            Debug.LogError($"找不到 {type} 對應的轉場設定！請檢查 Inspector 設定。");
            yield break;
        }

        if (data.Clip == null)
        {
            Debug.LogError($"{type} 的動畫片段 (Clip) 沒有設定！");
            yield break;
        }

        EnterExitCanvasGroup.blocksRaycasts = data.isEnterBlockInteraction;
        overrideController[baseClipName] = data.Clip;
        EnterExitAnimator.Play("EmptTransition", 0, 0f);
        yield return new WaitForSeconds(data.Clip.length);
        EnterExitCanvasGroup.blocksRaycasts = data.isFinishBlockInteraction;
    }

    private bool TryGetTransitionData(GameTransitionType type, out TransitionData transitionData)
    {
        foreach (var data in transitionList)
        {
            if (data.Type == type)
            {
                transitionData = data;
                return true;
            }
        }
        transitionData = default;
        return false;
    }

    // ==========================================
    // 轉場背景切換 (含平滑過度與動畫重置)
    // ==========================================

    public void SetBgiType(GameTransitionBgiType bgiType)
    {
        if (bgiFadeCoroutine != null)
        {
            StopCoroutine(bgiFadeCoroutine);
        }
        bgiFadeCoroutine = StartCoroutine(FadeBgiRoutine(bgiType));
    }

    private IEnumerator FadeBgiRoutine(GameTransitionBgiType bgiType)
    {
        bool isNormal = (bgiType == GameTransitionBgiType.Normal);

        // [關鍵] 觸發切換時，讓目標背景的 Animator 強制從時間 0 開始播放
        if (isNormal && normalBgiAnimator != null)
        {
            normalBgiAnimator.Play(normalBgiStateName, 0, 0f);
        }
        else if (!isNormal && changeColorBgiAnimator != null)
        {
            changeColorBgiAnimator.Play(changeColorBgiStateName, 0, 0f);
        }

        float t = 0;
        float startNormalAlpha = normalBgiCanvasGroup != null ? normalBgiCanvasGroup.alpha : 0;
        float targetNormalAlpha = isNormal ? 1f : 0f;

        float startColorAlpha = changeColorBgiCanvasGroup != null ? changeColorBgiCanvasGroup.alpha : 0;
        float targetColorAlpha = isNormal ? 0f : 1f;

        // 平滑漸變 Alpha 值
        while (t < bgiFadeDuration)
        {
            t += Time.deltaTime;
            float normalizedTime = t / bgiFadeDuration;

            if (normalBgiCanvasGroup != null)
                normalBgiCanvasGroup.alpha = Mathf.Lerp(startNormalAlpha, targetNormalAlpha, normalizedTime);

            if (changeColorBgiCanvasGroup != null)
                changeColorBgiCanvasGroup.alpha = Mathf.Lerp(startColorAlpha, targetColorAlpha, normalizedTime);

            yield return null;
        }

        // 確保最終數值準確
        if (normalBgiCanvasGroup != null) normalBgiCanvasGroup.alpha = targetNormalAlpha;
        if (changeColorBgiCanvasGroup != null) changeColorBgiCanvasGroup.alpha = targetColorAlpha;
    }

    // ==========================================
    // TimeFlowSystem 相關過場
    // ==========================================

    public IEnumerator TimeChangeFadeIn()
    {
        TimeFlowAnimatorPanels.SetActive(true);
        TimeFlowAnimator.SetBool("FadeIn", true);
        yield return new WaitForSeconds(1.5f);
    }

    public IEnumerator TimeChangeFadeOut()
    {
        TimeFlowAnimator.SetBool("FadeIn", false);
        yield return new WaitForSeconds(1f);
        TimeFlowAnimatorPanels.SetActive(false);
    }

    public void UpdateTimeChangeAnimationUi(string dailyEventName, int startTime, int endTime, DailyEventAnimationType dailyEventAnimationType = DailyEventAnimationType.None)
    {
        TimePass.text = $"{dailyEventName}\n從{startTime}點 到{endTime}點";

        if (dailyEventAnimationType == DailyEventAnimationType.None
            || dailyEventOverrideController == null
            || !TryGetDailyEventTransitionData(dailyEventAnimationType, out DailyEventTransitionData eventData))
        {
            DailyEventAnimationImage.gameObject.SetActive(false);
            return;
        }

        DailyEventAnimationImage.gameObject.SetActive(true);
        dailyEventOverrideController[dailyEventBaseClipName] = eventData.Clip;
        DailyEventAnimator.Play(dailyEventStateName, 0, 0f);
    }

    private bool TryGetDailyEventTransitionData(DailyEventAnimationType type, out DailyEventTransitionData data)
    {
        foreach (var item in dailyEventTransitionList)
        {
            if (item.Type == type)
            {
                data = item;
                return true;
            }
        }
        data = default;
        return false;
    }

    // ==========================================
    // WeatherManager 相關過場
    // ==========================================

    public IEnumerator DisplayEnterOnWeatherChange()
    {
        WeatherType CurrentWeather = WeatherManager.Instance.CurrentWeather;
        WeatherType PreviousWeather = WeatherManager.Instance.PreviousWeather;

        if (CurrentWeather != PreviousWeather)
        {
            WeatherChangeAnimationPanel.SetActive(true);
            UpdateWeatherPanelText();
            PanelAnimator.SetBool("Show", true);
            yield return new WaitForSeconds(3f);
        }
    }

    public IEnumerator DisplayExitOnWeatherChange()
    {
        WeatherType CurrentWeather = WeatherManager.Instance.CurrentWeather;
        WeatherType PreviousWeather = WeatherManager.Instance.PreviousWeather;

        if (CurrentWeather != PreviousWeather)
        {
            PanelAnimator.SetBool("Show", false);
            yield return new WaitForSeconds(1f);
            WeatherChangeAnimationPanel.SetActive(false);
        }
    }

    public void UpdateWeatherPanelText()
    {
        WeatherType CurrentWeather = WeatherManager.Instance.CurrentWeather;
        WeatherType PreviousWeather = WeatherManager.Instance.PreviousWeather;

        TMP_CurrentWeather.text = CurrentWeather.ToString();
        TMP_PreviousWeather.text = PreviousWeather.ToString();
        Image_CurrentWeather.sprite = ImageManager.Instance.GetWeatherIcon(CurrentWeather);
        Image_PreviousWeather.sprite = ImageManager.Instance.GetWeatherIcon(PreviousWeather);
        TMP_WeatherHint.text = "天氣改變了";
        if (CurrentWeather == WeatherType.Sunny)
        {
            TMP_MoistureHint.text = "含水值開始下降";
        }
        else if (CurrentWeather == WeatherType.Cloudy)
        {
            TMP_MoistureHint.text = "含水值變動停止";
        }
        else if (CurrentWeather == WeatherType.Rainy)
        {
            TMP_MoistureHint.text = "含水值開始上升";
        }
    }

    // ==========================================
    // WeakDaysManager 相關過場
    // ==========================================

    public IEnumerator DisplayEnterOnDateChange()
    {
        UpdateWeakDaysPanelText();
        WeakDaysPanel.SetActive(true);
        WeakDaysPanelAnimator.SetBool("Show", true);
        yield return new WaitForSeconds(4f);
    }

    public IEnumerator DisplayExitOnDateChange()
    {
        WeakDaysPanelAnimator.SetBool("Show", false);
        yield return new WaitForSeconds(1f);
        WeakDaysPanel.SetActive(false);
    }

    public void UpdateWeakDaysPanelText()
    {
        WeakDaysManager weakDaysManager = WeakDaysManager.Instance;
        WeatherType weatherType = WeatherManager.Instance.CurrentWeather;

        TMP_CurrentDate.text = $"{weakDaysManager.CurrentDate:MM/dd}";
        TMP_CurrentDayOfWeek.text = $"{weakDaysManager.GetTodayString()}";
        Image_CurrentWeatherIcon.sprite = ImageManager.Instance.GetWeatherIcon(weatherType);

        TMP_CurrentRemainingDays.text = $"{weakDaysManager.TotalDaysPlayed}";
        TMP_PreviousRemainingDays.text = $"{weakDaysManager.TotalDaysPlayed - 1}";
        TMP_WeakDaysHint.text = "第   天";
    }

    // ==========================================
    // LocationManager 相關過場
    // ==========================================

    public IEnumerator PlayLocationTransistionEnter()
    {
        AnimatorCanvas.SetActive(true);
        TransistionAnimator.SetBool("Enter", true);
        yield return new WaitForSeconds(2);
    }

    public IEnumerator PlayLocationTransistionExit()
    {
        TransistionAnimator.SetBool("Enter", false);
        yield return new WaitForSeconds(1);
        AnimatorCanvas.SetActive(false);
    }

    public void UpdateLocationAnimationUi(string targetLocation, int PassTime)
    {
        targetLocation = LocationManager.Instance.GetLocationName(targetLocation);
        string costTime = PassTime <= 0 ? "" : $"移動花了{PassTime}小時";
        TargetLocation.text = $"{targetLocation}\n{costTime}";
    }
}



public enum DailyEventAnimationType
{
    None,
    Hina_Angry,
    Hina_Cake,
    Hina_Celebrate,
    Hina_Cheer,
    Hina_Cool,
    Hina_Cry,
    Hina_Dance,
    Hina_Die,
    Hina_Dizzy,
    Hina_Drive,
    Hina_Drink,
    Hina_Eat,
    Hina_Game,
    Hina_Good,
    Hina_Heart,
    Hina_Hi,
    Hina_Idle,
    Hina_Laugh,
    Hina_Loading,
    Hina_LookForwardTo,
    Hina_Money,
    Hina_Nervous,
    Hina_NotGood,
    Hina_PatHead,
    Hina_Question,
    Hina_Shock,
    Hina_Shy,
    Hina_Sleep,
    Hina_Surprise,
    Hina_Sweat,
    HinaLove
}
