using System.Collections;
using UnityEngine;
using System;
/*
public class SchoolSports : DailyEvent
{
    public int CostHour = 1;
    public int add_SP = -1;
    public int add_CP = 1;
    public SchoolSports() : base("運動", "增強體魄", EventIcon.addCp, EventKey.SchoolSports) { }

    public override string EventDescription
    {
        get
        {
            WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;
            return (currentWeather == WeatherType.Sunny || currentWeather == WeatherType.Cloudy) ? "增強體魄" : "這天氣不適合運動......";
        }
    }
    protected override bool CanOptionInteractable()
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime; 
        WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;
        return 
            (currentWeather == WeatherType.Sunny || currentWeather == WeatherType.Cloudy) &&
            (currentDayTime == DayTime.Noon || currentDayTime == DayTime.Afternoon) ;
    }
    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);

        if (ContinueDailyEvent)
        {
            yield return GameController.Instance.PassingHour(CostHour, true, EventName);
            Player.Instance.add_CP(add_CP);
            Player.Instance.add_SP(add_SP);
            yield return DialogManager.Instance.PlayScenario("事件：學校運動結束");
        }
    }
}


public class GoShopping_School : DailyEvent
{
    public int CostHour = 1;
    public GoShopping_School() : base("去商店街", "高速購物", EventIcon.moveLocation, EventKey.GoShoppingStreet_School) { }

    public override string EventDescription
    {
        get
        {
            DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
            DayTime NextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(CostHour);
            WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

            if (currentWeather == WeatherType.Typhoon) return "這天氣應該趕快回家......";
            else if (NextDayTime == DayTime.Night || currentDayTime == DayTime.Night || currentDayTime == DayTime.Midnight) return "商店街都關門了......";
            else return $"高速購物";
        }
    }

    protected override bool CanOptionInteractable()
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        DayTime NextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(CostHour);
        WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

        if (NextDayTime == DayTime.Night || currentDayTime == DayTime.Night || currentDayTime == DayTime.Midnight || currentWeather == WeatherType.Typhoon)
            return false;
        return true;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);

        if (ContinueDailyEvent)
        {
            //Hint.Instance.addPanUpHint($"前往商店街");
            //yield return Hint.Instance.DisplayHintAnimation();
            yield return GameController.Instance.SwichLocation(LocationType.ShoppingStreet, CostHour);

        }
    }
}

public class GoHome : DailyEvent
{
    public int CostHour = 1;
    public GoHome() : base("搭車回家", "直達家裡", EventIcon.moveLocation, EventKey.GoHome) { }

    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);
        if (ContinueDailyEvent)
        {
            CrossyRoadGameController.Instance.SetTargetLocationMap(LocationType.School);
            yield return GameController.Instance.SwichLocation(LocationType.Home, CostHour);
        }
    }
}


public class GoOutDoor_School : DailyEvent
{
    public int CostHour = 0;
    public GoOutDoor_School() : base("離開學校", $"去路上晃晃 (剩餘SP：{Player.Instance.SP})", EventIcon.moveLocation, EventKey.GoOutDoor_School) { }

    public override string EventDescription
    {
        get
        {
            DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
            DayTime NextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(CostHour);
            WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

            if (currentWeather == WeatherType.Typhoon) return "這天氣出門？別開玩笑了......";
            //else if (NextDayTime == DayTime.Night || currentDayTime == DayTime.Night || currentDayTime == DayTime.Midnight) return "時間有點太晚了......";
            else return $"去路上晃晃 (剩餘SP：{Player.Instance.SP})";
        }
    }

    protected override bool CanOptionInteractable()
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        DayTime NextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(CostHour);
        WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;
        /*
        if (NextDayTime == DayTime.Night || currentDayTime == DayTime.Night || currentDayTime == DayTime.Midnight || currentWeather == WeatherType.Typhoon)
            return false;
        return true;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        //Hint.Instance.addPanUpHint($"出校門");
        //yield return Hint.Instance.DisplayHintAnimation();

        //開啟過馬路小遊戲畫面
        CrossyRoadGameController.Instance.SetTargetLocationMap(LocationType.Home);
        yield return GameController.Instance.SwichLocation(LocationType.Road);
    }
}
*/