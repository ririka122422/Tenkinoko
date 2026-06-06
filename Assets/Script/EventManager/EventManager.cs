using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance;

    private Dictionary<EventKey, Story> _activeStories = new Dictionary<EventKey, Story>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Initilize(GameSaveData gameSaveData)
    {
        RestoreEventFromSave(gameSaveData.ActiveStoryClassNames);
    }

    // --- 1. 註冊劇情 (讓劇情進入等待佇列) ---
    public void RegisterStory(Story story)
    {
        if (story == null) return;

        // 檢查是否已經有同類型的事件在等待
        if (_activeStories.ContainsKey(story.TriggerEventKey))
        {
            Debug.LogWarning($"[EventManager] 警告：覆蓋了 {story.TriggerEventKey} 的事件。原本是 {_activeStories[story.TriggerEventKey]}，現在變成 {story}");
            _activeStories[story.TriggerEventKey] = story;
        }
        else
        {
            _activeStories.Add(story.TriggerEventKey, story);
            Debug.Log($"[EventManager] 已註冊事件：{story.TriggerEventKey} -> 劇情：{story.GetType().Name}");
        }
    }

    public IEnumerator TryExecuteStory(EventKey eventType)
    {
        if (_activeStories.ContainsKey(eventType))
        {
            Story targetStory = _activeStories[eventType];

            // A. 檢查該劇情的額外條件
            if (targetStory.OtherCondition())
            {
                Debug.Log($"[EventManager] {eventType} 條件達成，開始執行：{targetStory.StoryName}");

                // B. 移除事件
                _activeStories.Remove(eventType);

                // C. 執行劇情內容
                yield return targetStory.Display();

                // D. 註冊下一階段事件
                List<Story> nextStories = targetStory.RegisterNextEvent();
                if (nextStories != null && nextStories.Count > 0)
                {
                    foreach (Story s in nextStories) RegisterStory(s);
                }
            }
            else
            {
                // ❗ 修改這裡：條件未滿足時，播放失敗劇情，但不移除事件！
                Debug.Log($"[EventManager] {eventType} 條件未滿足，播放失敗提示。");
                yield return targetStory.DisplayFailed();
            }
        }
    }

    public bool HasSpecialEvent(EventKey eventType)
    {
        return _activeStories.ContainsKey(eventType);
    }
    public Story GetKeyEventStory(EventKey eventType)
    {
        return _activeStories[eventType];
    }

    // --- 3. 存檔系統專用功能 (Save/Load) ---

    /// <summary>
    /// [存檔用] 取得目前所有正在等待的 Story 的「完整類別名稱」
    /// </summary>
    public List<string> GetActiveStoryClassNames()
    {
        List<string> names = new List<string>();
        foreach (var story in _activeStories.Values)
        {
            // 使用 FullName 以防你有 namespace，如果沒有 namespace，Name 也可以
            // 建議存 FullName 比較保險
            names.Add(story.GetType().AssemblyQualifiedName);
            // 註：AssemblyQualifiedName 最保險，它包含類別名和組件名，確保 Type.GetType 能百分百找到它
            // 如果你的類別都在全域 namespace，用 story.GetType().Name 也可以，看你喜好。
        }
        return names;
    }

    /// <summary>
    /// [讀檔用] 清空所有事件 (讀檔前先清乾淨)
    /// </summary>
    public void ClearAllEvents()
    {
        _activeStories.Clear();
        //Debug.Log("[EventManager] 已清空所有等待中的事件");
    }

    /// <summary>
    /// [讀檔用] 從類別名稱還原 Story 物件
    /// </summary>
    public void RestoreEventFromSave(List<string> storyClassNames)
    {
        ClearAllEvents(); // 先清空

        if (storyClassNames == null) return;

        foreach (string className in storyClassNames)
        {
            // --- 反射魔法 ---
            // 1. 透過字串名稱找到 Type
            Type storyType = Type.GetType(className);

            if (storyType != null)
            {
                try
                {
                    // 2. 建立實體 (相當於 new Day_4_28_ArriveSchool())
                    Story storyInstance = (Story)Activator.CreateInstance(storyType);

                    // 3. 重新註冊
                    RegisterStory(storyInstance);
                }
                catch (Exception e)
                {
                    Debug.LogError($"[EventManager] 還原 {className} 失敗，請確認該類別是否有無參數建構子。錯誤：{e.Message}");
                }
            }
            else
            {
                Debug.LogError($"[EventManager] 找不到類別：{className}，可能是改過檔名或 namespace？");
            }
        }
    }
}

