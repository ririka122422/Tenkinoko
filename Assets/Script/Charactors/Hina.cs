using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class Hina : Charactor
{
    public static Hina Instance;

    public string CharactorDiscription = "--";
    public override string _charactorDiscription => CharactorDiscription;

    [Header("數值上限設定")]
    public int maxPressure = 100;      // 假設壓力上限為 100
    public int maxMoodStability = 100; // 假設情緒穩定度上限為 100
    private int HinaSpMax = 24;

    public int HinaSp = 16;  //霏那體力、靠睡覺及吃飯回復、主動影響天氣時消耗
    public int HinaAbilityValues = 0;
    public int Favorability = 0;    //好感度
    public int MoodStability = 0;   //情緒穩定度
    public int Pressure = 0;        //壓力

    public HinaMood CurrentMood = HinaMood.Normal;  //情緒
    public HinaHomeState currentHomeState = HinaHomeState.NotHome;
    public HinaHomeState previousHomeState = HinaHomeState.NotHome;

    private int currentSatiety = 10;    //飽食度 上限10
    private int maxSatiety = 10;

    [Header("特殊計數")]
    public int HappyCount = 0;
    public int SadCount = 0;

    [Header("特殊隱藏數值")]
    public int HCount = 0; // 記錄 H 的次數

    [Header("作息狀態")]
    //public bool isWokenUpInMorning = false; // 早上是否被叫醒
    //public bool willSleepNextHour = false;
    //public int midnightAwakeHoursLeft = 0;  // 半夜醒來剩餘小時數
    public bool isExhaustedSleep = false; // 新增：是否因為太累而強制補眠中
    public bool hasEatenDinner = false; // 今天吃過晚餐了嗎？

    [Header("特殊狀態計時器")]
    public int ashamedHoursLeft = 24; // 羞恥狀態的 Bad End 倒數
    public int canBathCd = 0; // 下次可洗澡的CD

    [Header("反應設定檔")]
    public CharacterReactionSO reactionData; // **記得在 Inspector 拖入建立好的 SO**


    public UnityAction<int> OnAddHinaAbility;
    public UnityAction<int> OnAddHinaHinaSp;
    public UnityAction<int> OnAddHinaFavorability;
    public UnityAction<int> OnAddHinaPressure;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public override void Initilize(GameSaveData gameSaveData)
    {
        // 1. 讀取數值
        Favorability = gameSaveData.Hina_Favorability;
        MoodStability = gameSaveData.Hina_MoodStability;
        Pressure = gameSaveData .Hina_Pressure;
        HinaSp = gameSaveData.HinaSp;
        HinaAbilityValues = gameSaveData.HinaAbilityValues;

        CurrentLocation = ParseLocationType(gameSaveData.Hina_CurrentLocation);
        NextLocation = ParseLocationType(gameSaveData.Hina_NextLocation);
        PreviousLocation = ParseLocationType(gameSaveData.Hina_PreviousLocation);

        //情緒
        CurrentMood = PrasrHinaMood(gameSaveData.Hina_CurrentMood);

        //狀態
        currentHomeState = Parse_HinaHomeState(gameSaveData.Hina_CurrentHomeState);
        previousHomeState = Parse_HinaHomeState(gameSaveData.Hina_PreviousHomeState);

        HCount = gameSaveData.Hina_HCount;
        /*
        isWokenUpInMorning = gameSaveData.isWokenUpInMorning;
        willSleepNextHour = gameSaveData.willSleepNextHour;
        midnightAwakeHoursLeft = gameSaveData.midnightAwakeHoursLeft;*/
        isExhaustedSleep = gameSaveData.isExhaustedSleep;
        hasEatenDinner = gameSaveData.hasEatenDinner;

        ashamedHoursLeft = gameSaveData.ashamedHoursLeft;
        canBathCd = gameSaveData.canBathCd;

        ChangeState(currentHomeState);
        //GameController.Instance.OnDisplay_DayTimeChange += AutoChackHinaState;
        //GameController.Instance.OnDisplay_WeatherChange += AutoChackHinaState; 
        GameController.Instance.OnTimePassed += HandleTimePassed; // 新增這行
    }

    public void addHappyCount()
    {
        HappyCount += 1;
        if(HappyCount <= 0)
        {
            HappyCount = 0;
        }
    }

    public void addSadCount()
    {
        SadCount += 1;
        if (SadCount <= 0)
        {
            SadCount = 0;
        }
    }

    // 放在 Hina.cs 中
    public bool IsInteractionLimited()
    {
        return CurrentMood == HinaMood.Angry ||
               CurrentMood == HinaMood.Ashamed ||
               CurrentMood == HinaMood.Scared ||
               CurrentMood == HinaMood.Shy;
    }


    // 外部呼叫查詢：獲取當前情緒的「正向加成」
    public float GetPositiveMultiplier()
    {
        switch (CurrentMood)
        {
            case HinaMood.Confident: return 3.0f;
            case HinaMood.Excited:
            case HinaMood.Happy: return 2.0f;
            case HinaMood.Calm: return 1.5f;
            case HinaMood.Ashamed: return 0.0f; // 羞恥：正向加成為 0
            default: return 1.0f; // 包含 無聊、難過、生氣、焦慮、厭惡、害羞、發情、害怕
        }
    }

    // 外部呼叫查詢：獲取當前情緒的「負向加成」
    public float GetNegativeMultiplier()
    {
        switch (CurrentMood)
        {
            case HinaMood.Ashamed: return 100.0f; // 羞恥：負向加成 100 倍！
            case HinaMood.Scared: return 10.0f;   // 害怕：負向加成 10 倍
            case HinaMood.Angry:
            case HinaMood.Anxious: return 3.0f;
            case HinaMood.Sad: return 2.0f;
            default: return 1.0f;
        }
    }


    // 新增：未來在真實的 H 事件中呼叫這個方法來增加次數
    public void AddHCount(int value = 1)
    {
        HCount += value;
        Debug.Log($"霏那的 H 次數增加了，目前總計：{HCount} 次");
    }


    // 替換原本的 addHinaFavorability
    public void addHinaFavorability(int value, bool Directly = false)
    {
        int finalValue = value;

        if (!Directly)
        {
            // 只有在增加好感度時，才需要判斷正向加成與特殊效果
            if (value > 0)
            {
                // 【額外效果攔截】
                if (CurrentMood == HinaMood.Scared)
                {
                    Debug.Log("霏那感到害怕，無法增加好感度！");
                    return;
                }

                if (CurrentMood == HinaMood.Disgusted)
                {
                    // 厭惡：好感增加時，改為減少
                    finalValue = -value;
                    Debug.Log("霏那感到厭惡，好感度不增反減！");
                }
                else
                {
                    // 取得專屬的額外倍率 (冷靜 * 0.8, 害羞 * 1.5)
                    float specificMultiplier = 1.0f;
                    if (CurrentMood == HinaMood.Calm) specificMultiplier = 0.8f;
                    if (CurrentMood == HinaMood.Shy) specificMultiplier = 1.5f;

                    // 計算最終增加量：基礎值 * 全域正向加成 * 專屬加成
                    finalValue = Mathf.RoundToInt(value * GetPositiveMultiplier() * specificMultiplier);
                }
            }
            // 扣除數值時，套用負向加成
            else if (value < 0)
            {
                finalValue = Mathf.RoundToInt(value * GetNegativeMultiplier());
            }
        }

        int newValue = Favorability + finalValue;
        Debug.Log($"霏那好感變動：{Favorability} > {newValue}");
        Favorability = newValue;

        OnAddHinaFavorability?.Invoke(finalValue);
    }


    public void AddHinaAbilityValues(int value)
    {
        int finalValue = value;

        if (value > 0)
        {
            // 【額外效果攔截】
            if (CurrentMood == HinaMood.Anxious || CurrentMood == HinaMood.Scared)
            {
                Debug.Log("霏那處於焦慮或害怕狀態，無法增加天氣控制能力！");
                return;
            }

            // 取得專屬的額外倍率 (冷靜 * 1.2)
            float specificMultiplier = 1.0f;
            if (CurrentMood == HinaMood.Calm) specificMultiplier = 1.2f;

            finalValue = Mathf.RoundToInt(value * GetPositiveMultiplier() * specificMultiplier);
        }
        else if (value < 0)
        {
            finalValue = Mathf.RoundToInt(value * GetNegativeMultiplier());
        }

        int newValue = HinaAbilityValues + finalValue;
        HinaAbilityValues = Mathf.Max(0, newValue);

        //Debug.Log($"霏那天氣能力變動：增加/減少了 {finalValue} 點。");

        OnAddHinaAbility?.Invoke(finalValue);
    }


    private HinaMood PrasrHinaMood(string hinaMood)
    {
        if (Enum.TryParse(hinaMood, out HinaMood mood))
        {
            return mood;
        }
        else
        {
            Debug.LogError($"Hina 無法解析情緒 > {hinaMood}");
            return HinaMood.Normal; // 解析失敗的預設值
        }
    }
    private HinaHomeState Parse_HinaHomeState(string hinaHomeState)
    {
        if (Enum.TryParse(hinaHomeState, out HinaHomeState enum_HinaHomeState))
        {
            return enum_HinaHomeState;
        }
        else
        {
            Debug.LogError($"Hina 無法解析狀態 > {hinaHomeState}");
            return HinaHomeState.NotHome; // 解析失敗的預設值
        }
    }

    public void AddPressure(int value)
    {
        int oldPressure = Pressure;
        // 使用 Mathf.Clamp 確保數值在 0 ~ 100 之間
        Pressure = Mathf.Clamp(Pressure + value, 0, maxPressure);

        //Debug.Log($"霏那壓力變動：{oldPressure} > {Pressure}");
        OnAddHinaPressure?.Invoke(value);
    }

    public void OnClockChackBathCd()
    {
        AddBathCd(-1);
    }
    public void AddBathCd(int value)
    {
        int newBathCd = canBathCd + value;

        if (newBathCd <= 0)
        {
            newBathCd = 0;
        }

        canBathCd = newBathCd;
    }

    // 新增：處理時間流逝的倒數
    private void HandleTimePassed(int hoursPassed, int StartHourTime)
    {
        for(int i = 1; i <= hoursPassed; i++)   //至少從一小時開始
        {
            OnNewClock(StartHourTime + i);
        }
    }
    private void OnNewClock(int currentHour)
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.GetDayTimeByClockTime(currentHour);

        OnClockChackBathCd();

        // 1. 先結算體力回復 (睡覺中每小時 +1)
        if (currentHomeState == HinaHomeState.sleep)
        {
            AddHinaSp(2);
        }
        else
        {
            //AddHinaSp(-1);
        }

        // 2. 檢查是否可以解除「疲勞補眠」
        if (isExhaustedSleep && HinaSp >= 16)
        {
            isExhaustedSleep = false;
            Debug.Log("霏那體力恢復到 16，解除疲勞補眠狀態。");
        }

        // 3. 檢查是否觸發「疲勞倒地」 (如果還沒睡，且不是半夜)
        if (currentHomeState != HinaHomeState.sleep && currentDayTime != DayTime.Midnight)
        {
            if (HinaSp <= 5)
            {
                isExhaustedSleep = true; // 正式進入疲勞補眠
                Debug.Log("霏那太累了，強制進入睡眠！");
            }
        }

        if (CurrentMood == HinaMood.Ashamed)
        {
            ashamedHoursLeft--;
        }

        // 4. 最後才根據上述結算的結果，更新她的顯示狀態
        UpdateHinaState(currentDayTime);
    }


    // 新增：提供給外部 (例如對話或按鈕) 叫醒霏那的方法
    public void WakeUpHina(int wakeTimeLong = 0)
    {
        //int currentHour = TimeFlowSystem.Instance.CurrentClockHour;

        DayTime currentDayTime = TimeFlowSystem.Instance.GetCurrentDayTime();

        // 玩家強制叫醒過勞的霏那
        if (isExhaustedSleep)
        {
            isExhaustedSleep = false;
            addHinaFavorability(-5); // 嚴重扣除情緒或好感度
            Debug.Log("霏那被強行叫醒，非常生氣且疲累！");
        }
        if (currentDayTime == DayTime.Midnight)
        {
            Debug.LogWarning($"霏那在半夜無法被叫醒！");
        }
        
        UpdateHinaState(currentDayTime); // 叫醒後立刻刷新狀態
    }

    public void UpdateHinaState(DayTime currentDayTime)
    {
        if (CurrentLocation != LocationType.Home)
        {
            ChangeState(HinaHomeState.NotHome);
            return;
        }

        if (isExhaustedSleep)
        {
            ChangeState(HinaHomeState.sleep);
            return;
        }

        // --- 以下維持你原本的作息判斷邏輯 ---
        if (Check.isNowSleepTime())
        {
            ChangeState(HinaHomeState.sleep);
        }
        else
        {
            SetRandomHinaState(currentDayTime);
        }
    }

    private void SetRandomHinaState(DayTime currentDayTime)
    {
        int resault = 0;
        if (currentDayTime == DayTime.Morning || currentDayTime == DayTime.Noon || currentDayTime == DayTime.Afternoon)
        {
            resault = UnityEngine.Random.Range(0, 3);
            switch (resault)
            {
                case 0:
                    ChangeState(HinaHomeState.sit);
                    break;

                case 1:
                    ChangeState(HinaHomeState.HinaStandOut);
                    break;

                case 2:
                    ChangeState(HinaHomeState.HinaSitFloor);
                    break;

                default:
                    ChangeState(HinaHomeState.sit);
                    break;
            }
        }
        else if (currentDayTime == DayTime.Night || currentDayTime == DayTime.Midnight)
        {
            resault = UnityEngine.Random.Range(0, 2);
            switch (resault)
            {
                case 0:
                    ChangeState(HinaHomeState.sit);
                    break;

                case 1:
                    ChangeState(HinaHomeState.HinaSitFloor);
                    break;

                default:
                    ChangeState(HinaHomeState.sit);
                    break;
            }
        }
        else
        {
            Debug.LogWarning($"無賦予狀態！");
            ChangeState(HinaHomeState.sit);
        }
    }
    public void OnCall()
    {
        HinaHomeState stateBeforeCall = currentHomeState;

        if (currentHomeState != HinaHomeState.sleep)
        {
            ChangeState(HinaHomeState.forward);
        }

        // ChangeState 內部會覆蓋 previousHomeState，這裡強制修正回來
        previousHomeState = stateBeforeCall;

        // ← 改成監聽 OnEventFullyFinished，而不是 OnClosePanel
        DailyEventPanel.Instance.OnClosePanel += AfterCall;
    }

    private void AfterCall()
    {
        ChangeState(previousHomeState);
        DailyEventPanel.Instance.OnClosePanel -= AfterCall;
    }


    public void ChangeState(HinaHomeState state)
    {
        previousHomeState = currentHomeState;
        currentHomeState = state;

        //Debug.Log($"霏那狀態從 {previousHomeState} 變 {currentHomeState}了");
        Home_Hina.Instance.ChangeState(currentHomeState);
    }
    public override void UpdateCharactorOnNewDay()
    {
        hasEatenDinner = false; // 換日時重置晚餐標記
    }

    public void AddHinaSp(int value)
    {
        int newValue = HinaSp + value;
        if (newValue <= 0)
        {
            HinaSp = 0;
        }
        else if (newValue >= HinaSpMax)
        {
            HinaSp = HinaSpMax;
        }
        else
        {
            HinaSp = newValue;
        }
        OnAddHinaHinaSp?.Invoke(value);
    }

    public IEnumerator ChackHinaEnding()
    {
        if(Favorability <= 0)
        {
            yield return EndingManager.Instance.TriggerEndingCoroutine(EndingType.Bad_NoLove);
            yield break;
        }

        if (ashamedHoursLeft <= 0)
        {
            // 【結局檢查】：羞恥超時
            yield return EndingManager.Instance.TriggerEndingCoroutine(EndingType.Bad_Hentai);
            yield break;
        }
        //肚子呃?
        //有體力了?
        yield return null;
    }


    // 完善你的 WantEat() 協程

    // 此事件需要包裝成DailyEvent，否則地點面板會可以互動容易打斷劇本協成！！
    public IEnumerator WantEat()
    {
        LocationManager.Instance.SetActiveMapInteractable(false);

        // 檢查背包是否有食材
        var ingredients = InventoryManager.Instance.GetItemsByType(ItemType.Ingredients);
        bool hasIngredients = ingredients != null && ingredients.Count > 0;

        if (!hasIngredients)
        {
            // 【情況 A：沒有食材】直接降好感和情緒
            yield return GameController.Instance.PlayDynamicDialog(
                "霏那",
                new DynamicDialogLine("霏那", "肚子好餓...可是家裡已經沒有食材了..."),
                new DynamicDialogLine("OS", "霏那沒吃到晚餐，看起來非常失落與生氣。")
            );

            addHinaFavorability(-5); // 扣除好感
            yield return GameController.Instance.WorsenHinaMood(); // 惡化情緒
            AddPressure(5); // 也可以選擇增加一點壓力

            hasEatenDinner = true; // 標記為已結算，避免當天重複觸發無限循環
        }
        else
        {
            // 【情況 B：有食材】強制進入小遊戲
            yield return GameController.Instance.PlayDynamicDialog(
                "霏那肚子餓",
                new DynamicDialogLine("霏那", "我肚子餓了。"),
                new DynamicDialogLine("OS", "開始做晚餐吧！")
            );

            bool isFinished = false;
            CookingResult finalResult = CookingResult.Cancel;

            // 呼叫料理小遊戲 (canCancel 設為 false，強制玩家不能按取消)
            CookingGameController.Instance.StartCookingGame(
            name,
            (result) => 
            {
                finalResult = result;
                isFinished = true;
            }, CookingGameMode.Normal, false);

            // 等待小遊戲結束
            yield return new WaitUntil(() => isFinished);

            // 依據小遊戲結果給予反饋 (與你原本 MakeFood 的邏輯相似)
            switch (finalResult)
            {
                case CookingResult.Great:
                    yield return GameController.Instance.PlayDynamicDialog("晚餐時間", new DynamicDialogLine("OS", "霏那非常滿意今天的晚餐！"));
                    addHinaFavorability(5);
                    AddHinaSp(5);
                    Player.Instance.add_SP(3);
                    yield return GameController.Instance.ImproveHinaMood();
                    break;
                case CookingResult.Good:
                    yield return GameController.Instance.PlayDynamicDialog("晚餐時間", new DynamicDialogLine("OS", "霏那吃飽了。"));
                    addHinaFavorability(2);
                    AddHinaSp(5);
                    Player.Instance.add_SP(2);
                    break;
                case CookingResult.Bad:
                    yield return GameController.Instance.PlayDynamicDialog("晚餐時間", new DynamicDialogLine("OS", "雖然烤焦了，但霏那還是勉強吃下肚...好感度下降。"));
                    addHinaFavorability(-3);
                    yield return GameController.Instance.WorsenHinaMood();
                    break;
            }

            hasEatenDinner = true; // 順利吃完晚餐


            // 套用食材的特殊效果（如 TriggerBadEnding）
            var ingredient = CookingGameController.Instance.LastSelectedIngredient;
            if (ingredient != null)
            {
                bool triggerEnding = false;
                EndingType endingToTrigger = EndingType.None;
                foreach (var effect in ingredient.foodEffects)
                {
                    if (effect.effectType == FoodEffectType.TriggerBadEnding &&
                        UnityEngine.Random.Range(0, 100) < 20)
                    {
                        triggerEnding = true;
                        endingToTrigger = effect.endingType;
                        break;
                    }
                }
                if (triggerEnding)
                    yield return EndingManager.Instance.TriggerEndingCoroutine(endingToTrigger);
            }
            // 如果強制做飯需要消耗時間，可以取消註解下面這行：
            // yield return GameController.Instance.PassingHour(1, true, "做晚餐");
        }

        LocationManager.Instance.SetActiveMapInteractable(true);
    }


    public string GetHinaMoodStringCN()
    {
        return GetHinaMoodStringCN(CurrentMood);
    }
    public string GetHinaMoodStringCN(HinaMood hinaMood)
    {
        switch (hinaMood)
        {
            // === 一般情緒 ===
            case HinaMood.Normal:
                return "普通";
            case HinaMood.Calm:
                return "冷靜";
            case HinaMood.Bored:
                return "無聊";

            // === 正向情緒 ===
            case HinaMood.Excited:
                return "興奮";
            case HinaMood.Happy:
                return "開心";
            case HinaMood.Confident:
                return "自信";

            // === 負面情緒 ===
            case HinaMood.Sad:
                return "難過";
            case HinaMood.Angry:
                return "生氣";
            case HinaMood.Anxious:
                return "焦慮";
            case HinaMood.Disgusted:
                return "厭惡";

            // === 特殊情緒 ===
            case HinaMood.Ashamed:
                return "羞恥";
            case HinaMood.Shy:
                return "害羞";
            case HinaMood.Horny:
                return "發情";
            case HinaMood.Scared:
                return "害怕";

            // === 防呆預設 ===
            default:
                return "無資訊";
        }
    }
    public string GetCurrentHinaAbilityDiscrip()
    {
        return GetHinaAbilityDiscrip(HinaAbilityValues);
    }
    public string GetHinaAbilityDiscrip(int HinaAbilityValues)
    {
        if (HinaAbilityValues <= 30)
        {
            return "菜到家了";
        }
        else if (HinaAbilityValues >30 && HinaAbilityValues <= 60)
        {
            return "勉強掌握";
        }
        else if (HinaAbilityValues > 60 && HinaAbilityValues <= 90)
        {
            return "逐漸熟練";
        }
        else
        {
            return "天氣之子";
        }
    }

    public string GetHinaSpDiscrip()
    {
        return GetHinaSpDiscrip(HinaSp);
    }
    public string GetHinaSpDiscrip(int HinaSpValues)
    {
        if (HinaSp <= 5)
        {
            return "睡死";
        }
        else if (HinaSp > 5 && HinaSp <= 8)
        {
            return "疲倦";
        }
        else if (HinaSp > 8 && HinaSp <= 16)
        {
            return "普通";
        }
        else
        {
            return "活力充沛";
        }
    }
}

public enum HinaHomeState
{
    NotHome,
    sleep,
    sit,
    HinaStandOut,
    forward,
    HinaSitFloor,
    HinaStanding,
}

public enum HinaMood
{
    // 一般
    Normal,     // 對應原本的預設狀態
    Calm,       // 冷靜
    Bored,      // 無聊

    // 正向
    Excited,    // 興奮
    Happy,      // 開心
    Confident,  // 自信

    // 負面
    Sad,        // 難過
    Angry,      // 生氣
    Anxious,    // 焦慮
    Disgusted,  // 厭惡

    // 特殊
    Ashamed,    // 羞恥
    Shy,        // 害羞
    Horny,      // 發情
    Scared      // 害怕
}
