using System.Collections;
using UnityEngine;
using System;

public enum EventIcon
{
    addHinaLove,
    addSp,
    addCp,
    moveLocation,
    skipTime,
    ShowInfo,
    noIcon
}
public class Check
{
    // ==========================================
    // 1. 玩家狀態檢查
    // ==========================================
    public bool havePlayerSp(int requireSp)
    {
        return Player.Instance.SP >= requireSp;
    }
    public bool havePlayerMoney(int requireMoney)
    {
        return Player.Instance.Money >= requireMoney;
    }
    // ==========================================
    // 2. 時間與時段檢查
    // ==========================================

    public bool isDayType(DayType dayType)
    {
        return WeakDaysManager.Instance.TodayDayType == dayType;
    }

    public bool isCurrentDayTime(DayTime dayTime)
    {
        return TimeFlowSystem.Instance.GetCurrentDayTime() == dayTime;
    }
    public bool isCurrentTimeHours(int hours)
    {
        return TimeFlowSystem.Instance.CurrentClockHour == hours;
    }
    /// <summary>
    /// 檢查單純的「下一個時段」是否為傳入值 (不考慮花費小時，只看階段)
    /// </summary>
    public bool isNextDayTimePhase(DayTime expectedNextDayTime)
    {
        return TimeFlowSystem.Instance.NextDayTime() == expectedNextDayTime;
    }

    /// <summary>
    /// 檢查「經過指定小時後」，時段是否會變成傳入的目標時段
    /// </summary>
    public bool isDayTimeAfterHour(int costHour, DayTime expectedDayTime)
    {
        return TimeFlowSystem.Instance.GetDayTimeAfterHour(costHour) == expectedDayTime;
    }

    /// <summary>
    /// 檢查執行該行動後，是否會太晚 (現在是半夜，或是經過耗時後變成半夜)
    /// 適用於：SchoolNap、School_HaveClass 等不想讓玩家熬夜的事件
    /// </summary>
    public bool isTooLate(int costHour)
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.GetCurrentDayTime();
        DayTime nextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(costHour);
        return currentDayTime == DayTime.Midnight || nextDayTime == DayTime.Midnight;
    }
    /// <summary>
    /// 檢查現在時間是否在指定的兩個小時之間 (包含開始與結束時間)
    /// 支援跨夜檢查，例如 isTimeBetween(22, 2) 代表晚上 10 點到凌晨 2 點
    /// </summary>
    public bool isNowTimeBetween(int startHour, int endHour)
    {
        int currentHour = TimeFlowSystem.Instance.CurrentClockHour;

        if (startHour <= endHour)
        {
            // 一般情況（同一天）：例如 9 到 17 點
            // 只要現在時間大於等於開始，且小於等於結束就成立
            return currentHour >= startHour && currentHour <= endHour;
        }
        else
        {
            // 跨夜情況：例如 22 到 2 點 (代表 22, 23, 0, 1, 2)
            // 現在時間大於等於開始 (22, 23) "或者" 小於等於結束 (0, 1, 2) 都算成立
            return currentHour >= startHour || currentHour <= endHour;
        }
    }

    /// <summary>
    /// 檢查執行該行動後，是否會太晚 (現在是半夜，或是經過耗時後變成半夜)
    /// 適用於：SchoolNap、School_HaveClass 等不想讓玩家熬夜的事件
    /// </summary>
    public bool isNowSleepTime()
    {
        int currentTimeHour = TimeFlowSystem.Instance.CurrentClockHour;
        return
            currentTimeHour == 23 ||
            (currentTimeHour >= 0 && currentTimeHour <=6)
            ;
    }
    // ==========================================
    // 3. 霏那狀態檢查
    // ==========================================
    public bool isHinaSleeping()
    {
        return Hina.Instance.currentHomeState == HinaHomeState.sleep;
    }

    public bool haveHinaSp(int requireSp)
    {
        return Hina.Instance.HinaSp >= requireSp;
    }

    public bool haveHinaFavorability(int requireFav)
    {
        return Hina.Instance.Favorability >= requireFav;
    }

    public bool isHinaAtLocation(LocationType location)
    {
        return Hina.Instance.CurrentLocation == location;
    }

    public bool isHinaBathReady()
    {
        return Hina.Instance.canBathCd <= 0;
    }

    // ==========================================
    // 4. 環境與天氣檢查
    // ==========================================
    public bool isCurrentWeather(WeatherType weather)
    {
        return WeatherManager.Instance.CurrentWeather == weather;
    }
}

public class DailyEvent
{
    // 允許子類別覆寫描述 (維持上一版的動態描述功能)
    public virtual string EventName { get; protected set; }
    public virtual string EventDescription { get; protected set; }
    public EventIcon IconType { get; }
    public EventKey MyEventKey { get; }
    public virtual bool isHighlightEvent { get; protected set; }

    public Check Check = new Check();   //自帶方便的檢查器

    // 建構子加入 EventKey
    public DailyEvent(string eventName, string description, EventIcon iconType, EventKey eventKey, bool isHighlightEvent = false)
    {
        EventName = eventName;
        EventDescription = description;
        IconType = iconType;
        MyEventKey = eventKey;
        this.isHighlightEvent = isHighlightEvent;
    }

    public bool CanOptionShow()
    {
        return canOptionShow();
    }

    public bool CanInteractable()
    {
        return CanOptionInteractable();
    }

    public IEnumerator EventEnter()
    {
        bool continueDailyEvent = false;

        // 1. 統一在這裡執行特殊事件檢查
        yield return TryRunSpecialEvent(r => continueDailyEvent = r);

        // 2. 如果通過檢查，才執行子類別定義的「預設行為」
        if (continueDailyEvent)
        {
            yield return OnExecuteEffect();
        }
    }

    protected virtual bool canOptionShow() { return true; }
    protected virtual bool CanOptionInteractable() { return true; }
    protected virtual IEnumerator OnExecuteEffect() { yield return null; }

    // ==== 核心輔助方法：嘗試執行特殊事件 ====
    // 子類別呼叫這個方法，會回傳 true (有執行特殊劇情) 或 false (無特殊劇情)
    protected IEnumerator TryRunSpecialEvent(Action<bool> resultCallback)
    {
        if (MyEventKey != EventKey.None && EventManager.Instance.HasSpecialEvent(MyEventKey))
        {
            bool OtherCondition = EventManager.Instance.GetKeyEventStory(MyEventKey).OtherCondition();
            bool ContinewDailyEvent = EventManager.Instance.GetKeyEventStory(MyEventKey).ContinewDailyEvent; 

            // 執行 EventManager 裡的劇情
            yield return EventManager.Instance.TryExecuteStory(MyEventKey);

            // 回報：是否還需要執行預設劇情
            resultCallback?.Invoke(ContinewDailyEvent && OtherCondition);
        }
        else
        {
            // 回報：沒有特殊劇情，請執行預設行為
            resultCallback?.Invoke(true);
        }
    }
}