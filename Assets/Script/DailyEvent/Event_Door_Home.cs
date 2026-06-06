using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GoOutDoor_ : DailyEvent
{
    public GoOutDoor_() : base("出門", "", EventIcon.moveLocation, EventKey.WantLeaveHome) { }
    public override string EventDescription
    {
        get
        {
            DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
            DayTime nextDayTime = TimeFlowSystem.Instance.NextDayTime();
            if(nextDayTime != DayTime.Night &&  currentDayTime != DayTime.Night &&  currentDayTime != DayTime.Midnight)
            {
                return "";
            }
            else
            {
                return "時間太晚了...";
            }
        }
    }
    protected override bool canOptionShow()
    {
        return true;
    }

    protected override bool CanOptionInteractable()
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        DayTime nextDayTime = TimeFlowSystem.Instance.NextDayTime();
        return
            nextDayTime != DayTime.Night &&
            currentDayTime != DayTime.Night &&
            currentDayTime != DayTime.Midnight;
    }


    protected override IEnumerator OnExecuteEffect()
    {
        List<DailyEvent> subTopics = new List<DailyEvent>
        {
            //new WantGoSchool(),
            //new WantGoWorkPlace(),
            //new WantGoShoppingStreet(),
            //new WantGoHome(),
            new TpToSchool(),
            //new GoSchoolOnFoot(),
            new TpToWorkPlace(),
            //new GoWorkPlaceOnFoot(),
            new Cancel()
        };

        DailyEvent selectedSubEvent = null;
        bool isMenuClosed = false;
        UnityAction<DailyEvent> selectAction = (evt) => selectedSubEvent = evt;
        UnityAction closeAction = () => isMenuClosed = true;
        DailyEventPanel.Instance.OnEventSelected += selectAction;
        DailyEventPanel.Instance.OnClosePanel += closeAction;

        GameController.Instance.ShowDailyEventSelectPanel(EventName, subTopics);

        yield return new WaitUntil(() => isMenuClosed);
        DailyEventPanel.Instance.OnEventSelected -= selectAction;
        DailyEventPanel.Instance.OnClosePanel -= closeAction;

        if (selectedSubEvent != null)
        {
            yield return selectedSubEvent.EventEnter();
        }
    }
}
// ==========================================
// 去學校事件
// ==========================================
/*
public class WantGoSchool : DailyEvent
{
    public int CostHour = 1;
    public WantGoSchool() : base("去學校", "", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    // 【新增】動態判斷敘述：根據今天的 DayType 顯示不同文字
    public override string EventDescription
    {
        get
        {
            if (WeakDaysManager.Instance.TodayDayType != DayType.SchoolDay)
                return "今天是假日，學校沒開喔。";
                
            return "準備去學校上課";
        }
    }
    public override bool isHighlightEvent
    {
        get
        {
            return Check.isDayType(DayType.SchoolDay);
        }
    }
    protected override bool canOptionShow()
    {
        return Player.Instance.CurrentLocation == LocationType.Home;
    }

    // 【新增】互動限制：只有 SchoolDay 才能點擊
    protected override bool CanOptionInteractable()
    {
        return WeakDaysManager.Instance.TodayDayType == DayType.SchoolDay;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        List<DailyEvent> subTopics = new List<DailyEvent>
        {
            new GoSchoolOnFoot(),
            //new WantGoSchoolByBus(),
            new Cancel()
        };

        GameController.Instance.ShowDailyEventSelectPanel(subTopics);

        bool isMenuClosed = false;
        UnityAction closeAction = () => isMenuClosed = true;

        DailyEventPanel.Instance.OnClosePanel += closeAction;
        yield return new WaitUntil(() => isMenuClosed);
        DailyEventPanel.Instance.OnClosePanel -= closeAction;
    }
}
public class GoSchoolOnFoot : DailyEvent
{
    public GoSchoolOnFoot() : base("去學校", "路上大冒險？", EventIcon.moveLocation, EventKey.WantLeaveHome) { }
    protected override bool CanOptionInteractable()
    {
        return WeakDaysManager.Instance.TodayDayType == DayType.SchoolDay;
    }
    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇

        CrossyRoadGameController.Instance.SetTargetLocationMap(LocationType.School);
        yield return GameController.Instance.SwichLocation(LocationType.Road);
    }
}
public class WantGoSchoolByBus : DailyEvent
{
    public WantGoSchoolByBus() : base("搭車去", "時間就是金錢！", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        yield return GameController.Instance.SwichLocation(LocationType.School);
    }
}
*/
public class TpToSchool : DailyEvent
{
    public TpToSchool() : base("去學校", "", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    public override bool isHighlightEvent
    {
        get
        {
            return Check.isDayType(DayType.SchoolDay);
        }
    }
    // 【新增】互動限制：只有 SchoolDay 才能點擊
    protected override bool CanOptionInteractable()
    {
        return WeakDaysManager.Instance.TodayDayType == DayType.SchoolDay;
    }
    public override string EventDescription
    {
        get
        {
            if (!Check.isDayType(DayType.SchoolDay))
                return "今天不用上課。";

            return "準備去學校上課";
        }
    }
    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        yield return GameController.Instance.SwichLocation(EventName, LocationType.School);
    }
}
// ==========================================
// 去打工事件
// ==========================================

