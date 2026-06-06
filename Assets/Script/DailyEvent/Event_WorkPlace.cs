using System.Collections;
using UnityEngine;

// ==== 打工共用基底 ====
public abstract class WorkEventBase : DailyEvent
{
    protected WorkEventBase(string eventName, string description, EventIcon iconType, EventKey eventKey)
        : base(eventName, description, iconType, eventKey) { }

    protected override bool CanOptionInteractable()
    {
        return Player.Instance.FiredPenaltyDays <= 0;
    }

    protected int CalculateWage(int hours)
    {
        bool isHoliday = WeakDaysManager.Instance.isTodayHoliday();
        float multiplier = isHoliday ? 1.5f : 1.0f;
        return Mathf.RoundToInt(Player.Instance.BaseHourlyWage * hours * multiplier);
    }
}

// ==========================================
// ==== 打工事件實作 ====
// ==========================================

// 0. 上班前小睡 (限定早上)
public class WorkNap : WorkEventBase
{
    public WorkNap() : base("上班前小睡", "補個眠再開始工作(回復2SP)", EventIcon.addSp, EventKey.None) { }

    // 【新增】：限定只有早上能選
    protected override bool canOptionShow()
    {
        return Check.isCurrentDayTime(DayTime.Morning);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        yield return GameController.Instance.PassToTime(DayTime.Noon, true, EventName);
        Player.Instance.add_SP(2);

        yield return GameController.Instance.PlayDynamicDialog(
            "事件：打工_小睡後上班",
            new DynamicDialogLine("OS", "還有點時間，先趴一下......Zzz"),
            new DynamicDialogLine("OS", "精神好多了！開始努力工作！")
        );
    }
}

// 1. 摸魚 (限定中午)
public class WorkSlacking : WorkEventBase
{
    int FiredPenaltyDays = 7;
    public WorkSlacking() : base("摸魚", "輕鬆度過一天", EventIcon.skipTime, EventKey.WorkSlacking) { }

    public override string EventDescription => "輕鬆度過一天";

    protected override bool canOptionShow()
    {
        return Check.isCurrentDayTime(DayTime.Noon);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        int workHours = TimeFlowSystem.Instance.GetHoursNeededToReach(DayTime.Night);
        yield return GameController.Instance.PassToTime(DayTime.Night, true, EventName);
        Player.Instance.add_SP(10);

        int penaltyChance = Player.Instance.GetSlackingPenaltyChance();
        int roll = Random.Range(0, 100);

        if (roll < penaltyChance)
        {
            yield return GameController.Instance.PlayDynamicDialog(
                "事件：打工_摸魚做白工",
                new DynamicDialogLine("OS", "店長不在，那是不是可以摸魚一下......"),
                new DynamicDialogLine("店長", "喂！又在偷懶，扣薪水！！"),
                new DynamicDialogLine("OS", "偷懶被發現，今天沒賺到錢。")
            );
            Player.Instance.addMoney(0);
        }
        else
        {
            yield return GameController.Instance.PlayDynamicDialog(
                "事件：打工_摸魚成功",
                new DynamicDialogLine("OS", "店長不在，那是不是可以摸魚一下......"),
                new DynamicDialogLine("OS", "好耶，又水了一天")
            );
            int wage = CalculateWage(workHours);
            Player.Instance.addMoney(wage);
        }

        //yield return GameController.Instance.SwichLocation(EventName, LocationType.ShoppingStreet);
    }
}

// 2. 乖乖上班 (限定中午)
public class WorkNormal : WorkEventBase
{
    public WorkNormal() : base("乖乖上班", "本分地完成工作", EventIcon.skipTime, EventKey.None) { }

    protected override bool canOptionShow()
    {
        return Check.isCurrentDayTime(DayTime.Noon);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        int workHours = TimeFlowSystem.Instance.GetHoursNeededToReach(DayTime.Night);
        yield return GameController.Instance.PassToTime(DayTime.Night, true, EventName);
        Player.Instance.add_SP(-8);

        yield return GameController.Instance.PlayDynamicDialog(
            "事件：打工_乖乖上班",
            new DynamicDialogLine("OS", "今天也要好好的工作！"),
            new DynamicDialogLine("OS", "..."),
            new DynamicDialogLine("OS", "順利的下班了")
        );

        int wage = CalculateWage(workHours);
        Player.Instance.addMoney(wage);

        //yield return GameController.Instance.SwichLocation(EventName, LocationType.ShoppingStreet);
    }
}

// 3. 認真上班 (限定中午)
public class WorkHard : WorkEventBase
{
    public WorkHard() : base("認真上班", "努力表現自己", EventIcon.addCp, EventKey.WorkHard) { }

    public override string EventDescription => "努力表現自己";

    protected override bool canOptionShow()
    {
        return Check.isCurrentDayTime(DayTime.Noon);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        int workHours = TimeFlowSystem.Instance.GetHoursNeededToReach(DayTime.Night);
        yield return GameController.Instance.PassToTime(DayTime.Night, true, EventName);
        Player.Instance.add_SP(-10);

        int wage = CalculateWage(workHours);
        int bonusChance = Player.Instance.GetWorkHardBonusChance();
        int roll = Random.Range(0, 100);

        if (roll < bonusChance)
        {
            yield return GameController.Instance.PlayDynamicDialog(
                "事件：打工_認真獲賞識",
                new DynamicDialogLine("OS", "今天也要更加努力的工作！"),
                new DynamicDialogLine("店長", "做的不錯喔，來加薪！"),
                new DynamicDialogLine("OS", "認真工作被老闆注意到。薪水增加了。")
            );
            Player.Instance.addMoney(wage + 500);
            Player.Instance.BaseHourlyWage += 50;
        }
        else
        {
            yield return GameController.Instance.PlayDynamicDialog(
                "事件：打工_認真上班",
                new DynamicDialogLine("OS", "今天也要更加努力的工作！"),
                new DynamicDialogLine("OS", "努力認真工作後終於下班了。")
            );
            Player.Instance.addMoney(wage);
        }

        //yield return GameController.Instance.SwichLocation(EventName, LocationType.ShoppingStreet);
    }
}

