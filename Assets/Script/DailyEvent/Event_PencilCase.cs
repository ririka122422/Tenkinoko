using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;


public class LunchSelf : DailyEvent
{
    public int CostHour = 1;
    public int addSp = -1;
    public LunchSelf() : base("自己吃午餐", "前往下一個時段", EventIcon.addSp, EventKey.LunchSelf) { }

    protected override bool canOptionShow()
    {
        return Kaoru.Instance.CurrentLocation != LocationType.School;
    }
    protected override bool CanOptionInteractable()
    {
        return TimeFlowSystem.Instance.CurrentDayTime == DayTime.Noon;
    }
    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);
        if (ContinueDailyEvent)
        {
            Player.Instance.add_SP(addSp);
            yield return GameController.Instance.PassingHour(CostHour, true, EventName);
            yield return DialogManager.Instance.PlayScenario("事件：學校自己吃午餐結束");
            //CostSP
        }
    }
}
public class SchoolNap : DailyEvent
{
    public int CostHour = 1;
    public int addSp = 2;
    public SchoolNap() : base("小睡", "", EventIcon.addSp, EventKey.SchoolNap) { }

    public override string EventDescription
    {
        get
        {
            return $"回復{addSp}SP";
        }
    }
    protected override bool canOptionShow()
    {
        return Check.isCurrentDayTime(DayTime.Morning);
    }
    protected override bool CanOptionInteractable()
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.GetCurrentDayTime();
        DayTime NextDayTime = TimeFlowSystem.Instance.GetDayTimeAfterHour(CostHour);
        return
            NextDayTime != DayTime.Midnight || currentDayTime != DayTime.Midnight;
    }
    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);

        if (ContinueDailyEvent)
        {
            Player.Instance.add_SP(addSp);
            yield return GameController.Instance.PassToTime(DayTime.Noon, true, "睡了一會兒");
        }
    }
}


public class SkipClass : DailyEvent
{
    public int recoverSp = 2;

    public SkipClass() : base("翹課", "直接到下午，回復2SP", EventIcon.addSp, EventKey.None) { }

    public override string EventDescription
    {
        get
        {
            return $"反正老師也不會發現... 回復{recoverSp}體力";
        }
    }

    protected override bool canOptionShow()
    {
        return Check.isCurrentDayTime(DayTime.Noon) || Check.isCurrentDayTime(DayTime.Afternoon);
    }

    protected override bool CanOptionInteractable()
    {
        return true;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        // 1. 播放動態劇本
        yield return GameController.Instance.PlayDynamicDialog(
            EventName,
            new DynamicDialogLine("OS", "你偷偷溜出教室，找個安靜的地方小睡了一會。"),
            new DynamicDialogLine("OS", $"體力回復了 {recoverSp} 點。")
        );

        // 2. 數值變動
        Player.Instance.add_SP(recoverSp);

        if(Check.isCurrentDayTime(DayTime.Noon))
            yield return GameController.Instance.PassToTime(DayTime.Afternoon, true, EventName); 
        else if (Check.isCurrentDayTime(DayTime.Afternoon))
            yield return GameController.Instance.PassToTime(DayTime.Night, true, EventName);

        // 翹課後通常還是留在學校（或是你想改為回家也可以）
        yield return GameController.Instance.PlayDynamicDialog(
            "學校",
            new DynamicDialogLine("OS", "醒來時，下課鐘聲剛好響起。")
        );
        /*
        if (Check.isCurrentDayTime(DayTime.Night))
        {
            yield return GameController.Instance.SwichLocation(EventName ,LocationType.ShoppingStreet);
        }*/
    }
}

public class LeaveSchool : DailyEvent
{

    public LeaveSchool() : base("離開學校", "", EventIcon.addSp, EventKey.None) { }

    public override string EventDescription
    {
        get
        {
            return $"回家吧...";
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
        yield return GameController.Instance.SwichLocation(EventName, LocationType.ShoppingStreet);
    }
}


// ==========================================
// 1. 上課主目錄 (改寫原本的 School_HaveClass)
// ==========================================
public class School_HaveClass : DailyEvent
{
    private List<DailyEvent> subTopics;

    public School_HaveClass() : base("上課", "選擇今天要上的課程", EventIcon.addCp, EventKey.HaveClass)
    {
        // 在建構子時就把子選項實例化
        subTopics = new List<DailyEvent>
        {
            // 中午
            new ClassTopic_LoveAndLit(),
            new ClassTopic_NatureAndWeather(),  // canOptionShow = false，保留程式碼但不顯示
            new ClassTopic_Humanities(),
            new ClassTopic_Entrepreneurship(),

            // 下午
            new ClassTopic_PE(),
            new ClassTopic_FieldTrip(),          // canOptionShow = false，保留程式碼但不顯示
            new ClassTopic_FoodScience(),

            new ClassTopic_Cancel()
        };
    }