public enum EventKey
{
    // --- 系統/通用 ---
    None,       // 用於沒有特殊劇情的事件
    WakeUp,     // 剛起床
    OnNewDay,   // 換日

    // --- 街道 ---
    GoOutDoor_Home,
    GoOutDoor_School,
    AtOutDoor,
    GetInDoor,
    AtInDoor,

    // --- 霏那 ---
    HinaInfo,           // 查看霏那
    HinaEmptyInfo,       // (無霏那時)
    WakeUpHina,         // 叫霏那起床
    PlayPS4,            // 玩遊戲
    ChatWithHina,       // 睡前聊天
    MinightChack,       // 夜襲
    EmotionalPractise,  // 情緒管控
    ShowHinaPrayPanel,  // 開啟霏那祈願面板
    HinaPray,           // 霏那祈願
    BreakfastWithHina,  // 跟霏那吃早餐
    GiveHina,           // 送霏那禮物

    Bath_separate,
    Bath_Togather,

    // --- 床 ---
    BedInfo,
    SleepMore,          // 回籠覺
    GoSleep,            // 睡覺 (Action_Sleep)

    // --- 沙發 ---
    SofaInfo,
    StayHomeSofa,       // 耍廢
    StayHomeNotebook,   // 天氣委託
    MakeDinner,         // 做晚餐
    EatBento,           // 吃便當
    NoFood,

    // --- Photo ---
    PhotoInfo,

    // --- 書桌 ---
    DeskInfo,
    PC_Money,


    // --- Tv ---
    TvInfo,

    // --- 圓桌 ---
    TableInfo,
    BreakfastAlone,     // 自己吃早餐
    MakeFood,           //料理

    // --- 家門 ---
    DoorInfo_Home,
    WantLeaveHome,      // 想要出家門
    GoSchool,           // 出門上學
    GoWorkPlace,        // 出門打工
    GoPicnicFriend,     // 跟朋友野餐
    GoPicnicHina,       // 跟霏那野餐
    GoShoppingStreet_Home,// 去商店街 (出門走走)
    GoNightMarket,      // 去夜市
     // 喝西北風

    // --- 教室門 ---
    DoorInfo_School,
    SchoolSports,       // 運動
    GoShoppingStreet_School,// 去商店街 (下午)

    // --- 小薰 ---
    KaoruInfo,
    LunchWithKaoru,     // 跟薰吃午餐
    GiveKaoru,          // 送薰禮物

    // --- 餐盒 ---
    LunchSelf,          // 自己吃午餐

    // --- 鉛筆盒 ---
    SchoolNap,          // 午睡
    HaveClass,        // 上課
    AfterClass,        // 上完課

    // --- 打工 ---
    WorkSlacking,       // 摸魚
    WorkHard,           // 努力工作

    // --- 回家 ---
    GoHome,             // 直接回家


    // --- 場景抵達 (原本你定義的保留) ---
    ArriveSchool,
    ArriveHome,
    ArriveShopping,
    ArriveNightMarket,
    ArriveWorkPlace,

    StaySchool,
    StayHome,
    StayShopping,
    StayNightMarket,
    StayWorkPlace,

    LeaveSchool,
    LeaveHome,
    LeaveShopping,
    LeaveNightMarket,
    LeaveWorkPlace,
}