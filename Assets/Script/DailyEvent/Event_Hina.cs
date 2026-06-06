using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


//霏那基本
public class HinaInfo : DailyEvent
{
    public HinaInfo() : base("查看霏那", "霏那的狀態", EventIcon.ShowInfo, EventKey.HinaInfo) { }

    protected override IEnumerator OnExecuteEffect()
    {
        // 每次點擊時抓取最新狀態
        HinaHomeState currentState = Hina.Instance.currentHomeState;
        HinaMood currentMood = Hina.Instance.CurrentMood;
        int hinaSp = Hina.Instance.HinaSp;

        bool continueDailyEvent = false;
        yield return TryRunSpecialEvent(r => continueDailyEvent = r);

        if (continueDailyEvent)
        {
            // 取得動態生成的敘述文字
            string description = GetHinaDynamicDescription(currentState, currentMood, hinaSp);

            // 💡 直接使用動態對話，捨棄 PlayScenario，省去寫大量 TXT 腳本的麻煩！
            yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
                new DynamicDialogLine("OS", description)
            );
        }
    }

    /// <summary>
    /// 動態組合霏那的狀態敘述
    /// </summary>
    public string GetHinaDynamicDescription(HinaHomeState state, HinaMood mood, int sp)
    {
        // 1. 不在家的狀況
        if (state == HinaHomeState.NotHome)
        {
            return "什麼也不知道，霏那現在不在家。";
        }

        // 2. 睡覺的狀況
        if (state == HinaHomeState.sleep)
        {
            if (sp <= 5) return "霏那累壞了，正在熟睡中。";
            else return "霏那正在安穩地睡覺。";
        }

        // 3. 醒著的狀況：先決定「體力文字」
        string spText = "";
        if (sp <= 5)
        {
            spText = "看起來隨時都會睡著";
        }
        else if (sp <= 10)
        {
            spText = "看起來沒什麼精神";
        }
        else
        {
            spText = "精神看起來很好";
        }

        // 4. 根據「情緒」將文字組合起來
        switch (mood)
        {
            // 正向情緒
            case HinaMood.Excited:
            case HinaMood.Happy:
            case HinaMood.Confident:
                return $"霏那心情似乎非常不錯。{spText}。";

            // 一般情緒
            case HinaMood.Normal:
            case HinaMood.Calm:
            case HinaMood.Bored:
                return $"霏那表情平靜，{spText}。";

            // 負面情緒
            case HinaMood.Sad:
            case HinaMood.Angry:
            case HinaMood.Anxious:
            case HinaMood.Disgusted:
                return $"霏那看起來心情不太好，而且{spText}。";

            // 特殊情緒 (給予更生動的獨立敘述)
            case HinaMood.Ashamed:
                return $"霏那滿臉通紅，似乎羞恥得想找個洞鑽進去，{spText}。";

            case HinaMood.Shy:
                return $"霏那的眼神有些躲閃，顯得很害羞，而且{spText}。";

            case HinaMood.Horny:
                return $"霏那用充滿水霧的眼神看著你，氣氛有些曖昧...她{spText}。";

            case HinaMood.Scared:
                return $"霏那瑟瑟發抖，看起來非常害怕，並且{spText}。";

            // 防呆預設值
            default:
                return $"霏那正在發呆，{spText}。";
        }
    }
}
public class HinaSaveWorld : DailyEvent
{
    public int CostHinaSp = 8; // 祈願依然需要消耗霏那體力

    // 預設為 Highlight (高亮) 事件，吸引玩家點擊
    public HinaSaveWorld() : base("拯救世界！", "霏那似乎有話想說...", EventIcon.addHinaLove, EventKey.None, true) { }


    protected override bool CanOptionInteractable()
    {
        int moisture = WeatherManager.Instance.MoistureContent;
        bool isWeatherAbnormal = moisture > 1200 || moisture < 800; // 天氣失常條件

        return Player.Instance.CurrentLocation == LocationType.Home &&
               Hina.Instance.CurrentLocation == LocationType.Home &&
               Hina.Instance.currentHomeState != HinaHomeState.sleep &&
               Hina.Instance.HinaSp >= 18 &&
               isWeatherAbnormal;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        // 霏那主動發起對話
        yield return GameController.Instance.PlayDynamicDialog(
            $"{EventName}",
            new DynamicDialogLine("霏那", "現在天氣實在太糟了，讓我試著改變天氣吧！")
        );

        // 1. 抓取新的祈願面板實例
        HinaPrayGameManager gameManager = HinaPrayGameManager.Instance;
        if (gameManager == null)
        {
            Debug.LogError("場景中找不到 HinaPrayGameManager！");
            yield break;
        }

        // 2. 開啟小遊戲並等待玩家選擇結束
        gameManager.OpenGame();
        yield return new WaitUntil(() => gameManager.IsGameFinished == true);

        // 3. 取得玩家選擇的結果
        WeatherType selectTargetWeather = gameManager.SelectedTargetWeather;

        // 如果玩家不是選取消
        if (selectTargetWeather != WeatherType.Null && selectTargetWeather != WeatherType.NoChange)
        {
            Hina.Instance.AddHinaSp(-CostHinaSp);

            WeatherType finalWeather = gameManager.FinalResultWeather;
            bool isSuccess = gameManager.IsSuccess;
            WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

            Debug.Log($"玩家祈求: {selectTargetWeather} | 實際抽中: {finalWeather}");

            // 4. 根據成功與否播放劇情
            if (isSuccess)
            {
                yield return GameController.Instance.PlayScenario("事件：改變天氣_成功");
            }
            else
            {
                if (finalWeather == currentWeather)
                    yield return GameController.Instance.PlayScenario("事件：改變天氣_失敗相同天氣");
                else
                    yield return GameController.Instance.PlayScenario("事件：改變天氣_失敗不同天氣");
            }

            // 5. 改變成抽籤出來的最終天氣
            yield return GameController.Instance.ChangeWeatherTo(finalWeather);
        }
    }
}
public class WakeHina : DailyEvent
{
    public int CostSp = 1;
    WakeHinaResault wakeHinaResault = WakeHinaResault.Fail;

