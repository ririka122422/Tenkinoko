using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class WeakDaysManager : MonoBehaviour
{
    public static WeakDaysManager Instance;

    [Header("遊戲日期設定")]
    public int StartMonth = 4;
    public int StartDay = 29;
    public int EndMonth = 7;
    public int EndDay = 5;
    public int Year = 2026;

    [Header("目前日期")]
    public DateTime CurrentDate;

    [Header("星期幾")]
    public Days DayOfWeek => (Days)(((int)CurrentDate.DayOfWeek + 6) % 7);

    [Header("度日類型")]
    public DayType TodayDayType; 
    
    [Header("已度過天數")]
    public int TotalDaysPlayed;

    [Header("畢旅日期設定")] 
    public int TargetMonth = 5;
    public int TargetDay = 29;
    public int RemainingDates = 0;

    /*
    [Header("Panel UI 元件")]
    public GameObject WeakDaysPanel;
    public Animator WeakDaysPanelAnimator;
    [SerializeField] TextMeshProUGUI TMP_CurrentDate;
    [SerializeField] TextMeshProUGUI TMP_CurrentDayOfWeek;
    [SerializeField] TextMeshProUGUI TMP_Hint;
    [SerializeField] TextMeshProUGUI TMP_PreviousRemainingDays;//距離畢旅天數
    [SerializeField] TextMeshProUGUI TMP_CurrentRemainingDays;//距離畢旅天數
    [SerializeField] Image Image_CurrentWeatherIcon;
    */


    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    /// <summary>
    /// 初始化日期
    /// </summary>
    public void InitializeDate(GameSaveData gameSaveData)
    {
        CurrentDate = new DateTime(
            gameSaveData.inGameYear,
            gameSaveData.inGameMonth,
            gameSaveData.inGameDay);

        TotalDaysPlayed = gameSaveData.TotalDaysPlayed;

        RemainingDates = GetRemainingDates();
        //PrintCurrentDate();

        //設定預設TodayDayType
        SetDefultDayType(DayOfWeek);
        //Debug.Log($"今天是{TodayDayType}");
        //WeakDaysPanel.SetActive(false);
    }

    /// <summary>
    /// 進入下一天
    /// </summary>
    public void NextDay()
    {
        //當前日
        CurrentDate = CurrentDate.AddDays(1); 
        
        TotalDaysPlayed++;

        RemainingDates = GetRemainingDates();

        //設定預設TodayDayType
        SetDefultDayType(DayOfWeek);

        // 檢查是否超出遊戲日期範圍
        DateTime endDate = new DateTime(Year, EndMonth, EndDay);
        if (CurrentDate > endDate)
        {
            Debug.LogWarning("遊戲已達最終日期！");
            CurrentDate = endDate;
        }

        //PrintCurrentDate();
    }

    public bool isTodayHoliday()
    {
        return isHoliday(DayOfWeek);
    }
    public bool isHoliday(Days currentDay)
    {
        return currentDay == Days.Saturday || currentDay == Days.Sunday;
    }

    //目標日計算
    private int GetRemainingDates()
    {
        DateTime targetDate = new DateTime(Year, TargetMonth, TargetDay);
        TimeSpan difference = targetDate - CurrentDate;
        return difference.Days;
    }

    //設定預設TodayDayType
    private void SetDefultDayType(Days dayOfWeek)
    {
        switch (dayOfWeek)
        {
            case Days.Monday:
                TodayDayType = DayType.SchoolDay;
                return;
            case Days.Tuesday:
                TodayDayType = DayType.SchoolDay;
                return;
            case Days.Wednesday:
                TodayDayType = DayType.SchoolDay;
                return;
            case Days.Thursday:
                TodayDayType = DayType.WorkDay;
                return;
            case Days.Friday:
                TodayDayType = DayType.WorkDay;
                return;
            case Days.Saturday:
                TodayDayType = DayType.FreeDay;
                return;
            case Days.Sunday:
                TodayDayType = DayType.FreeDay;
                return;
            default:
                TodayDayType = DayType.FreeDay;
                return;
        }
    }
    public void SetDayType(DayType todayDayType)
    {
        if(todayDayType != TodayDayType)
        {
            Debug.Log($"已改變今日類型 {TodayDayType} > {todayDayType}");
            TodayDayType = todayDayType;
        }
    }



    /// <summary>
    /// 取得日期字串，例如：2025/05/03 (Wednesday)
    /// </summary>
    public string GetDateString()
    {
        return $"{CurrentDate:MM/dd} {DayOfWeek}";
    }
    public string GetTodayDayType()
    {
        return TodayDayType.ToString();
    }
    void PrintCurrentDate()
    {
        Debug.Log($"目前日期：{GetDateString()}  { TodayDayType}");
    }
    /*
    public IEnumerator DisplayEnterOnDateChange()
    {
        UpdatePanelText();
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

    private void UpdatePanelText()
    {
        WeatherType weatherType = WeatherManager.Instance.CurrentWeather;
        TMP_CurrentDate.text = $"{CurrentDate:MM/dd}";
        TMP_CurrentDayOfWeek.text = $"{GetDayOfWeekToString(DayOfWeek)}";
        Image_CurrentWeatherIcon.sprite = ImageManager.Instance.GetWeatherIcon(weatherType);

        TMP_CurrentRemainingDays.text = $"{TotalDaysPlayed}";
        TMP_PreviousRemainingDays.text = $"{TotalDaysPlayed - 1}";
        TMP_Hint.text = $"第     天";
    }
    */
    public string GetTodayString()
    {
        return GetDayOfWeekToString(DayOfWeek);
    }
    public string GetDayOfWeekToString(Days days)
    {
        switch (days)
        {
            case Days.Sunday:
                return "星期日";
            case Days.Monday:
                return "星期一";
            case Days.Tuesday:
                return "星期二";
            case Days.Wednesday:
                return "星期三";
            case Days.Thursday:
                return "星期四";
            case Days.Friday:
                return "星期五";
            case Days.Saturday:
                return "星期六";
            default:
                return "無";
        }
    }
}

public enum Days
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}
public enum DayType
{
    SchoolDay,
    WorkDay,
    FreeDay
}
