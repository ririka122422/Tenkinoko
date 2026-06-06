using System.Collections;
using UnityEngine;
using System;

/*
public class SofaInfo : DailyEvent
{
    public SofaInfo() : base("查看沙發", "沙發的狀態", EventIcon.ShowInfo, EventKey.SofaInfo) { }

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
*/
public class StayHome_Sofa : DailyEvent
{
    public int CostHour = 1;
    public StayHome_Sofa() : base("滑手機耍廢", "", EventIcon.skipTime, EventKey.StayHomeSofa) { }

    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);

        if (ContinueDailyEvent)
        {
            // 手機小遊戲
            yield return GameController.Instance.PassingHour(CostHour);
        }
    }
}