    public WakeHina() : base("叫霏那起床", "要小心翼翼", EventIcon.addHinaLove, EventKey.WakeUpHina) { }

    public override string EventDescription
    {
        get
        {
            if (Player.Instance.SP < CostSp)
                return "SP不足...";
            else
                return "要小心翼翼";
        }
    }

    protected override bool canOptionShow()
    {
        return Hina.Instance.CurrentLocation == LocationType.Home &&
               Hina.Instance.currentHomeState == HinaHomeState.sleep;
    }

    protected override bool CanOptionInteractable()
    {
        return Player.Instance.SP >= Math.Abs(CostSp);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);

        if (ContinueDailyEvent)
        {
            // 呼叫小遊戲
            WakeHinaGame gameController = WakeHinaGame.Instance;
            if (gameController != null)
            {
                gameController.OpenGame();
                gameController.OnGameFinishResult += OnGameFinish;

                // 暫停協程，直到小遊戲的 UI 演出結束且面板關閉
                yield return new WaitUntil(() => gameController.IsGameFinished == true);

                // ==========================================
                // === 戲外結算：根據遊戲結果改變霏那數值與狀態 ===
                // ==========================================
                switch (wakeHinaResault)
                {
                    case WakeHinaResault.Happy:
                        Hina.Instance.addHinaFavorability(5);
                        yield return GameController.Instance.ImproveHinaMood();
                        Hina.Instance.WakeUpHina(2);
                        break;

                    case WakeHinaResault.Angry:
                        Hina.Instance.addHinaFavorability(-2);
                        yield return GameController.Instance.WorsenHinaMood();
                        Hina.Instance.WakeUpHina(2);
                        break;

                    case WakeHinaResault.Fail:
                    case WakeHinaResault.GiveUp:
                        Hina.Instance.ChangeState(HinaHomeState.sleep);
                        break;
                }

                // 扣除玩家體力
                Player.Instance.add_SP(-CostSp);
            }
        }
    }

    private void OnGameFinish(WakeHinaResault result)
    {
        WakeHinaGame.Instance.OnGameFinishResult -= OnGameFinish;
        this.wakeHinaResault = result;
    }
}
// ==========================================
// 主目錄：半夜檢查
// ==========================================
public class Hina_MinightChack : DailyEvent
{
    private List<DailyEvent> subTopics;

    public Hina_MinightChack() : base("半夜檢查", "霏那似乎睡得很不安穩...", EventIcon.ShowInfo, EventKey.MinightChack)
    {
        // 初始化子選項
        subTopics = new List<DailyEvent>
        {
            new MidnightCheck_Sneak(),
            new MidnightCheck_Sleep()
        };
    }

    protected override IEnumerator OnExecuteEffect()
    {
        // 簡單的對話演出
        yield return GameController.Instance.PlayDynamicDialog(
            $"{EventName}",
            new DynamicDialogLine("OS", "......深夜了。"),
            new DynamicDialogLine("OS", "霏那似乎有些動靜。")
        );
        // 打開子選項面板
        GameController.Instance.ShowDailyEventSelectPanel(EventName, subTopics, CharactorName.Hina, CanClosePanel:false);

        DailyEvent selectedSubEvent = null;
        bool isMenuClosed = false;

        UnityAction<DailyEvent> selectAction = (evt) => selectedSubEvent = evt;
        UnityAction closeAction = () => isMenuClosed = true;

        DailyEventPanel.Instance.OnEventSelected += selectAction;
        DailyEventPanel.Instance.OnClosePanel += closeAction;
        yield return new WaitUntil(() => isMenuClosed);
        DailyEventPanel.Instance.OnEventSelected -= selectAction;
        DailyEventPanel.Instance.OnClosePanel -= closeAction;

        // 由父協程直接接手執行子事件，避免開新協程造成時序錯亂
        if (selectedSubEvent != null)
        {
            yield return selectedSubEvent.EventEnter();
        }
    }
}

// ==========================================
// 子選項 1：偷偷摸摸 (原本的夜襲邏輯)
// ==========================================
public class MidnightCheck_Sneak : DailyEvent
{
    public MidnightCheck_Sneak() : base("偷偷摸摸", "想做些甚麼...?", EventIcon.addHinaLove, EventKey.None) { }

    protected override IEnumerator OnExecuteEffect()
    {
        bool ContinueDailyEvent = false;
        yield return TryRunSpecialEvent(r => ContinueDailyEvent = r);

        if (ContinueDailyEvent)
        {
            Debug.Log("夜襲中...");

            // 1. 呼叫 Hina_HGame 並等待玩家遊玩
            Hina_HGame gameController = Hina_HGame.Instance;
            if (gameController != null)
            {
                gameController.OpenGame();
                // 暫停協程，直到玩家在小遊戲中按下 ExitGame 讓 IsGameFinished 變成 true
                yield return new WaitUntil(() => gameController.IsGameFinished == true);
                Hina.Instance.AddPressure(-30);
            }
            else
            {
                Debug.LogWarning("場景中找不到 Hina_HGame 實例！");
            }
        }
        Debug.Log("夜襲結束");
    }
}

// ==========================================
// 子選項 2：乖乖回去睡覺 (放棄夜襲，直接睡覺)
// ==========================================
public class MidnightCheck_Sleep : DailyEvent
{
    public MidnightCheck_Sleep() : base("乖乖睡覺", "", EventIcon.noIcon, EventKey.None) { }

    protected override IEnumerator OnExecuteEffect()
    {
        // 簡單的對話演出
        yield return GameController.Instance.PlayDynamicDialog(
            $"{EventName}",
            new DynamicDialogLine("OS", "你替霏那蓋好被子，決定乖乖回房間睡覺。")
        );
    }
}