/*
public class WantGoWorkPlace : DailyEvent
{
    public int CostHour = 1;
    public WantGoWorkPlace() : base("去打工", "", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    // 【新增】動態判斷敘述：優先判斷是否停職，再來判斷是不是打工日
    public override string EventDescription
    {
        get
        {
            // 條件 1：被停職
            if (Player.Instance.FiredPenaltyDays > 0)
                return $"被停職了...還要等 {Player.Instance.FiredPenaltyDays} 天才能復職";

            // 條件 2：今天不是打工日
            if (WeakDaysManager.Instance.TodayDayType != DayType.WorkDay)
                return "今天沒有排班，不用去打工。";

            // 條件 3：正常可以上班
            return "努力工作賺錢！";
        }
    }

    public override bool isHighlightEvent
    {
        get
        {
            return Check.isDayType(DayType.WorkDay);
        }
    }
    protected override bool canOptionShow()
    {
        return Player.Instance.CurrentLocation == LocationType.Home;
    }

    // 【新增】互動限制：必須沒有被停職，且今天是 WorkDay 才能點擊
    protected override bool CanOptionInteractable()
    {
        return Player.Instance.FiredPenaltyDays <= 0 &&
               WeakDaysManager.Instance.TodayDayType == DayType.WorkDay;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        List<DailyEvent> subTopics = new List<DailyEvent>
        {
            new GoWorkPlaceOnFoot(),
            //new WantGoWorkPlaceByBus(),
            new Cancel()
        };

        GameController.Instance.ShowDailyEventSelectPanel(subTopics);

        bool isMenuClosed = false;
        UnityAction closeAction = () => isMenuClosed = true;

        DailyEventPanel.Instance.OnClosePanel += closeAction;
        yield return new WaitUntil(() => isMenuClosed);
        DailyEventPanel.Instance.OnClosePanel -= closeAction;
    }
}

public class GoWorkPlaceOnFoot : DailyEvent
{
    public GoWorkPlaceOnFoot() : base("去上班", "路上大冒險？", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override bool canOptionShow()
    {
        return Player.Instance.CurrentLocation == LocationType.Home;
    }

    // 【新增】互動限制：必須沒有被停職，且今天是 WorkDay 才能點擊
    protected override bool CanOptionInteractable()
    {
        return Player.Instance.FiredPenaltyDays <= 0 &&
               WeakDaysManager.Instance.TodayDayType == DayType.WorkDay;
    }
    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        CrossyRoadGameController.Instance.SetTargetLocationMap(LocationType.WorkPlace);
        yield return GameController.Instance.SwichLocation(LocationType.Road);
    }
}
public class WantGoWorkPlaceByBus : DailyEvent
{
    public WantGoWorkPlaceByBus() : base("搭車去", "時間就是金錢！", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        yield return GameController.Instance.SwichLocation(LocationType.WorkPlace);
    }
}
*/
public class TpToWorkPlace : DailyEvent
{
    public TpToWorkPlace() : base("去打工", "", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    public override bool isHighlightEvent
    {
        get
        {
            return Check.isDayType(DayType.WorkDay);
        }
    }
    protected override bool canOptionShow()
    {
        return Player.Instance.CurrentLocation == LocationType.Home;
    }

    // 【新增】互動限制：必須沒有被停職，且今天是 WorkDay 才能點擊
    protected override bool CanOptionInteractable()
    {
        return Player.Instance.FiredPenaltyDays <= 0 &&
               WeakDaysManager.Instance.TodayDayType == DayType.WorkDay;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        yield return GameController.Instance.SwichLocation(EventName, LocationType.WorkPlace);
    }
}

/*
public class WantGoShoppingStreet : DailyEvent
{
    public int CostHour = 1;
    public WantGoShoppingStreet() : base("去商店街", "", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override bool canOptionShow()
    {
        return Player.Instance.CurrentLocation == LocationType.Home;
    }
    protected override IEnumerator OnExecuteEffect()
    {
        List<DailyEvent> subTopics = new List<DailyEvent>
        {
            new WantGoShoppingStreetOnFoot(),
            //new WantGoShoppingStreetByBus(),
            new Cancel()
        };

        GameController.Instance.ShowDailyEventSelectPanel(subTopics);

        // 攔截面板關閉事件，讓流程卡在這裡等待玩家選擇
        bool isMenuClosed = false;
        UnityAction closeAction = () => isMenuClosed = true;

        DailyEventPanel.Instance.OnClosePanel += closeAction;
        yield return new WaitUntil(() => isMenuClosed);
        DailyEventPanel.Instance.OnClosePanel -= closeAction;
    }
}
public class WantGoShoppingStreetOnFoot : DailyEvent
{
    public WantGoShoppingStreetOnFoot() : base("走路去", "路上大冒險？", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        CrossyRoadGameController.Instance.SetTargetLocationMap(LocationType.ShoppingStreet);
        yield return GameController.Instance.SwichLocation(LocationType.Road);
    }
}
public class WantGoShoppingStreetByBus : DailyEvent
{
    public WantGoShoppingStreetByBus() : base("搭車去", "時間就是金錢！", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        yield return GameController.Instance.SwichLocation(LocationType.ShoppingStreet);
    }
}*/


// ==========================================
// 去商店街
// ==========================================
public class TpToShoppingStreet : DailyEvent
{
    public TpToShoppingStreet() : base("去上班", "", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        yield return GameController.Instance.SwichLocation(EventName, LocationType.ShoppingStreet);
    }
}

// ==========================================
// 回家
// ==========================================
/*
public class WantGoHome : DailyEvent
{
    public int CostHour = 1;
    public WantGoHome() : base("回家", "", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override bool canOptionShow()
    {
        return Player.Instance.CurrentLocation != LocationType.Home;
    }
    protected override IEnumerator OnExecuteEffect()
    {
        List<DailyEvent> subTopics = new List<DailyEvent>
        {
            new WantGoHomeOnFoot(),
            //new WantGoHomeByBus(),
            new Cancel()
        };

        GameController.Instance.ShowDailyEventSelectPanel(subTopics);

        // 攔截面板關閉事件，讓流程卡在這裡等待玩家選擇
        bool isMenuClosed = false;
        UnityAction closeAction = () => isMenuClosed = true;

        DailyEventPanel.Instance.OnClosePanel += closeAction;
        yield return new WaitUntil(() => isMenuClosed);
        DailyEventPanel.Instance.OnClosePanel -= closeAction;
    }
}
public class WantGoHomeOnFoot : DailyEvent
{
    public WantGoHomeOnFoot() : base("走路", "路上大冒險？", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        LocationType playerLocation = Player.Instance.CurrentLocation;
        CrossyRoadGameController.Instance.SetTargetLocationMap(playerLocation);
        yield return GameController.Instance.SwichLocation(LocationType.Road);
    }
}
public class WantGoHomeByBus : DailyEvent
{
    public WantGoHomeByBus() : base("搭車", "時間就是金錢！", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        yield return GameController.Instance.SwichLocation(LocationType.Home);
    }
}
*/
public class TpToHome : DailyEvent
{
    public TpToHome() : base("回家囉", "", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override IEnumerator OnExecuteEffect()
    {
        //播放離家短劇
        yield return GameController.Instance.SwichLocation(EventName, LocationType.Home);
    }
}


public class Cancel : DailyEvent
{
    public Cancel() : base("返回", "再想想......", EventIcon.moveLocation, EventKey.WantLeaveHome) { }

