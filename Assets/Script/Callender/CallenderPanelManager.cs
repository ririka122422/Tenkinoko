using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;

public class CallenderPanelManager : MonoBehaviour
{
    public static CallenderPanelManager Instance;

    [Header("Main Components")]
    public GameObject CallenderPanel;
    [SerializeField] Button HidePanelButton;

    [Header("UI References")]
    public GameObject DatePanelPrefab;
    public List<Transform> DatePanelTransforms;
    public List<Callender_DatePanel> callender_DatePanels = new List<Callender_DatePanel>();

    [SerializeField] Button NextMonthBtn;
    [SerializeField] Button LastMonthBtn;
    [SerializeField] TMP_Text CurrentMonthTitle;

    [Header("Background Sprites")]
    // 請依照新的邏輯重新拖入圖片
    public Sprite BgSprite_Today;     // 今天 (黃色)
    public Sprite BgSprite_Past;      // 過去 (深藍色)
    public Sprite BgSprite_Forecast;  // 未來七天 (淺藍色)
    public Sprite BgSprite_Normal;    // 其餘未來 (白色)

    [Header("Weather Icon Settings")]
    [Range(0f, 1f)] public float Alpha_Weather_Active = 1.0f;
    [Range(0f, 1f)] public float Alpha_Weather_Forecast = 1.0f; // 建議預報也可以清楚一點
    [Range(0f, 1f)] public float Alpha_Weather_Past = 0.5f;

    private int viewingYear;
    private int viewingMonth;

    // 天氣圖示常數
    private const string ICON_SUNNY = "Icon_Weather_Sunny";
    private const string ICON_CLOUD = "Icon_Weather_Cloud";
    private const string ICON_RAIN = "Icon_Weather_Rain";
    private const string ICON_TYPHOON = "Icon_Weather_Typhon";
    private const string ICON_DEFAULT = "Icon_Weather_DefultIcon";

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void Initilize()
    {
        CallenderPanel.SetActive(true);

        NextMonthBtn.onClick.AddListener(OnNextMonthClick);
        LastMonthBtn.onClick.AddListener(OnLastMonthClick);
        HidePanelButton.onClick.AddListener(OnClickHideButton);

        GeneratePanels();

        if (WeakDaysManager.Instance != null)
        {
            viewingYear = WeakDaysManager.Instance.Year;
            viewingMonth = WeakDaysManager.Instance.StartMonth;
        }
        else
        {
            viewingYear = 2026;
            viewingMonth = 1; // 測試用預設值
        }

        //RefreshCalendar();
        CallenderPanel.SetActive(false);
    }
    public void ShowCallender()
    {
        // --- 新增這段邏輯 ---
        // 每次打開時，將查看的年份與月份重置為「當前遊戲時間」
        if (WeakDaysManager.Instance != null)
        {
            viewingYear = WeakDaysManager.Instance.CurrentDate.Year;
            viewingMonth = WeakDaysManager.Instance.CurrentDate.Month;
        }

        CallenderPanel.SetActive(true);
        //RefreshCalendar();
    }
    public void OnClickHideButton()
    {
        ClosePanel();
    }
    public void ClosePanel()
    {
        CallenderPanel.SetActive(false);
    }

    private void GeneratePanels()
    {
        callender_DatePanels.Clear();
        int count = Mathf.Min(DatePanelTransforms.Count, 42);

        for (int i = 0; i < count; i++)
        {
            if (DatePanelTransforms[i].childCount > 0)
            {
                var existingPanel = DatePanelTransforms[i].GetComponentInChildren<Callender_DatePanel>();
                if (existingPanel != null) callender_DatePanels.Add(existingPanel);
                continue;
            }

            GameObject obj = Instantiate(DatePanelPrefab, DatePanelTransforms[i]);
            Callender_DatePanel panel = obj.GetComponent<Callender_DatePanel>();
            if (panel != null)
            {
                callender_DatePanels.Add(panel);
            }
        }
    }

    private void OnNextMonthClick()
    {
        viewingMonth++;
        if (viewingMonth > 12)
        {
            viewingMonth = 1;
            viewingYear++;
        }
        //RefreshCalendar();
    }

