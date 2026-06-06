using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RestDurationOption : DailyEvent
{
    private int costHour;

    public RestDurationOption(int hours) : base($"睡 {hours} 小時",  $"回復 {hours / 2} 點體力", EventIcon.addSp, EventKey.None)
    {
        this.costHour = hours;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        // PassingHour 參數
        int spRecover = costHour/2;
        Player.Instance.add_SP(spRecover);

        yield return GameController.Instance.PassingHour(costHour, true, $"睡了 {costHour} 小時");
    }
}

public class CancelOption : DailyEvent
{
    public CancelOption() : base("取消", "算了，不睡了", EventIcon.noIcon, EventKey.None) { }

    protected override IEnumerator OnExecuteEffect()
    {
        yield break;
    }
}

public class Rest : DailyEvent
{
    public Rest() : base("休息", "選擇要休息的時長", EventIcon.addSp, EventKey.SleepMore) { }

    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);

        if (ContinueDailyEvent)
        {
            List<DailyEvent> subOptions = new List<DailyEvent>
            {
                new RestDurationOption(2),
                new RestDurationOption(4),
                new CancelOption() 
            };

            GameController.Instance.ShowDailyEventSelectPanel(EventName, subOptions);
        }
    }
}

public class Sleep : DailyEvent
{
    public Sleep() : base("睡覺吧", "一覺到天亮", EventIcon.skipTime, EventKey.GoSleep) { }

    protected override bool canOptionShow()
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.CurrentDayTime;
        return
            currentDayTime == DayTime.Night ||
            currentDayTime == DayTime.Midnight;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        int sleepHour = TimeFlowSystem.Instance.GetHoursNeededToReach(DayTime.Morning);
        int addSP = Mathf.Min(sleepHour, 8);

        if (Hina.Instance.currentHomeState != HinaHomeState.sleep)
            yield return DialogManager.Instance.PlayScenario("事件：睡覺");

        SleepGame sleepGame = SleepGame.Instance;
        if (sleepGame != null)
        {
            sleepGame.OpenGame();
            yield return new WaitUntil(() => sleepGame.IsGameFinished);

            // 套用夜襲累積的好感度
            if (sleepGame.PendingFavorability > 0)
                Hina.Instance.addHinaFavorability(sleepGame.PendingFavorability);

            // 夜襲發生時減壓（與原 MidnightCheck_Sneak 邏輯一致）
            if (sleepGame.NightRaidOccurred)
                Hina.Instance.AddPressure(-30);
        }
        else
        {
            // SleepGame 未放入場景時的 fallback（維持原邏輯）
            if (Hina.Instance.currentHomeState != HinaHomeState.sleep)
                yield return DialogManager.Instance.PlayScenario("事件：睡覺");
            yield return TrySleepTimeCheckHina();
        }

        yield return GameController.Instance.PassToTime(DayTime.Morning, true, EventName, DailyEventAnimationType.Hina_Sleep);
        Player.Instance.add_SP(addSP);

        yield return EventManager.Instance.TryExecuteStory(EventKey.WakeUp);

        // 快速體驗版：第5天早上，若尚未觸發任何結局，強制進入 Good End
        if (WeakDaysManager.Instance.TotalDaysPlayed >= 4 && !EndingManager.Instance.IsEndingTriggered)
        {
            Debug.LogWarning("此為體驗版快速結局！");
            yield return GameController.Instance.ChangeWeatherTo(WeatherType.Sunny);
            yield return EndingManager.Instance.TriggerEndingCoroutine(EndingType.Good_HinaLeaves);
        }
    }

    // 保留供其他劇情事件呼叫
    public IEnumerator TrySleepTimeCheckHina()
    {
        if (Hina.Instance.Pressure >= 30)
        {
            Hina_MinightChack hinaMinightChack = new Hina_MinightChack();
            yield return GameController.Instance.PassToTime(23, true, "睡覺...了?", DailyEventAnimationType.Hina_Sleep);
            yield return hinaMinightChack.EventEnter();
        }
    }
}