    protected override IEnumerator OnExecuteEffect()
    {
        yield return null;
    }
}




/*
public class GoToWorkPlace : DailyEvent
{
    public int CostHour = 1;
    public GoToWorkPlace() : base("出門打工", "賺點錢?", EventIcon.moveLocation, EventKey.GoWorkPlace) { }
    public override string EventDescription
    {
        get
        {
            DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
            DayTime NextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(CostHour);
            WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

            if (currentWeather == WeatherType.Typhoon) return "這天氣出門？別開玩笑了......";
            else if (NextDayTime == DayTime.Night || currentDayTime == DayTime.Night || currentDayTime == DayTime.Midnight) return "時間有點太晚了......";
            else return $"賺點錢?";
        }
    }

    protected override bool canOptionShow()
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        DayTime nextDayTime = TimeFlowSystem.Instance.NextDayTime();
        return
            nextDayTime != DayTime.Night &&
            currentDayTime != DayTime.Night &&
            currentDayTime != DayTime.Midnight;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        //Hint.Instance.addPanUpHint($"前往打工");
        //yield return Hint.Instance.DisplayHintAnimation();
        yield return GameController.Instance.SwichLocation(LocationType.WorkPlace, CostHour); 
    }
}

public class GoPicnicWithFriend : DailyEvent
{
    public int CostHour = 8;
    public int add_SP = -5;
    public GoPicnicWithFriend() : base("跟​朋友出​去​玩", "", EventIcon.moveLocation, EventKey.GoPicnicFriend) { }

    protected override bool canOptionShow()
    {
        return WeakDaysManager.Instance.TodayDayType == DayType.FreeDay;
    }
    protected override bool CanOptionInteractable()
    {
        return TimeFlowSystem.Instance.CurrentDayTime == DayTime.Morning;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        yield return GameController.Instance.PassingHour(CostHour);
        Player.Instance.add_SP(add_SP);
        yield return null;
    }
}

public class GoPicnicWithHina : DailyEvent
{
    public int CostHour = 8;
    public int add_SP = -5;
    public GoPicnicWithHina() : base("跟​霏​那出​去​玩一整天！", "(限早上出發)", EventIcon.moveLocation, EventKey.GoPicnicHina) { }

    protected override bool canOptionShow()
    {
        return
            Hina.Instance.CurrentLocation == LocationType.Home &&
            WeakDaysManager.Instance.TodayDayType == DayType.FreeDay;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        yield return GameController.Instance.PassingHour(CostHour);
        Player.Instance.add_SP(add_SP);
    }
}
*/
/*
//準備棄用
public class GoToSchool : DailyEvent
{
    public int CostHour = 1;
    public GoToSchool() : base("搭車上學", "直衝校園", EventIcon.moveLocation, EventKey.GoSchool) { }

    protected override bool canOptionShow()
    {
        DayType currentDayType = WeakDaysManager.Instance.TodayDayType;
        DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        return 
            currentDayType == DayType.SchoolDay && 
            currentDayTime != DayTime.Night && 
            currentDayTime != DayTime.Midnight;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        bool haveHina = Hina.Instance.CurrentLocation == LocationType.Home && Hina.Instance.currentHomeState != HinaHomeState.sleep;
        //Hint.Instance.addPanUpHint($"前往學校");
        //yield return Hint.Instance.DisplayHintAnimation();
        if (haveHina)
            yield return DialogManager.Instance.PlayScenario("事件：家裡離開");
        yield return GameController.Instance.SwichLocation(LocationType.School, CostHour);
    }
}


public class GoNightMarket : DailyEvent
{
    public int CostHour = 1;
    public int add_SP = -1;
    public GoNightMarket() : base("去夜市", "有吃有喝有玩！", EventIcon.moveLocation, EventKey.GoNightMarket) { }

    public override string EventDescription
    {
        get
        {
            WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;
            DayTime NextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(CostHour);
            if (NextDayTime == DayTime.Midnight) return "時間有點太晚了......";
            return (currentWeather == WeatherType.Sunny || currentWeather == WeatherType.Cloudy) ? "有吃有喝有玩！" : "這天氣不適合出門逛夜市......";
        }
    }

    protected override bool canOptionShow()
    {
        return TimeFlowSystem.Instance.CurrentDayTime == DayTime.Night;
    }

    protected override bool CanOptionInteractable()
    {
        WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;
        DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        DayTime NextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(CostHour);

        if (NextDayTime == DayTime.Midnight || currentDayTime == DayTime.Morning || currentDayTime == DayTime.Noon || currentDayTime == DayTime.Afternoon || currentDayTime == DayTime.Midnight || currentWeather == WeatherType.Typhoon)
            return false;
        return true;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        yield return GameController.Instance.SwichLocation(LocationType.NightMarket, CostHour);
        Player.Instance.add_SP(add_SP);
    }
}
*/
/*
public class GoOutDoor_Home : DailyEvent
{
    public int CostHour = 0;
    public GoOutDoor_Home() : base("離開家裡", $"去路上晃晃 (剩餘SP：{Player.Instance.SP})", EventIcon.moveLocation, EventKey.GoOutDoor_Home) { }

    public override string EventDescription
    {
        get
        {
            DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
            DayTime NextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(CostHour);
            WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

            if (currentWeather == WeatherType.Typhoon) return "這天氣出門？別開玩笑了......";
            else if (NextDayTime == DayTime.Night || currentDayTime == DayTime.Night || currentDayTime == DayTime.Midnight) return "時間有點太晚了......";
            else return $"去路上晃晃 (剩餘SP：{Player.Instance.SP})";
        }
    }

    protected override bool CanOptionInteractable()
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        DayTime NextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(CostHour);
        WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;
        
        if (currentWeather == WeatherType.Typhoon)
            return false;
        return true;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        bool haveHina = Hina.Instance.CurrentLocation == LocationType.Home;
        bool isHinaAwake = Hina.Instance.currentHomeState != HinaHomeState.sleep;
        if (haveHina && isHinaAwake)
            yield return DialogManager.Instance.PlayScenario("事件：家裡離開");

        //Hint.Instance.addPanUpHint($"出門");
        //yield return Hint.Instance.DisplayHintAnimation();

        //開啟過馬路小遊戲畫面
        CrossyRoadGameController.Instance.SetPlayerPosistion(Player.Instance.CurrentLocation);
        yield return GameController.Instance.SwichLocation(LocationType.Road);
    }
}
*/