public class ChatWihHina : DailyEvent
{
    // 1. 將子選項清單拉出來作為類別的變數
    private List<DailyEvent> subTopics;

    // 目錄本身不耗時、不耗SP
    public ChatWihHina() : base("聊天", "聊甚麼好呢?", EventIcon.addHinaLove, EventKey.ChatWithHina)
    {
        // 2. 在建構子時就先把子選項實例化
        subTopics = new List<DailyEvent>
        {
            new ChatTopic_DailyLife(),
            //new ChatTopic_WeatherControl(),
            new ChatTopic_AboutHina(),
            //new ChatTopic_Praise(),
            new ChatTopic_hChat(),
            //new ChatTopic_Cancel()
        };
    }

    // 3. 覆寫 isHighlightEvent，動態檢查子選項的狀態
    public override bool isHighlightEvent
    {
        get
        {
            if (subTopics != null)
            {
                foreach (var topic in subTopics)
                {
                    // 只要有任何一個子選項是高亮狀態，主選項就高亮
                    if (topic.isHighlightEvent)
                        return true;
                }
            }
            return base.isHighlightEvent;
        }
    }

    protected override bool canOptionShow() { return Hina.Instance.CurrentLocation == LocationType.Home; }

    protected override bool CanOptionInteractable()
    {
        // 只要霏那沒在睡覺就可以點擊打開目錄
        return Hina.Instance.currentHomeState != HinaHomeState.sleep;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        // 4. 直接傳入已經建立好的 subTopics
        GameController.Instance.ShowDailyEventSelectPanel(EventName, subTopics, CharactorName.Hina);

        DailyEvent selectedSubEvent = null;
        bool isMenuClosed = false;

        UnityAction<DailyEvent> selectAction = (evt) => selectedSubEvent = evt;
        UnityAction closeAction = () => isMenuClosed = true;

        DailyEventPanel.Instance.OnEventSelected += selectAction;
        DailyEventPanel.Instance.OnClosePanel += closeAction;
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
// 選項 1：聊日常 (平均、減壓)
// ==========================================
public class ChatTopic_DailyLife : DailyEvent
{
    int costHour = 1;
    int costSp = -1;

    public ChatTopic_DailyLife() : base("聊日常", "隨便聊聊今天發生的事。", EventIcon.addHinaLove, EventKey.None) { }
    public override string EventDescription
    {
        get
        {
            HinaHomeState hinaHomeState = Hina.Instance.currentHomeState;
            int playerSp = Player.Instance.SP;
            if (playerSp < costSp)
            {
                return "SP不足...";
            }
            else if (Hina.Instance.HinaSp <= 0)
            {
                return "霏那太累了";
            }
            else
            {
                return "隨便聊聊今天發生的事";
            }
        }
    }
    protected override bool canOptionShow() { return true; }
    protected override bool CanOptionInteractable() { return Player.Instance.SP >= Math.Abs(costSp); }

    protected override IEnumerator OnExecuteEffect()
    {
        // 1. 扣除花費
        Player.Instance.add_SP(costSp);

        // 3. 機率判定情緒 (0~99)
        int roll = UnityEngine.Random.Range(0, 100);
        DailyEventAnimationType animType = DailyEventAnimationType.Hina_Cool;

        int chatBonus = Player.Instance.GetChatFavBonus();
        if (roll < 65)// 65% 情緒變好
        {
            int favGain = 5 + chatBonus;
            Hina.Instance.AddPressure(-7);
            Hina.Instance.addHinaFavorability(favGain);
            yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
                new DynamicDialogLine("OS", "你們悠閒地聊著日常瑣事...\n霏那聽得很開心，情緒變好了！")
            );
            yield return GameController.Instance.ImproveHinaMood();
            animType = DailyEventAnimationType.Hina_Laugh;
        }
        else if (roll < 90)// 25% 情緒不變
        {
            int favGain = 3 + chatBonus;
            Hina.Instance.AddPressure(-5);
            Hina.Instance.addHinaFavorability(favGain);
            yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
                new DynamicDialogLine("OS", "你們悠閒地聊著日常瑣事...\n霏那平靜地聽你說話。")
            );
            animType = DailyEventAnimationType.Hina_Idle;
        }
        else// 10% 情緒變差
        {
            yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
                new DynamicDialogLine("OS", $"你們聊著日常瑣事...\n似乎聊到了無聊的話題，霏那情緒有點變差。")
            );
            yield return GameController.Instance.WorsenHinaMood();
            animType = DailyEventAnimationType.Hina_NotGood;
        }

        yield return GameController.Instance.PassingHour(costHour, true, EventName, animType);

    }
}

// ==========================================
// 選項 2：討論天氣控制 (加強能力)
// ==========================================
/*
public class ChatTopic_WeatherControl : DailyEvent
{
    int costHour = 1;
    int costSp = -1;

    public ChatTopic_WeatherControl() : base("討論天氣控制", "進行專業的能力探討。", EventIcon.addHinaLove, EventKey.None) { }
    public override string EventDescription
    {
        get
        {
            HinaHomeState hinaHomeState = Hina.Instance.currentHomeState;
            int playerSp = Player.Instance.SP;
            if (playerSp < costSp)
            {
                return "SP不足...";
            }
            else if (Hina.Instance.HinaSp <= 0)
            {
                return "霏那太累了";
            }
            else
            {
                return "進行專業的能力探討";
            }
        }
    }
    protected override bool canOptionShow() { return true; }
    protected override bool CanOptionInteractable() { return Player.Instance.SP >= Math.Abs(costSp); }

    protected override IEnumerator OnExecuteEffect()
    {
        Player.Instance.add_SP(costSp);

        // 固定數值變化：+5 壓力, +2 天氣控制能力值
        Hina.Instance.Pressure += 5;
        Hina.Instance.AddHinaAbilityValues(2);

        int roll = UnityEngine.Random.Range(0, 100);
        //string moodResultMsg;

        if (roll < 25)
        {
            GameController.Instance.ImproveHinaMood();
            //moodResultMsg = "討論很順利，霏那覺得獲益良多，情緒變好了！";
        }
        else if (roll < 50)
        {
            //moodResultMsg = "進行了平淡的學術討論。";
        }
        else
        {
            // 50% 情緒變差
            GameController.Instance.WorsenHinaMood();
            //moodResultMsg = "太過複雜的討論讓霏那覺得頭痛，情緒變差了。";
        }

        yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
            new DynamicDialogLine("OS", "你們認真探討了關於控制天氣的理論...")
        );

        yield return GameController.Instance.PassingHour(costHour, false, EventName);
    }
}
*/