// 4. 認真到加班 (限定中午)
public class WorkOvertime : WorkEventBase
{
    public WorkOvertime() : base("認真到加班", "拼命三郎就是我", EventIcon.addCp, EventKey.None) { }

    public override string EventDescription => "拼命三郎就是我";

    protected override bool canOptionShow()
    {
        return Check.isCurrentDayTime(DayTime.Noon);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        int workHours = TimeFlowSystem.Instance.GetHoursNeededToReach(DayTime.Night);
        yield return GameController.Instance.PassToTime(DayTime.Night, true, EventName);
        Player.Instance.add_SP(-12);

        int wage = CalculateWage(workHours);
        int bonusChance = Player.Instance.GetOvertimeBonusChance();
        int roll = Random.Range(0, 100);

        if (roll < bonusChance)
        {
            yield return GameController.Instance.PlayDynamicDialog(
                "事件：打工_加班大豐收",
                new DynamicDialogLine("OS", "很認真地上了班......"),
                new DynamicDialogLine("謝董事長", "唉呦小夥子，做的不錯啊！"),
                new DynamicDialogLine("謝董事長", "我叫你們店長給你加薪啊！"),
                new DynamicDialogLine("OS", "謝謝董事長！得到了獎金，而且薪水被大幅增加了。")
            );
            Player.Instance.addMoney(wage + 1500);
            Player.Instance.BaseHourlyWage += 100;
        }
        else
        {
            yield return GameController.Instance.PlayDynamicDialog(
                "事件：打工_加班",
                new DynamicDialogLine("OS", "很認真地上了班......"),
                new DynamicDialogLine("OS", "雖然沒有特別的獎勵，但也算對得起這份薪水了。"),
                new DynamicDialogLine("OS", "拖著疲憊的身體下班了......")
            );
            Player.Instance.addMoney(wage);
        }

        //yield return GameController.Instance.SwichLocation(EventName, LocationType.ShoppingStreet);
    }
}

// 5. 【全新事件】遲到上班 (限定下午)
public class WorkLate : WorkEventBase
{
    public WorkLate() : base("遲到上班", "完蛋了...薪水要減半了", EventIcon.skipTime, EventKey.None) { }

    public override string EventDescription => "完蛋了...薪水要減半了";

    protected override bool canOptionShow()
    {
        return Check.isCurrentDayTime(DayTime.Afternoon);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        int workHours = TimeFlowSystem.Instance.GetHoursNeededToReach(DayTime.Night);
        yield return GameController.Instance.PassToTime(DayTime.Night, true, EventName);

        int penaltyChance = Player.Instance.GetLatePenaltyChance();
        int roll = Random.Range(0, 100);

        if (roll < penaltyChance)
        {
            // 被懲罰：半薪 + 扣大量SP + 被罵
            Player.Instance.add_SP(-40);
            yield return GameController.Instance.PlayDynamicDialog(
                "事件：打工_遲到",
                new DynamicDialogLine("OS", "慘了，錯過上班時間了..."),
                new DynamicDialogLine("店長", "你看看現在幾點了！還知道要來啊！今天薪水扣半！"),
                new DynamicDialogLine("OS", "被狠狠訓了一頓，然後開始工作..."),
                new DynamicDialogLine("OS", "終於下班了。")
            );
        }
        else
        {
            // 不被懲罰：半薪但不扣SP
            yield return GameController.Instance.PlayDynamicDialog(
                "事件：打工_遲到_輕微",
                new DynamicDialogLine("OS", "慘了，錯過上班時間了..."),
                new DynamicDialogLine("店長", "比預定時間晚到了...算了，趕快去工作吧。"),
                new DynamicDialogLine("OS", "運氣不錯，沒被大罵一頓，但薪水還是少了一半。")
            );
        }

        int wage = CalculateWage(workHours) / 2;
        Player.Instance.addMoney(wage);

        //CrossyRoadGameController.Instance.SetTargetLocationMap(LocationType.WorkPlace);
        //yield return GameController.Instance.SwichLocation(EventName, LocationType.ShoppingStreet);
    }
}


public class LeaveWorkPlace : DailyEvent
{

    public LeaveWorkPlace() : base("下班", "", EventIcon.addSp, EventKey.None) { }

    public override string EventDescription
    {
        get
        {
            return $"去逛街";
        }
    }

    protected override bool canOptionShow()
    {
        return !Check.isCurrentDayTime(DayTime.Morning) && !Check.isCurrentDayTime(DayTime.Noon) && !Check.isCurrentDayTime(DayTime.Afternoon);
    }

    protected override bool CanOptionInteractable()
    {
        return true;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        //CrossyRoadGameController.Instance.SetTargetLocationMap(LocationType.WorkPlace);
        yield return GameController.Instance.SwichLocation(EventName, LocationType.ShoppingStreet);
    }
}
