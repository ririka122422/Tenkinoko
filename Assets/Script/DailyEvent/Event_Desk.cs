using System.Collections;
using UnityEngine;
using System;

/*
public class DeskInfo : DailyEvent
{
    public DeskInfo() : base("查看書桌", "查看書桌", EventIcon.ShowInfo, EventKey.DeskInfo) { }

    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);
        if (ContinueDailyEvent)
        {
            Debug.LogWarning("尚未實作");
        }
    }
}
*/
public class StayHome_NoteBook : DailyEvent
{
    public int addMoney = 500;
    public int CostHour = 2;
    public int add_SP = -2;
    public StayHome_NoteBook() : base("天氣委託", "賺點外快", EventIcon.addSp, EventKey.StayHomeNotebook) { }
    protected override bool CanOptionInteractable()
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        return
            (currentDayTime == DayTime.Morning || currentDayTime == DayTime.Noon || currentDayTime == DayTime.Afternoon) &&
            (Player.Instance.SP >= Math.Abs(add_SP));
    }
    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);
        if (ContinueDailyEvent)
        {
            Player.Instance.addMoney(addMoney);
            Player.Instance.add_SP(add_SP);
            yield return GameController.Instance.PassingHour(CostHour);
        }
    }
}