// ==========================================
// 選項 3：聊霏那 (賭博性質)
// ==========================================
public class ChatTopic_AboutHina : DailyEvent
{
    int costHour = 1;
    int costSp = 1;

    public ChatTopic_AboutHina() : base("聊霏那", "探問關於她自己的事情。", EventIcon.addHinaLove, EventKey.None) { }
    public override string EventDescription
    {
        get
        {
            HinaHomeState hinaHomeState = Hina.Instance.currentHomeState;
            int playerSp = Player.Instance.SP;
            if (playerSp < costSp)
            {
                return "SP不足...";
            }
            else if (Hina.Instance.HinaSp <= 0)
            {
                return "霏那太累了";
            }
            else
            {
                return "探問關於她自己的事情？";
            }
        }
    }
    public override bool isHighlightEvent { get => HaveSpatialTalk(); }
    protected override bool canOptionShow() { return true; }
    protected override bool CanOptionInteractable() { return Player.Instance.SP >= costSp; }

    protected override IEnumerator OnExecuteEffect()
    {
        if (!DialogManager.Instance.HasPlayedScript("聊霏那1") && Hina.Instance.Favorability >= 10)
        {
            yield return GameController.Instance.PlayScenario("聊霏那1");
            yield return GameController.Instance.PassingHour(costHour, true, EventName, DailyEventAnimationType.Hina_Surprise);
        }
        else if (!DialogManager.Instance.HasPlayedScript("聊霏那2") && Hina.Instance.Favorability >= 15)
        {
            yield return GameController.Instance.PlayScenario("聊霏那2");
            InteractableObjectManager iObj_Manager = InteractableObjectManager.Instance;
            iObj_Manager.Obj_home_Hina.AddEvent(new HinaPray());
            yield return GameController.Instance.PassingHour(costHour, true, EventName, DailyEventAnimationType.Hina_Surprise);
        }
        else
        {
            yield return NormalTalk();
            // 播放對話與結果
            yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
                new DynamicDialogLine("OS", "和霏那培養感情來得知更多事吧！")
            );
        }
    }

    public bool HaveSpatialTalk()
    {
        if (!DialogManager.Instance.HasPlayedScript("聊霏那1") && Hina.Instance.Favorability >= 10)
        {
            return true;
        }
        else if (!DialogManager.Instance.HasPlayedScript("聊霏那2") && Hina.Instance.Favorability >= 15)
        {
            return true;
        }

        return false;
    }

    private IEnumerator NormalTalk()
    {
        Player.Instance.add_SP(-costSp);

        int randomPressure = 0;
        int randomFavorability = 0;
        string moodResultMsg = "";
        DailyEventAnimationType animType = DailyEventAnimationType.Hina_Cool;

        // 先進行機率判定 (0~99) 決定對話的「結果好壞」
        int roll = UnityEngine.Random.Range(0, 100);

        int chatBonus = Player.Instance.GetChatFavBonus();
        if (roll < 33)
        {
            // --- 1. 好結果 (33% 機率) ---
            GameController.Instance.ImproveHinaMood();
            randomFavorability = UnityEngine.Random.Range(1, 4) + chatBonus;
            moodResultMsg = "霏那很高興你這麼關心她，情緒變好了！";
            randomPressure = UnityEngine.Random.Range(1, 3);
            animType = DailyEventAnimationType.Hina_Laugh;
        }
        else if (roll < 67)
        {
            // --- 2. 普通結果 (34% 機率) ---
            int baseVal = UnityEngine.Random.Range(-1, 2);
            randomFavorability = baseVal >= 0 ? baseVal + chatBonus : baseVal;
            moodResultMsg = "霏那給了些不置可否的回答。";
            randomPressure = UnityEngine.Random.Range(3, 5);
            animType = DailyEventAnimationType.Hina_Idle;
        }
        else
        {
            // --- 3. 壞結果 (33% 機率) ---
            GameController.Instance.WorsenHinaMood();
            moodResultMsg = "似乎踩到了地雷，霏那的情緒變差了...";
            randomFavorability = UnityEngine.Random.Range(-3, 0);
            randomPressure = UnityEngine.Random.Range(5, 8);
            animType = DailyEventAnimationType.Hina_Cry;
        }

        // 播放對話與結果
        yield return GameController.Instance.PlayDynamicDialog(
            $"{EventName}",
            new DynamicDialogLine("OS", "你試著將話題帶到霏那身上..."),
            new DynamicDialogLine("OS", $"{moodResultMsg}")
        );

        // 應用數值變化
        Hina.Instance.Pressure += randomPressure;
        Hina.Instance.addHinaFavorability(randomFavorability);

        yield return GameController.Instance.PassingHour(costHour, true, EventName, animType);
    }
}

// ==========================================
// 選項 4：瑟瑟話題
// ==========================================
public class ChatTopic_hChat : DailyEvent
{
    int costHour = 1;
    int CostSp = 1;

    public ChatTopic_hChat() : base("瑟瑟話題", "試試就逝世？", EventIcon.addHinaLove, EventKey.None) { }
    public override string EventDescription
    {
        get
        {
            int currentFav = Hina.Instance.Favorability;
            HinaHomeState hinaHomeState = Hina.Instance.currentHomeState;
            int playerSp = Player.Instance.SP;
            if (playerSp < CostSp)
            {
                return "SP不足...";
            }
            else if(currentFav < 15)
            {
                return "還和霏那不夠熟悉";
            }
            else
            {
                return "試試就逝世？";
            }
        }
    }
    protected override bool canOptionShow()
    {
        return !GameController.Instance.isSafeMode;
    }

