using System;
using System.Collections;
using UnityEngine;

// === 1. 事件基底類別 (Template Method Pattern) ===
public abstract class ScheduledEvent
{
    // [設定] 統一的 Log 顏色 (例如：金色 #FFD700)
    private const string LogColor = "#FFD700";
    private const string LogPrefix = "[Schedule]";

    // 這是對外的唯一入口，負責印 Log，然後呼叫實際邏輯
    public IEnumerator Execute()
    {
        // 1. 統一印出 Log
        Debug.Log($"<color={LogColor}>{LogPrefix} {LogDescription}</color>");

        // 2. 執行子類別的具體邏輯
        yield return OnExecute();
    }

    // [必須實作] 子類別真正的執行邏輯寫在這裡
    protected abstract IEnumerator OnExecute();

    // [選擇性實作] 子類別可以覆寫這個屬性來顯示更詳細的資訊
    public virtual string LogDescription => this.GetType().Name;
}

// === 2. 播放劇情事件 ===
public class Event_PlayDialog : ScheduledEvent
{
    private string DialogTitle;
    public Event_PlayDialog(string Title)
    {
        this.DialogTitle = Title;
    }

    // 提供詳細 Log 資訊
    public override string LogDescription => $"播放劇情: {DialogTitle})";

    protected override IEnumerator OnExecute()
    {
        yield return DialogManager.Instance.PlayScenario(DialogTitle);
    }
}
/*
// === 3. 角色移動事件 ===
public class Event_MoveCharacter : ScheduledEvent
{
    private CharactorName charName;
    private LocationType targetLocation;
    private bool instantMove;

    public Event_MoveCharacter(CharactorName name, LocationType location, bool instant = true)
    {
        this.charName = name;
        this.targetLocation = location;
        this.instantMove = instant;
    }

    // 提供詳細 Log 資訊
    public override string LogDescription => $"角色移動: {charName} -> {targetLocation} (瞬移:{instantMove})";

    protected override IEnumerator OnExecute()
    {
        Charactor target = CharacterManager.Instance.GetCharacter(charName);

        if (target != null)
        {
            CharacterManager.Instance.MoveCharactor(charName, targetLocation);
        }
        else
        {
            Debug.LogError($"[Event] 移動失敗！找不到角色：{charName}");
        }
        yield break;
    }
}

*/

public class Event_DoDailyEvent : ScheduledEvent
{
    private DailyEvent dailyEvent;

    public Event_DoDailyEvent(DailyEvent dailyEvent)
    {
        this.dailyEvent = dailyEvent;
    }

    // 提供詳細 Log 資訊
    public override string LogDescription => $"執行事件{dailyEvent.EventName}";

    protected override IEnumerator OnExecute()
    {
        dailyEvent.EventEnter();
        yield break;
    }
}

// === 4. 複合事件 (Sequence) ===
public class Event_Composite : ScheduledEvent
{
    private ScheduledEvent[] events;

    public Event_Composite(params ScheduledEvent[] events)
    {
        this.events = events;
    }

    // Log 會顯示裡面有幾個子事件
    public override string LogDescription => $"複合事件序列 (包含 {events?.Length ?? 0} 個子事件)";

    protected override IEnumerator OnExecute()
    {
        foreach (var evt in events)
        {
            // 注意：這裡呼叫的是 evt.Execute()，所以子事件也會自動印出它們自己的 Log
            // 形成漂亮的樹狀 Log 結構
            if (evt != null) yield return evt.Execute();
        }
    }
}

// === 5. 條件分歧事件 (Logic) ===
public class Event_Condition : ScheduledEvent
{
    private Func<bool> condition;
    private ScheduledEvent ifTrue;
    private ScheduledEvent ifFalse;

    public Event_Condition(Func<bool> check, ScheduledEvent trueEvent, ScheduledEvent falseEvent = null)
    {
        this.condition = check;
        this.ifTrue = trueEvent;
        this.ifFalse = falseEvent;
    }

    public override string LogDescription => "執行條件判斷...";

    protected override IEnumerator OnExecute()
    {
        bool result = condition != null && condition.Invoke();
        Debug.Log($"<color=#AAAAAA>\tL 條件結果: {result}</color>"); // 額外印出判斷結果方便除錯

        if (result)
        {
            if (ifTrue != null) yield return ifTrue.Execute();
        }
        else
        {
            if (ifFalse != null) yield return ifFalse.Execute();
        }
    }
}

// === 6. 純文字 Log 事件 ===
public class Event_Log : ScheduledEvent
{
    private string message;
    public Event_Log(string msg) { this.message = msg; }

    // 直接把訊息當作描述顯示
    public override string LogDescription => $"筆記: {message}";

    protected override IEnumerator OnExecute()
    {
        // 這裡不需要做事了，因為父類別已經把 LogDescription 印出來了
        yield break;
    }
}