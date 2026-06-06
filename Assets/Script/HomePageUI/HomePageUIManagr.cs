using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HomePageUIManagr : MonoBehaviour
{
    public static HomePageUIManagr Instance { get; private set; }

    [Header("外部組件")]
    public DialogImageSO dialogImageSO;

    [Header("面板動畫")]
    public GameObject HomePageUI;
    public Animator HomePageUIAnimator;

    [Header("主畫面 UI")]
    [SerializeField] TMP_Text player_Money;
    [SerializeField] TMP_Text player_SP;
    [SerializeField] TMP_Text player_CP;

    [SerializeField] TMP_Text DayTime;
    [SerializeField] TMP_Text CurrentDate;
    [SerializeField] TMP_Text TotalDaysPlayed;
    [SerializeField] TMP_Text TodayWeatther;
    [SerializeField] Image WeatherIcon;

    [Header("含水量 UI")]
    [SerializeField] GameObject MoistureRootPanel;  
    [SerializeField] Slider Slider_Moisture;        // 新增：含水量滑桿
    [SerializeField] TMP_Text TMP_MoistureValue;    // 新增：含水量文字 (選用，例如顯示 1500/2000)
    [SerializeField] TMP_Text TMP_State;    

    [Header("按鈕 右上")]
    [SerializeField] Button Button_OpenSettingPanel;

    [Header("數值變動動畫")]
    [SerializeField] Animator Animator_Money;
    [SerializeField] TMP_Text Text_MoneyAnim; // === [新增] 動畫裡的加錢文字 ===

    [SerializeField] Animator Animator_SP;
    [SerializeField] TMP_Text Text_SPAnim;    // === [新增] 動畫裡的加 SP 文字 ===

    [SerializeField] Animator Animator_Moisture;
    [SerializeField] TMP_Text Text_MoistureAnim;    // === [新增] 動畫裡的加 SP 文字 ===

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        HomePageUI.SetActive(false);
    }

    private void Start()
    {
        Button_OpenSettingPanel.BindAudio();
        Button_OpenSettingPanel.onClick.AddListener(SettingPanelManager.Instance.ShowSettingPanel);

        GameController.Instance.OnDisplay_WeatherChange += UpdateHomePageUI;
        GameController.Instance.OnDisplay_DayTimeChange += UpdateHomePageUI;
        GameController.Instance.OnDisplay_DateChange += UpdateHomePageUI;

        // 綁定新的含水量事件
        WeatherManager.Instance.OnMoistureChanged += OnMoistureAdded;
        if (Player.Instance != null)
        {
            Player.Instance.OnAddPlayerMoney += OnPlayerMoneyAdded;
            Player.Instance.OnAddPlayerSP += OnPlayerSPAdded;
        }
    }

    private void OnDestroy()
    {
        GameController.Instance.OnDisplay_WeatherChange -= UpdateHomePageUI;
        GameController.Instance.OnDisplay_DayTimeChange -= UpdateHomePageUI;
        GameController.Instance.OnDisplay_DateChange -= UpdateHomePageUI;
        WeatherManager.Instance.OnMoistureChanged -= OnMoistureAdded;
        Player.Instance.OnAddPlayerMoney -= OnPlayerMoneyAdded;
        Player.Instance.OnAddPlayerSP -= OnPlayerSPAdded;
    }

    // === [新增] 含水量 UI 更新 ===
    private void UpdateMoistureUI()
    {
        int MaxMoisture = WeatherManager.Instance.MaxMoisture;
        int MoistureContent = WeatherManager.Instance.MoistureContent;
        if (Slider_Moisture != null)
        {
            Slider_Moisture.maxValue = WeatherManager.Instance.MaxMoisture;
            Slider_Moisture.value = WeatherManager.Instance.MoistureContent;
        }
        string weatherDiscrip = WeatherManager.Instance.GetCurentWeatherStateDiscrip();
        if (TMP_MoistureValue != null)
        {
            TMP_MoistureValue.text = $"含水值：{MoistureContent} / {MaxMoisture}";
            TMP_State.text = $"天氣：{weatherDiscrip}";
        }
    }
    public void UpdateHomePageUI()
    {
        UpdateDateAndWeatherUI();
        UpdatePlayerParameterUI();

        if (Hina.Instance.CurrentLocation == LocationType.Home)
            MoistureRootPanel.gameObject.SetActive(true);
        else
            MoistureRootPanel.gameObject.SetActive(false);

        UpdateMoistureUI();
    }

    // ... (EnterHomePageUI, ExitHomePageUI, Show/Hide ParameterPanel 保持不變) ...
    public IEnumerator EnterHomePageUI()
    {
        UpdateHomePageUI();
        HomePageUI.SetActive(true);
        HomePageUIAnimator.SetBool("Show", true);
        yield return new WaitForSeconds(1f);
    }
    public IEnumerator ExitHomePageUI()
    {
        HomePageUIAnimator.SetBool("Show", false);
        yield return new WaitForSeconds(1f);
    }
    public void ShowParameterPanel()
    {
        HomePageUI.SetActive(true);
    }
    public void HideParameterPanel()
    {
        HomePageUI.SetActive(false);
    }


    // === 接收事件後要執行的邏輯 ===
    private void OnPlayerMoneyAdded(int addedValue)
    {
        if (Animator_Money != null)
        {
            // 1. 在播放動畫前，先把傳過來的數字更新到文字上
            if (Text_MoneyAnim != null)
            {
                if(addedValue >= 0)
                    Text_MoneyAnim.text = $"+{addedValue}";
                else
                    Text_MoneyAnim.text = $"{addedValue}";
            }

            // 2. 更新完文字後，立刻強制從第 0 幀播放動畫
            Animator_Money.Play("ShowAnimation", -1, 0f);
        }
        UpdatePlayerParameterUI();
    }

    private void OnPlayerSPAdded(int addedValue)
    {
        if (Animator_SP != null)
        {
            // 1. 在播放動畫前，更新 SP 增加的文字
            if (Text_SPAnim != null)
            {
                if (addedValue >= 0)
                    Text_SPAnim.text = $"+{addedValue}";
                else
                    Text_SPAnim.text = $"{addedValue}";
            }

            // 2. 更新完文字後，播放動畫
            Animator_SP.Play("ShowAnimation", -1, 0f);
        }
        UpdatePlayerParameterUI();
    }
    private void OnMoistureAdded(int addedValue)
    {
        if (Animator_Moisture != null)
        {
            // 1. 在播放動畫前，更新 SP 增加的文字
            if (Text_MoistureAnim != null)
            {
                if (addedValue >= 0)
                    Text_MoistureAnim.text = $"+{addedValue}";
                else
                    Text_MoistureAnim.text = $"{addedValue}";
            }

            // 2. 更新完文字後，播放動畫
            Animator_Moisture.Play("ShowAnimation", -1, 0f);
        }
        UpdateMoistureUI();
    }

    public void UpdateDateAndWeatherUI()
    {
        CurrentDate.text = $"{WeakDaysManager.Instance.GetDateString()}";
        TotalDaysPlayed.text = $"第{WeakDaysManager.Instance.TotalDaysPlayed}天";
        /*
        DayTime CurrentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        DayTime.text = CurrentDayTime.ToString();
        Icon_DayTime.sprite = ImageManager.Instance.GetDayTimeIcon(CurrentDayTime);
        */
        DayTime CurrentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        int CurrentClockHour = TimeFlowSystem.Instance.CurrentClockHour;
        DayTime.text = $"{getTimeName(CurrentDayTime)} {CurrentClockHour}點";

        WeatherType currenWeather = WeatherManager.Instance.CurrentWeather;
        TodayWeatther.text = $"{currenWeather.ToString()}";
        WeatherIcon.sprite = ImageManager.Instance.GetWeatherIcon(currenWeather); ;
    }
    private string getTimeName(DayTime dayTime)
    {
        switch (dayTime)
        {
            case global::DayTime.Morning:
                return "早上";
            case global::DayTime.Noon:
                return "中午";
            case global::DayTime.Afternoon:
                return "下午";
            case global::DayTime.Night:
                return "晚上";
            case global::DayTime.Midnight:
                return "深夜";
            default:
                return "???";
        }
    }
    public void UpdatePlayerParameterUI()
    {
        player_Money.text = $"{Player.Instance.Money}";
        player_SP.text = $"{Player.Instance.SP}/{Player.Instance.MaxSP}";
        player_CP.text = $"{Player.Instance.CP}";
    }
}