    protected override bool CanOptionInteractable()
    {
        int currentFav = Hina.Instance.Favorability;
        return
            Player.Instance.SP >= CostSp &&
            currentFav >= 15
            ;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        // 1. 扣除玩家 SP
        Player.Instance.add_SP(-CostSp);

        int currentFav = Hina.Instance.Favorability;
        int hCount = Hina.Instance.HCount; // 取得目前的 H 次數
        int favorabilityChange = 0;

        string hinaDialog = "";
        string sysDialog = "";
        DailyEventAnimationType animType = DailyEventAnimationType.Hina_Dizzy;

        int hChatBonus = Player.Instance.GetChatFavBonus();
        // 2. 判斷好感度與經驗階層
        if (currentFav < 30)
        {
            // 【階段一：好感度不足】
            favorabilityChange = -5; // 掉好感
            Hina.Instance.addHinaFavorability(favorabilityChange);
            yield return GameController.Instance.ChangeHinaMood(HinaMood.Shy);

            hinaDialog = "笨蛋！變態！噁心！";
            sysDialog = $"好感度不足，氣氛變得非常尷尬...\n霏那的好感度減少了，並且變得害羞了。";
            animType = DailyEventAnimationType.Hina_Angry;
        }
        else if (currentFav < 50)
        {
            // 【階段二：好感度 30~49】
            favorabilityChange = 3 + hChatBonus;
            Hina.Instance.addHinaFavorability(favorabilityChange);
            yield return GameController.Instance.ChangeHinaMood(HinaMood.Shy);

            hinaDialog = "討厭啦...突然講這種話...真是的...";
            sysDialog = "霏那紅著臉結束了話題。霏那變得害羞了！";
            animType = DailyEventAnimationType.Hina_Shy;
        }
        else if (currentFav >= 50 && hCount == 0)
        {
            // 【階段三：好感度 >= 50，但是還沒有過實戰經驗】
            favorabilityChange = 3 + hChatBonus;
            Hina.Instance.addHinaFavorability(favorabilityChange);
            yield return GameController.Instance.ChangeHinaMood(HinaMood.Shy);

            hinaDialog = "這、這種事情...我還沒有心理準備啦...太快了...";
            sysDialog = "霏那滿臉通紅，似乎還沒準備好跨出那一步。霏那變得極度害羞！";
            animType = DailyEventAnimationType.Hina_Nervous;
        }
        else
        {
            // 【階段四：好感度 >= 50，且有過實戰經驗 (HCount >= 1)】
            favorabilityChange = 5 + hChatBonus;
            Hina.Instance.addHinaFavorability(favorabilityChange);
            yield return GameController.Instance.ChangeHinaMood(HinaMood.Horny);

            hinaDialog = "如果是你的話...這種話題...再多說一點也沒關係哦...其實...";
            sysDialog = "食髓知味的霏那眼神變得異常曖昧...\n霏那進入了【發情】狀態！";
            animType = DailyEventAnimationType.Hina_Heart;
        }

        // 3. 播放對話與系統提示
        yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
            new DynamicDialogLine("霏那", hinaDialog),
            new DynamicDialogLine("OS", sysDialog)
        );

        Hina.Instance.addHinaFavorability(favorabilityChange);
        yield return Hina.Instance.ChackHinaEnding();

        // 4. 經過時間
        yield return GameController.Instance.PassingHour(costHour, true, EventName, animType);
    }

}

// ==========================================
// 選項 5：誇誇
// ==========================================
public class ChatTopic_Praise : DailyEvent
{
    int costHour = 1;
    int costSp = -1;

    public ChatTopic_Praise() : base("誇誇", "稱讚霏那。", EventIcon.addHinaLove, EventKey.None) { }
    public override string EventDescription
    {
        get
        {
            HinaHomeState hinaHomeState = Hina.Instance.currentHomeState;
            int playerSp = Player.Instance.SP;
            if (playerSp < costSp)
            {
                return "SP不足...";
            }
            else if (Hina.Instance.HinaSp <= 0)
            {
                return "霏那太累了";
            }
            else
            {
                return "稱讚霏那";
            }
        }
    }
    protected override bool canOptionShow() { return true; }
    protected override bool CanOptionInteractable() { return Player.Instance.SP >= Math.Abs(costSp); }

    protected override IEnumerator OnExecuteEffect()
    {
        Player.Instance.add_SP(costSp);

        int roll = UnityEngine.Random.Range(0, 100);
        string moodResultMsg = "";

        DailyEventAnimationType animType = DailyEventAnimationType.Hina_Celebrate;

        if (roll < 95)
        {
            // 95% 變好，給予大量情緒穩定度
            yield return GameController.Instance.ImproveHinaMood();
            moodResultMsg = "聽到你的讚美，霏那有些害羞但非常開心，情緒大幅好轉！";
            animType = DailyEventAnimationType.Hina_PatHead;
        }
        else
        {
            // 5% 變差
            yield return GameController.Instance.WorsenHinaMood();
            moodResultMsg = "「你...你太浮誇了啦！」霏那覺得你在敷衍，情緒反而變差了。";
            animType = DailyEventAnimationType.Hina_NotGood;
        }

        yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
            new DynamicDialogLine("OS", "你毫不吝嗇地給予霏那讚美..."),
            new DynamicDialogLine("OS", $"{moodResultMsg}")
        );

        yield return GameController.Instance.PassingHour(costHour, true, EventName, animType);
    }
}


// ==========================================
// 選項 5：取消/返回
// ==========================================
public class ChatTopic_Cancel : DailyEvent
{
    public ChatTopic_Cancel() : base("返回", "現在先不要聊好了。", EventIcon.noIcon, EventKey.None) { }

