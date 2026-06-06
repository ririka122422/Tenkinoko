using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// 整合了原本的 Controller 與 Loop 邏輯
public class TimeFlowSystem : MonoBehaviour
{

    public static TimeFlowSystem Instance;
    public bool stopTimeFlow = false;
    /*
    [Header("過場動畫")]
    public GameObject animatorPanels;
    public Animator animator;
    [SerializeField] TMP_Text TimePass;
    [SerializeField] Image EventImage;
    */
    [Header("狀態顯示 (唯讀)")]
    public DayTime CurrentDayTime => GetCurrentDayTime(); // 原本在 Controller 的變數
    public int CurrentClockHour = 0;
    public bool IsTimeActionPending; // 原本的 DayTimeActionFinish (反向邏輯更直觀：是否正在等待動作?)

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Initilize(GameSaveData gameSaveData)
    {
        CurrentClockHour = gameSaveData.CurrentClockHour;
        //animatorPanels.SetActive(false);

    }

    public DayTime ParseDayTime(string dayTime)
    {
        DayTime targetDayTime = DayTime.Morning;

        if (Enum.TryParse(dayTime, out targetDayTime))
        {
            return targetDayTime;
        }
        else
        {
            Debug.LogError($"無法解析 {dayTime}");
            return targetDayTime;
        }
    }

    public DayTime GetCurrentDayTime()
    {
        return GetDayTimeByClockTime(CurrentClockHour);
    }

    // 新增：取得下一個最近的 DayTime (基於小時判斷)
    public DayTime GetNextNearestDayTime()
    {
        // 根據你下方的 GetDayTimeByClockTime 邏輯定義邊界
        if (CurrentClockHour < 7) return DayTime.Morning;      // Midnight(0-6) -> Morning(7)
        if (CurrentClockHour < 10) return DayTime.Noon;        // Morning(7-9) -> Noon(10)
        if (CurrentClockHour < 14) return DayTime.Afternoon;   // Noon(10-13) -> Afternoon(14)
        if (CurrentClockHour < 18) return DayTime.Night;       // Afternoon(14-17) -> Night(18)

        // Night(18-23) -> Midnight(0) (隔天)
        return DayTime.Midnight;
    }

    // 新增：計算到達指定 DayTime 需要經過多少小時
    public int GetHoursNeededToReach(DayTime targetDayTime)
    {
        int targetStartHour = GetStartHourOfDayTime(targetDayTime);
        int currentHour = CurrentClockHour;

        // 如果目標時間比現在晚 (例如現在 8點，目標 14點) -> 直接相減
        if (targetStartHour > currentHour)
        {
            return targetStartHour - currentHour;
        }
        // 如果目標時間比現在早或相等 (例如現在 18點，目標 7點) -> 代表是明天的時間 -> (24 - 現在) + 目標
        else
        {
            return (24 - currentHour) + targetStartHour;
        }
    }
    public int GetHoursNeededToReach(int targetClockHour)
    {
        int currentHour = CurrentClockHour;

        // 如果目標時間比現在晚 (例如現在 8點，目標 14點) -> 直接相減
        if (targetClockHour > currentHour)
        {
            return targetClockHour - currentHour;
        }
        // 如果目標時間比現在早或相等 (例如現在 18點，目標 7點) -> 代表是明天的時間 -> (24 - 現在) + 目標
        else
        {
            return (24 - currentHour) + targetClockHour;
        }
    }

    // 新增：定義每個時段的「起始小時」 (參照你的 GetDayTimeByClockTime 邏輯)
    private int GetStartHourOfDayTime(DayTime dayTime)
    {
        switch (dayTime)
        {
            case DayTime.Midnight: return 0;   // 0點開始
            case DayTime.Morning: return 7;    // 7點開始
            case DayTime.Noon: return 10;      // 10點開始
            case DayTime.Afternoon: return 14; // 14點開始
            case DayTime.Night: return 18;     // 18點開始
            default: return 7;
        }
    }
    /// <summary>
    /// 檢查在時間跳躍的過程中，是否「跨越」了指定的目標時間
    /// 例如：從 8 點經過 3 小時 (到 11 點)，是否有跨越 10 點？ -> 回傳 true
    /// </summary>
    public bool HasPassedSpecificHour(int startHour, int passingHours, int targetHour)
    {
        int endHour = startHour + passingHours;
        int relativeTarget = targetHour;

        // 如果起始時間已經大於或等於目標時間，代表我們要檢查的是「明天的這個目標時間」
        if (startHour >= targetHour)
        {
            relativeTarget += 24;
        }

        // 如果結束時間大於等於目標時間，代表我們跨越它了
        return endHour >= relativeTarget;
    }

    public DayTime GetDayTimeAfterHour(int PassgHour)
    {
        return GetDayTimeByClockTime(GetNextClockHour(PassgHour)); // 修正：這裡應該用 GetNextClockHour 處理過的數值判斷
    }

    public DayTime GetDayTimeByClockTime(int clock_Hour)
    {
        // 確保小時數在 0-23 範圍內 (防止傳入錯誤數值)
        int normalizedHour = clock_Hour % 24;

        if (normalizedHour >= 0 && normalizedHour < 7)
        {
            return DayTime.Midnight;
        }
        else if (normalizedHour >= 7 && normalizedHour < 10)
        {
            return DayTime.Morning;
        }
        else if (normalizedHour >= 10 && normalizedHour < 14)
        {
            return DayTime.Noon;
        }
        else if (normalizedHour >= 14 && normalizedHour < 18)
        {
            return DayTime.Afternoon;
        }
        else // 18 - 23
        {
            return DayTime.Night;
        }
    }

    public int GetNextClockHour(int PassingHour)
    {
        if (PassingHour < 0) { Debug.LogError($"經過的時間不可為負數{PassingHour}"); return CurrentClockHour; }

        int newHour = CurrentClockHour + PassingHour; 
        // 注意：這裡只算加總，取餘數要在 SetClock_Hour 或顯示時處理
        // 這裡的邏輯原本寫法：newHour = CurrentClockHour += PassingHour; 會導致重複賦值，建議改為單純計算
        // 但為了配合你的 PassingHour 邏輯 (判斷是否隔天)，這裡應該回傳「絕對小時數」(可能大於24)

        return newHour;
    }

    public void SetClock_Hour(int clock_Hour)
    {
        // 確保設定進去的是 0-23
        CurrentClockHour = clock_Hour % 24;
    }

    public DayTime NextDayTime()
    {
        switch (CurrentDayTime)
        {
            case DayTime.Morning:
                return DayTime.Noon;
            case DayTime.Noon:
                return DayTime.Afternoon;
            case DayTime.Afternoon:
                return DayTime.Night;
            case DayTime.Night:
                return DayTime.Morning;
            case DayTime.Midnight:
                return DayTime.Morning;
            default:
                Debug.LogError($"無法讀取 DayTime: {CurrentDayTime}");
                return DayTime.Morning;
        }
    }
    /*
    public IEnumerator FadeIn()
    {
        animatorPanels.SetActive(true);
        animator.SetBool("FadeIn", true);
        yield return new WaitForSeconds(1.5f);
    }

    public IEnumerator FadeOut()
    {
        animator.SetBool("FadeIn", false);
        yield return new WaitForSeconds(1f);
        animatorPanels.SetActive(false);
    }

    public void UpdateAnimationUi(string dailyEventName, int startTime, int endTime)
    {
        TimePass.text = $"{dailyEventName}\n從{startTime}點 到{endTime}點";
    }
    */
}
public enum DayTime
{
    Morning,
    Noon,
    Afternoon,
    Night,
    Midnight
}