    protected override bool canOptionShow()
    {
        return Check.isCurrentDayTime(DayTime.Noon) || Check.isCurrentDayTime(DayTime.Afternoon);
    }

    public override bool isHighlightEvent
    {
        get
        {
            if (subTopics != null)
            {
                foreach (var topic in subTopics)
                {
                    if (topic.isHighlightEvent) return true;
                }
            }
            return base.isHighlightEvent;
        }
    }

    public override string EventDescription
    {
        get
        {
            if (Check.isTooLate(3)) return "時間有點太晚了......";
            else return "選擇今天要上的課程";
        }
    }


    protected override IEnumerator OnExecuteEffect()
    {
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
// 2. 課程基底類別 (把共同的結尾邏輯寫在這裡)
// ==========================================
public abstract class ClassTopic_NoonBase : DailyEvent
{
    public int costHour = 3;
    public int costSp = 2;
    public int addCp = 2; // 預設增加的魅力值 (保留原本上課的功能)

    public ClassTopic_NoonBase(string name, string desc, EventIcon icon, EventKey key) : base(name, desc, icon, key) { }

    public override string EventDescription
    {
        get
        {
            if (!Check.havePlayerSp(costSp)) return "SP不足...";
            return base.EventDescription;
        }
    }

    protected override bool canOptionShow() { return Check.isCurrentDayTime(DayTime.Noon); }

    protected override bool CanOptionInteractable()
    {
        return Check.havePlayerSp(costSp);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        // 1. 扣除共通花費
        Player.Instance.add_SP(-costSp);
        Player.Instance.add_CP(addCp);

        // 2. 執行各個課程專屬的動態劇本與邏輯
        yield return PlayClassDialog();

        // 3. 執行共同的結尾邏輯 (播動畫、過時間、回首頁)
        yield return GameController.Instance.PassToTime(DayTime.Afternoon, true, EventName);
        //yield return DialogManager.Instance.PlayScenario("事件：學校上課結束");

        // 1. 播放動態劇本
        yield return GameController.Instance.PlayDynamicDialog(
            EventName,
            new DynamicDialogLine("OS", "上午的課結束了..."),
            new DynamicDialogLine("OS", "接下來要...")
        );
        yield return EventManager.Instance.TryExecuteStory(EventKey.AfterClass);
    }

    // 強制子類別必須實作這個方法來播放自己的劇本
    protected abstract IEnumerator PlayClassDialog();
}

public class HaveFood : DailyEvent
{
    public static int CostMoney = 150;
    public static int recoverSp = 3;
    public int costHour = 1; // 假設吃午餐花費 1 小時

    public HaveFood() : base("吃午餐", $"休息一下。花費 {CostMoney} 元", EventIcon.addSp, EventKey.None) { }

    protected override bool canOptionShow()
    {
        return TimeFlowSystem.Instance.CurrentClockHour == 10 || TimeFlowSystem.Instance.CurrentClockHour == 14;
    }

    public override string EventDescription
    {
        get
        {
            if (Check.havePlayerMoney(CostMoney))
            {
                return $"+回復{recoverSp}體力";
            }
            else
            {
                return "餘額不足";
            }
        }
    }

    protected override bool CanOptionInteractable()
    {
        return Check.havePlayerMoney(CostMoney);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        // 1. 扣除金錢與恢復體力
        // (請確認 Player.Instance 中扣除金錢的實際方法名稱，這裡假設為 AddMoney)
        Player.Instance.addMoney(-CostMoney);
        Player.Instance.add_SP(recoverSp);

        // 2. 播放動態對話，給予玩家文字回饋
        yield return GameController.Instance.PlayDynamicDialog(
            $"{EventName}",
            new DynamicDialogLine("OS", "在學校附近吃了些東西，並休息了一會兒...")
        );

        // 3. 推進時間，並播放日常過場動畫
        // 傳入 true 觸發 GameController 中的時間流逝動畫 (時鐘轉場與淡入淡出)
        yield return GameController.Instance.PassingHour(costHour, true, EventName);
    }
}

public abstract class ClassTopic_AfternoonBase : DailyEvent
{
    public int costSp = 3;

    public ClassTopic_AfternoonBase(string name, string desc, EventIcon icon, EventKey key) : base(name, desc, icon, key) { }

    public override string EventDescription
    {
        get
        {
            if (!Check.havePlayerSp(costSp)) return "SP不足...";
            return base.EventDescription;
        }
    }

    protected override bool canOptionShow() { return Check.isCurrentDayTime(DayTime.Afternoon); }

    protected override bool CanOptionInteractable()
    {
        return Check.havePlayerSp(costSp);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        // 1. 扣除共通花費
        Player.Instance.add_SP(-costSp);

        // 2. 執行各個課程專屬的動態劇本與邏輯
        yield return PlayClassDialog();

        // 3. 執行共同的結尾邏輯 (播動畫、過時間、回首頁)
        yield return GameController.Instance.PassToTime(DayTime.Night, true, EventName);
        yield return EventManager.Instance.TryExecuteStory(EventKey.AfterClass); yield return GameController.Instance.PlayDynamicDialog(
            EventName,
            new DynamicDialogLine("OS", "終於上完課了。"),
            new DynamicDialogLine("OS", "回家前隨便晃晃吧。")
        );
        //CrossyRoadGameController.Instance.SetTargetLocationMap(LocationType.School);
        //yield return GameController.Instance.SwichLocation(EventName, LocationType.ShoppingStreet);
    }

    // 強制子類別必須實作這個方法來播放自己的劇本
    protected abstract IEnumerator PlayClassDialog();
}
// ==========================================
// 3. 各個具體課程選項
// ==========================================

// --- 愛情與文學 ---
public class ClassTopic_LoveAndLit : ClassTopic_NoonBase
{
    public ClassTopic_LoveAndLit() : base("愛情與文學", "探討文學中的愛情觀。", EventIcon.addCp, EventKey.None) { }

    public override string EventDescription
    {
        get
        {
            if (!Check.havePlayerSp(costSp)) return "SP不足...";
            return "探討文學中的愛情觀。";
        }
    }

    protected override IEnumerator PlayClassDialog()
    {
        Player.Instance.ClassCount_LoveAndLit++;
        yield return GameController.Instance.PlayDynamicDialog(
            EventName,
            new DynamicDialogLine("OS", "這堂課深入探討了古今中外文學作品中的愛情描寫..."),
            new DynamicDialogLine("OS", $"對於情感的理解似乎加深了。(累計修課：{Player.Instance.ClassCount_LoveAndLit} 次)")
        );
    }
}
// --- 人文科學 ---
public class ClassTopic_Humanities : ClassTopic_NoonBase
{
    public ClassTopic_Humanities() : base("人文科學", "探究人類社會與文化發展。", EventIcon.addCp, EventKey.None) { }

    protected override IEnumerator PlayClassDialog()
    {
        Player.Instance.ClassCount_Humanities++;
        yield return GameController.Instance.PlayDynamicDialog(
            EventName,
            new DynamicDialogLine("OS", "課程內容涵蓋了歷史、哲學與社會學..."),
            new DynamicDialogLine("OS", $"思考方式變得更加多元了。(累計修課：{Player.Instance.ClassCount_Humanities} 次)")
        );
    }
}

// --- 自然與天氣 (隱藏，保留程式碼) ---
public class ClassTopic_NatureAndWeather : ClassTopic_NoonBase
{
    public ClassTopic_NatureAndWeather() : base("自然與天氣", "研究氣象變化與自然法則。", EventIcon.addCp, EventKey.None) { }

    protected override bool canOptionShow() { return false; }

    protected override IEnumerator PlayClassDialog()
    {
        yield return GameController.Instance.PlayDynamicDialog(
            EventName,
            new DynamicDialogLine("OS", "教授詳細講解了氣流與降雨的成因..."),
            new DynamicDialogLine("OS", "學到了許多關於天氣的知識。")
        );
    }
}

// --- 創業概論 ---
public class ClassTopic_Entrepreneurship : ClassTopic_NoonBase
{
    public ClassTopic_Entrepreneurship() : base("創業概論", "學習商業思維與職場應對技巧。", EventIcon.addCp, EventKey.None) { }

    public override string EventDescription
    {
        get
        {
            if (!Check.havePlayerSp(costSp)) return "SP不足...";
            return "學習商業思維與職場應對技巧。";
        }
    }

    protected override IEnumerator PlayClassDialog()
    {
        Player.Instance.ClassCount_Entrepreneurship++;
        int slacking = Player.Instance.GetSlackingPenaltyChance();
        int workHard = Player.Instance.GetWorkHardBonusChance();
        int overtime = Player.Instance.GetOvertimeBonusChance();
        int late = Player.Instance.GetLatePenaltyChance();
        yield return GameController.Instance.PlayDynamicDialog(
            EventName,
            new DynamicDialogLine("OS", "課程講解了職場倫理、時間管理與商業提案技巧..."),
            new DynamicDialogLine("OS", $"對工作節奏有了新的認識。(累計修課：{Player.Instance.ClassCount_Entrepreneurship} 次)")
            //new DynamicDialogLine("OS", $"摸魚被抓機率：{slacking}%　遲到被罵機率：{late}%\n認真獲賞機率：{workHard}%　加班大獎機率：{overtime}%")
        );
    }
}


// --- 體育 (受天氣影響) ---
public class ClassTopic_PE : ClassTopic_AfternoonBase
{
    public ClassTopic_PE() : base("體育", "活動筋骨 (受天氣影響)。", EventIcon.addSp, EventKey.None) { }

    protected override IEnumerator PlayClassDialog()
    {
        // 利用我們剛寫好的 Check 來判斷天氣
        if (Check.isCurrentWeather(WeatherType.Rainy) || Check.isCurrentWeather(WeatherType.Typhoon))
        {
            yield return GameController.Instance.PlayDynamicDialog(
                EventName,
                new DynamicDialogLine("OS", "因為天氣不佳，只能在室內進行簡單的體能訓練..."),
                new DynamicDialogLine("OS", "鍛鍊效果差強人意。")
            );
            Player.Instance.addMaxSp(1);
        }
        else
        {
            yield return GameController.Instance.PlayDynamicDialog(
                EventName,
                new DynamicDialogLine("OS", "在戶外盡情地揮灑汗水！"),
                new DynamicDialogLine("OS", "感覺體能變得更好了！")
            // 未來可在這新增：Player.Instance.MaxSP += 1 等邏輯
            );
            Player.Instance.addMaxSp(2);
        }
    }
}


// --- 實地考察 (隱藏，保留程式碼) ---
public class ClassTopic_FieldTrip : ClassTopic_AfternoonBase
{
    public ClassTopic_FieldTrip() : base("實地考察", "離開教室，實際走訪觀察。", EventIcon.addCp, EventKey.None) { }

    protected override bool canOptionShow() { return false; }

    protected override IEnumerator PlayClassDialog()
    {
        if (Check.isCurrentWeather(WeatherType.Rainy) || Check.isCurrentWeather(WeatherType.Typhoon))
        {
            yield return GameController.Instance.PlayDynamicDialog(
                EventName,
                new DynamicDialogLine("OS", "惡劣的天氣讓考察變得非常困難，弄得全身濕透..."),
                new DynamicDialogLine("OS", "不過也算是難得的經驗。")
            );
        }
        else
        {
            yield return GameController.Instance.PlayDynamicDialog(
                EventName,
                new DynamicDialogLine("OS", "天氣晴朗，實地考察進行得非常順利！"),
                new DynamicDialogLine("OS", "收集到了豐富的考察資料。")
            );
        }
    }
}

// --- 食品科學 ---
public class ClassTopic_FoodScience : ClassTopic_AfternoonBase
{
    public ClassTopic_FoodScience() : base("食品科學", "學習食材特性與烹飪理論。", EventIcon.addCp, EventKey.None) { }

    public override string EventDescription
    {
        get
        {
            if (!Check.havePlayerSp(costSp)) return "SP不足...";
            return "學習食材特性與烹飪理論。";
        }
    }

    protected override IEnumerator PlayClassDialog()
    {
        Player.Instance.ClassCount_FoodScience++;
        int reduction = Player.Instance.GetCookingDifficultyReduction();
        yield return GameController.Instance.PlayDynamicDialog(
            EventName,
            new DynamicDialogLine("OS", "課程詳細講解了各種食材的特性與最佳烹調方式..."),
            new DynamicDialogLine("OS", $"對料理的理解加深了。(累計修課：{Player.Instance.ClassCount_FoodScience} 次，料理難度降低：{reduction})")
        );
    }
}

// ==========================================
// 4. 取消/返回選項
// ==========================================
public class ClassTopic_Cancel : DailyEvent
{
    public ClassTopic_Cancel() : base("返回", "先不要上課好了。", EventIcon.noIcon, EventKey.None) { }

    protected override bool canOptionShow() { return true; }
    protected override bool CanOptionInteractable() { return true; }

    protected override IEnumerator OnExecuteEffect()
    {
        // 什麼都不做，直接將控制權還給玩家
        yield break;
    }
}