    protected override bool canOptionShow() { return true; }
    protected override bool CanOptionInteractable() { return true; }

    protected override IEnumerator OnExecuteEffect()
    {
        // 什麼都不做直接結束，將控制權還給玩家
        yield break;
    }
}




public class AbilityPractise : DailyEvent
{
    public int CostHour = 1;
    public int CostHinaSp = 1;
    public int CostSp = 1;
    public int AddHinaAbility = 5;
    public AbilityPractise() : base("和霏那一起學習", "問問霏那?", EventIcon.addCp, EventKey.EmotionalPractise) { }

    public override string EventDescription
    {
        get
        {
            HinaHomeState hinaHomeState = Hina.Instance.currentHomeState;
            WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

            bool haveHinaSp = Hina.Instance.HinaSp >= CostHinaSp;

            if (hinaHomeState == HinaHomeState.sleep)
            {
                return "霏那在睡覺...";
            }
            else if(!haveHinaSp)
            {
                return "霏那似乎很累...";
            }
            else
            {
                return "問問霏那?";
            }
        }
    }
    protected override bool canOptionShow() { return Hina.Instance.CurrentLocation == LocationType.Home; }
    protected override bool CanOptionInteractable()
    {
        HinaHomeState hinaHomeState = Hina.Instance.currentHomeState;
        bool haveSp = Player.Instance.SP >= CostSp;
        bool haveHinaSp = Hina.Instance.HinaSp >= CostHinaSp;
        return
            hinaHomeState != HinaHomeState.sleep &&
            haveSp &&
            haveHinaSp;
    }
    protected override IEnumerator OnExecuteEffect()
    {
        yield return GameController.Instance.PlayScenario("事件：知識學習");
        Hina.Instance.AddHinaAbilityValues(AddHinaAbility);
        Hina.Instance.AddHinaSp(-CostHinaSp);
        Player.Instance.add_SP(-CostSp);
        yield return GameController.Instance.PassingHour(CostHour, true, EventName, DailyEventAnimationType.Hina_Good);
    }
}



public class HinaPray : DailyEvent
{
    public int CostSp = 1;
    public int CostHinaSp = 8;

    public HinaPray() : base("霏​那​祈​願", "", EventIcon.addHinaLove, EventKey.HinaPray) { }

    public override string EventDescription
    {
        get
        {
            HinaHomeState hinaHomeState = Hina.Instance.currentHomeState;
            if (hinaHomeState == HinaHomeState.sleep)
                return "霏那在睡覺...";
            else if (Hina.Instance.HinaSp >= 8)
                return "霏那還沒做好準備...";
            else
                return "求求你，我什麼都願意做的！";
        }
    }

    protected override bool canOptionShow()
    {
        return Hina.Instance.CurrentLocation == LocationType.Home;
    }

    protected override bool CanOptionInteractable()
    {
        return Hina.Instance.currentHomeState != HinaHomeState.sleep &&
               Hina.Instance.HinaSp >= CostHinaSp;
    }
    protected override IEnumerator OnExecuteEffect()
    {
        // 1. 抓取新的祈願面板實例
        HinaPrayGameManager gameManager = HinaPrayGameManager.Instance;
        if (gameManager == null)
        {
            Debug.LogError("場景中找不到 HinaPrayGameManager！");
            yield break;
        }

        // 2. 開啟小遊戲並等待玩家選擇結束
        gameManager.OpenGame();
        yield return new WaitUntil(() => gameManager.IsGameFinished == true);

        // 3. 取得玩家選擇的結果
        WeatherType selectTargetWeather = gameManager.SelectedTargetWeather;

        // 如果玩家不是選取消
        if (selectTargetWeather != WeatherType.Null && selectTargetWeather != WeatherType.NoChange)
        {
            // 扣除雙方體力
            Player.Instance.add_SP(-CostSp);
            Hina.Instance.AddHinaSp(-CostHinaSp);

            WeatherType finalWeather = gameManager.FinalResultWeather;
            bool isSuccess = gameManager.IsSuccess;
            WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

            Debug.Log($"玩家祈求: {selectTargetWeather} | 實際抽中: {finalWeather}");

            // 4. 根據成功與否播放劇情
            if (isSuccess)
            {
                yield return GameController.Instance.PlayScenario("事件：改變天氣_成功");
                Hina.Instance.AddPressure(5);
            }
            else
            {
                if (finalWeather == currentWeather)
                {
                    yield return GameController.Instance.PlayScenario("事件：改變天氣_失敗相同天氣");
                    Hina.Instance.AddPressure(10);
                }
                else
                {
                    yield return GameController.Instance.PlayScenario("事件：改變天氣_失敗不同天氣");
                    Hina.Instance.AddPressure(10);
                }
            }

            // 5. 改變成抽籤出來的最終天氣
            yield return GameController.Instance.ChangeWeatherTo(finalWeather);
        }
    }
}


public class Bath : DailyEvent
{
    public int CostHour = 1;
    public int AddSp = 1;
    public int AddHina = 1;

    // 1. 宣告子選項清單變數
    private List<DailyEvent> subTopics;

    public Bath() : base("洗澡", "問問霏那?", EventIcon.addCp, EventKey.EmotionalPractise)
    {
        // 2. 在建構子初始化
        subTopics = new List<DailyEvent>
        {
            new Bath_separate(),
            new Bath_Togather(),
            new Bath_Cancel()
        };
    }

    // 3. 覆寫 isHighlightEvent，讓洗澡主選項也能跟隨子選項高亮
    public override bool isHighlightEvent
    {
        get
        {
            if (subTopics != null)
            {
                foreach (var topic in subTopics)
                {
                    if (topic.isHighlightEvent)
                        return true;
                }
            }
            return base.isHighlightEvent;
        }
    }

    public override string EventDescription
    {
        get
        {
            HinaHomeState hinaHomeState = Hina.Instance.currentHomeState;

            if (hinaHomeState == HinaHomeState.sleep)
            {
                return "霏那在睡覺...";
            }
            else
            {
                return "問問霏那?";
            }
        }
    }

