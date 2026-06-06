using System.Collections;
using UnityEngine;
using System;
/*
public class TvInfo : DailyEvent
{
    public TvInfo() : base("�d�ݹq���ù�", "�d�ݹq���ù�", EventIcon.ShowInfo, EventKey.TvInfo) { }

    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);
        if (ContinueDailyEvent)
        {
            Debug.LogWarning("�|����@");
            //�}���P�����O
        }
    }
}
*/

public class PlayPS4WihHina : DailyEvent
{
    public int CostHour = 2;
    public int addSp = -1;
    public PlayPS4WihHina() : base("�M�P�����C��", "", EventIcon.addHinaLove, EventKey.PlayPS4) { }

    protected override bool canOptionShow() { return Hina.Instance.CurrentLocation == LocationType.Home; }
    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);

        if (ContinueDailyEvent)
        {
            Hina.Instance.addHinaFavorability(1);

            yield return GameController.Instance.PassingHour(CostHour, true, EventName, DailyEventAnimationType.Hina_Game);
            Player.Instance.add_SP(addSp);
        }
    }
}
