using System.Collections;
using UnityEngine;
using System;

public class KaoruInfo : DailyEvent
{
    public KaoruInfo() : base("查看小薰", "小薰的狀態", EventIcon.ShowInfo, EventKey.KaoruInfo) { }

    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);
        if (ContinueDailyEvent)
        {
            Debug.LogWarning("尚未實作");
            //開啟霏那面板
        }
    }
}
public class LunchWithKaoru : DailyEvent
{
    public int CostHour = 1;
    public int addSp = -1;
    public LunchWithKaoru() : base("跟薰吃午餐", "前往下一個時段", EventIcon.addHinaLove, EventKey.LunchWithKaoru) { }

    protected override bool canOptionShow()
    {
        return Kaoru.Instance.CurrentLocation == LocationType.School;
    }
    protected override bool CanOptionInteractable()
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.GetCurrentDayTime();
        return currentDayTime == DayTime.Noon || currentDayTime == DayTime.Afternoon;
    }
    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);
        if (ContinueDailyEvent)
        {
            yield return GameController.Instance.PassingHour(CostHour);
            Player.Instance.add_SP(addSp);
            yield return DialogManager.Instance.PlayScenario("事件：午休結束");
        }
    }
}
