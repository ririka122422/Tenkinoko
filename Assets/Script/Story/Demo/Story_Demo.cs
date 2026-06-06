using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 快速體驗版：到達第5天且沒有被其他結局打斷，觸發 Good End「霏那離去」
/// </summary>
public class Demo_Day5_Ending : Story
{
    public Demo_Day5_Ending() : base("快速體驗版結局", EventKey.OnNewDay) { }

    public override bool OtherCondition()
    {
        // TotalDaysPlayed == 4 代表剛進入第5天（NextDay 已增加完畢）
        return WeakDaysManager.Instance.TotalDaysPlayed >= 4
            && !EndingManager.Instance.IsEndingTriggered;
    }

    public override IEnumerator Display()
    {
        yield return EndingManager.Instance.TriggerEndingCoroutine(EndingType.Good_HinaLeaves);
    }

    public override List<Story> RegisterNextEvent()
    {
        return new List<Story>();
    }
}