    protected override bool canOptionShow()
    {
        return Check.isHinaBathReady();
    }

    protected override bool CanOptionInteractable()
    {
        // 只要霏那沒在睡覺就可以點擊打開目錄
        return Hina.Instance.currentHomeState != HinaHomeState.sleep;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        // 4. 使用已建置的子選單
        GameController.Instance.ShowDailyEventSelectPanel(EventName, subTopics, CharactorName.Hina);

        DailyEvent selectedSubEvent = null;
        bool isMenuClosed = false;

        UnityAction<DailyEvent> selectAction = (evt) => selectedSubEvent = evt;
        UnityAction closeAction = () => isMenuClosed = true;

        DailyEventPanel.Instance.OnEventSelected += selectAction;
        DailyEventPanel.Instance.OnClosePanel += closeAction;
        yield return new WaitUntil(() => isMenuClosed);
        DailyEventPanel.Instance.OnEventSelected -= selectAction;
        DailyEventPanel.Instance.OnClosePanel -= closeAction;

        if (selectedSubEvent != null)
        {
            yield return selectedSubEvent.EventEnter();
        }
    }
}





public class Bath_separate : DailyEvent
{
    int costHour = 1;

    public Bath_separate() : base("各自洗", "", EventIcon.addHinaLove, EventKey.Bath_separate) { }

    protected override IEnumerator OnExecuteEffect()
    {

        // 3. 播放對話與系統提示
        yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
            new DynamicDialogLine("OS", "各自先後洗了澡。"),
            new DynamicDialogLine("OS", "身體得到放鬆了。")
        );
        Hina.Instance.AddBathCd(8);
        Player.Instance.add_SP(3);
        Hina.Instance.AddHinaSp(3);
        yield return GameController.Instance.PassingHour(costHour, true, EventName, DailyEventAnimationType.Hina_Good);
    }
}


public class Bath_Togather : DailyEvent
{
    int costHour = 1;

    public Bath_Togather() : base("一起洗", "", EventIcon.addHinaLove, EventKey.Bath_Togather) { }

    public override string EventDescription
    {
        get
        {
            int HinaFavorability = Hina.Instance.Favorability;

            if (HinaFavorability < 50)
            {
                return "還不可能";
            }
            else
            {
                return "臉紅心跳？！";
            }
        }
    }

    protected override bool canOptionShow()
    {
        return !GameController.Instance.isSafeMode;
    }

    protected override bool CanOptionInteractable()
    {
        int HinaFavorability = Hina.Instance.Favorability;

        if (HinaFavorability < 50)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    protected override IEnumerator OnExecuteEffect()
    {
        if (GameController.Instance.isSafeMode)
        {
            yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
                new DynamicDialogLine("OS", "由於 展覽場地 限制無法撥出此內容..."),
                new DynamicDialogLine("OS", "......"),
                new DynamicDialogLine("OS", "洗完澡後身體得到放鬆了。")
            );
        }
        else
        {
            // 1. 抓取洗澡小遊戲的實例並啟動
            BathHGame gameController = BathHGame.Instance;
            if (gameController != null)
            {
                gameController.OpenGame();

                // 2. 暫停協程，等待小遊戲內將 IsGameFinished 設為 true
                yield return new WaitUntil(() => gameController.IsGameFinished == true);
            }
            else
            {
                Debug.LogWarning("場景中找不到 BathHGame 實例！請確認已將腳本掛載到物件上。");
            }

            // 3. 小遊戲結束後，繼續執行後續對話與結算邏輯
            yield return GameController.Instance.PlayDynamicDialog(
                $"{EventName}",
                new DynamicDialogLine("OS", "一起快樂地互相洗了澡。"),
                new DynamicDialogLine("OS", "霏那好感度上升了。"),
                new DynamicDialogLine("OS", "身體得到放鬆了。")
            );
        }
        
        
        Player.Instance.add_SP(3);
        Hina.Instance.AddHinaSp(3);
        Hina.Instance.AddPressure(-10);
        Hina.Instance.AddBathCd(8);

        // 可選：如果你希望洗澡遊戲中增加的好感度有實際加到數值裡，可以在這裡呼叫 Hina.Instance.addHinaFavorability()

        yield return GameController.Instance.PassingHour(costHour, true, EventName, DailyEventAnimationType.Hina_Shy);
    }
}



public class Bath_Cancel : DailyEvent
{
    public Bath_Cancel() : base("返回", "", EventIcon.noIcon, EventKey.None) { }

    protected override bool canOptionShow() { return true; }
    protected override bool CanOptionInteractable() { return true; }

    protected override IEnumerator OnExecuteEffect()
    {
        // 什麼都不做直接結束，將控制權還給玩家
        yield break;
    }
}


// ==========================================
// 日常事件 - 支援多種分支結局
// ==========================================
public class HinaTraining : DailyEvent
{
    public int CostHour = 1;
    public int CostSp = 1;
    public int CostHinaSp = 2;

    public HinaTraining() : base("霏那修練", "", EventIcon.addCp, EventKey.None) { }
    public override string EventDescription
    {
        get
        {
            HinaHomeState hinaHomeState = Hina.Instance.currentHomeState;
            if (hinaHomeState == HinaHomeState.sleep)
                return "霏那在睡覺...";
            else if (!Check.isCurrentDayTime(DayTime.Night))
                return "霏那還沒做好準備...";
            else if (Hina.Instance.HinaAbilityValues > 150)
                return "【地獄修練Ⅱ】全速衝破車陣！";
            else if (Hina.Instance.HinaAbilityValues > 120)
                return "【地獄修練】全力衝破河道！";
            else
                return "讓霏那天氣連結。";
        }
    }

    protected override bool canOptionShow()
    {
        return Hina.Instance.CurrentLocation == LocationType.Home;
    }