    private void OnLastMonthClick()
    {
        viewingMonth--;
        if (viewingMonth < 1)
        {
            viewingMonth = 12;
            viewingYear--;
        }
        //RefreshCalendar();
    }
    /*
    public void RefreshCalendar()
    {
        if (CurrentMonthTitle != null)
            CurrentMonthTitle.text = $"{viewingYear} 年 {viewingMonth} 月";

        DateTime firstDayOfViewMonth = new DateTime(viewingYear, viewingMonth, 1);
        int dayOfWeekOffset = (int)firstDayOfViewMonth.DayOfWeek;
        DateTime gridStartDate = firstDayOfViewMonth.AddDays(-dayOfWeekOffset);

        DateTime gameCurrentDate = WeakDaysManager.Instance != null ? WeakDaysManager.Instance.CurrentDate : DateTime.Now;
        //List<WeatherType> forecastList = WeatherManager.Instance != null ? WeatherManager.Instance.WeekWeather.ToList() : new List<WeatherType>();

        for (int i = 0; i < callender_DatePanels.Count; i++)
        {
            DateTime cellDate = gridStartDate.AddDays(i);
            TimeSpan diff = cellDate - gameCurrentDate;
            int diffDays = diff.Days;

            bool isViewingMonth = (cellDate.Month == viewingMonth);

            // --- 邏輯核心修改 ---

            // 預設變數
            Sprite targetSprite = BgSprite_Normal; // 預設白色
            bool isVisible = true;                 // 預設顯示

            if (!isViewingMonth)
            {
                // 1. 其他月份 -> 不顯示 (隱藏內容但保留佔位)
                isVisible = false;
            }
            else
            {
                // 當前月份
                isVisible = true;

                if (diffDays == 0)
                {
                    // 2. 今天 -> 黃色
                    targetSprite = BgSprite_Today;
                }
                else if (diffDays < 0)
                {
                    // 3. 已發生 -> 深藍色
                    targetSprite = BgSprite_Past;
                }
                else if (diffDays > 0 && diffDays <= 7)
                {
                    // 4. 未來七天預測 -> 淺藍色
                    targetSprite = BgSprite_Forecast;
                }
                else
                {
                    // 5. 其餘未來 -> 白色
                    targetSprite = BgSprite_Normal;
                }
            }

            // --- 天氣圖示邏輯 (如果面板不顯示，天氣也不需要計算) ---
            Sprite weatherSprite = null;
            float weatherAlpha = 0f;

            if (isVisible)
            {
                if (diffDays < 0) // 過去
                {
                    weatherSprite = GetWeatherSprite(ICON_DEFAULT); // 或顯示當時天氣
                    weatherAlpha = Alpha_Weather_Past;
                }
                else if (diffDays == 0) // 今天
                {
                    string iconName = WeatherManager.Instance != null ? GetIconNameByWeatherType(WeatherManager.Instance.CurrentWeather) : ICON_DEFAULT;
                    weatherSprite = GetWeatherSprite(iconName);
                    weatherAlpha = Alpha_Weather_Active;
                }
                else if (diffDays > 0 && diffDays <= 7) // 未來七天
                {
                    if (diffDays - 1 < forecastList.Count)
                    {
                        string iconName = GetIconNameByWeatherType(forecastList[diffDays - 1]);
                        weatherSprite = GetWeatherSprite(iconName);
                        weatherAlpha = Alpha_Weather_Forecast;
                    }
                }
                // 超過七天的天氣 -> 不顯示 (null)
            }

            // --- 設定面板 ---
            callender_DatePanels[i].SetUpPanel(
                cellDate.Day.ToString(),
                weatherSprite,
                weatherAlpha,
                targetSprite,
                isVisible // 傳入是否顯示的標記
            );
        }
    }
    */
    private Sprite GetWeatherSprite(string iconName)
    {
        if (ImageManager.Instance != null)
            return ImageManager.Instance.GetIconByName(iconName);
        return null;
    }

    private string GetIconNameByWeatherType(WeatherType type)
    {
        switch (type)
        {
            case WeatherType.Sunny: return ICON_SUNNY;
            case WeatherType.Cloudy: return ICON_CLOUD;
            case WeatherType.Rainy: return ICON_RAIN;
            case WeatherType.Typhoon: return ICON_TYPHOON;
            default: return ICON_DEFAULT;
        }
    }
}