    protected override bool CanOptionInteractable()
    {
        return Hina.Instance.currentHomeState != HinaHomeState.sleep &&
               Check.isCurrentDayTime(DayTime.Night);
        //Hina.Instance.HinaSp >= CostHinaSp;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        HinaCrossyRoadGameController HCRgameManager = HinaCrossyRoadGameController.Instance;
        DailyEventAnimationType animType = DailyEventAnimationType.Hina_Cool;

        if (HCRgameManager != null)
        {
            // ==========================================
            // 新增：根據霏那的能力值 (HinaAbilityValues) 動態決定難度
            // ==========================================
            int ability = Hina.Instance.HinaAbilityValues;
            int targetDifficulty = 0;

            // 對應 Hina.cs 中的評價區間
            if (ability <= 30)
            {
                targetDifficulty = 0; // 菜到家了 (Easy)
            }
            else if (ability <= 60)
            {
                targetDifficulty = 1; // 勉強掌握 (Normal)
            }
            else if (ability <= 90)
            {
                targetDifficulty = 2; // 逐漸熟練 (Hard)
            }
            else if (ability <= 120)
            {
                targetDifficulty = 3; // 天氣之子 (Expert)
            }
            else if (ability <= 150)
            {
                targetDifficulty = 4; // 地獄修練 (Hell - 僅河道)
            }
            else
            {
                targetDifficulty = 5; // 地獄修練Ⅱ (Hell2 - 僅車道)
            }

            Debug.Log($"[霏那修練] 當前能力值：{ability}，挑戰難度將設定為：Level {targetDifficulty}");

            // 地獄模式專屬前置對話
            if (targetDifficulty == 4)
            {
                yield return GameController.Instance.PlayDynamicDialog(
                    $"{EventName}",
                    new DynamicDialogLine("OS", "【地獄修練1】開始——")
                );
            }
            else if (targetDifficulty == 5)
            {
                yield return GameController.Instance.PlayDynamicDialog(
                    $"{EventName}",
                    new DynamicDialogLine("OS", "【地獄修練Ⅱ】開始——")
                );
            }

            // 替換原本的 StartGame()，改呼叫帶有難度參數的方法
            HCRgameManager.StartGameWithDifficulty(targetDifficulty);

            // 等待遊戲結束
            yield return new WaitUntil(() => HCRgameManager.IsGameFinished == true);

            // 根據 Enum 的結果，展現不同的結局敘述
            switch (HCRgameManager.FinalResult)
            {
                case CRH_GameResult.Arrive:
                    if (targetDifficulty == 5)
                    {
                        yield return GameController.Instance.PlayDynamicDialog(
                            $"{EventName}",
                            new DynamicDialogLine("霏那", "...哈...哈...我、我贏了。"),
                            new DynamicDialogLine("OS", "【地獄修練Ⅱ】完全制霸！霏那的能力突破極限！")
                        );
                        Hina.Instance.AddHinaAbilityValues(30);
                    }
                    else if (targetDifficulty == 4)
                    {
                        yield return GameController.Instance.PlayDynamicDialog(
                            $"{EventName}",
                            new DynamicDialogLine("霏那", "...我做到了。"),
                            new DynamicDialogLine("OS", "【地獄修練】完全制霸！霏那的能力大幅提升了！")
                        );
                        Hina.Instance.AddHinaAbilityValues(25);
                    }
                    else
                    {
                        yield return GameController.Instance.PlayDynamicDialog(
                            $"{EventName}",
                            new DynamicDialogLine("OS", $"修練大成功！霏那的能力提升了")
                        );
                        Hina.Instance.AddHinaAbilityValues(10);
                    }
                    Hina.Instance.AddPressure(10);
                    animType = DailyEventAnimationType.Hina_Celebrate;
                    break;

                case CRH_GameResult.HitByCar:
                    yield return GameController.Instance.PlayDynamicDialog(
                        $"{EventName}",
                        new DynamicDialogLine("OS", "修練失敗，看來還需要多加練習。")
                    );
                    Hina.Instance.AddHinaAbilityValues(1);
                    Hina.Instance.AddPressure(15);
                    animType = DailyEventAnimationType.Hina_Die;
                    break;

                case CRH_GameResult.FallDeath:
                    yield return GameController.Instance.PlayDynamicDialog(
                        $"{EventName}",
                        new DynamicDialogLine("OS", "修練失敗，霏那的意識掉下去了，顯得很沮喪。")
                    );
                    Hina.Instance.AddHinaAbilityValues(1);
                    Hina.Instance.AddPressure(15);
                    animType = DailyEventAnimationType.Hina_Dizzy;
                    break;

                case CRH_GameResult.GiveUp:
                    yield return GameController.Instance.PlayDynamicDialog(
                        $"{EventName}",
                        new DynamicDialogLine("OS", "考量到目前的狀況，你決定讓霏那先停止這次的修練。"),
                        new DynamicDialogLine("OS", "「呼...這樣也好。」霏那鬆了一口氣。")
                    );
                    Hina.Instance.AddHinaAbilityValues(1);
                    Hina.Instance.AddPressure(10);
                    animType = DailyEventAnimationType.Hina_Sweat;
                    break;

                default:
                    // 例外防呆
                    yield return GameController.Instance.PlayDynamicDialog(
                        $"{EventName}",
                        new DynamicDialogLine("OS", "修練莫名其妙地結束了...")
                    );
                    break;
            }
            Player.Instance.add_SP(-CostSp);
            Hina.Instance.AddHinaSp(-CostHinaSp);

            if (HCRgameManager.FinalResult == CRH_GameResult.Arrive && targetDifficulty >= 2)
            {
                yield return GameController.Instance.PassingHour(CostHour, true, EventName, animType);
                yield return EndingManager.Instance.TriggerEndingCoroutine(EndingType.Good_TaipeiRestored);
                yield break;
            }
        }
        else
        {
            Debug.LogError("場景中找不到 HinaCrossyRoadGameController 實例！");
        }

        yield return GameController.Instance.PassingHour(CostHour, true, EventName, animType);
    }
}
