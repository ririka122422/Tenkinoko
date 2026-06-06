using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections.Generic;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    public event UnityAction OnDisplay_DateChange;
    public event UnityAction OnDisplay_DayTimeChange;
    public event UnityAction OnDisplay_WeatherChange;
    public event UnityAction<int, int> OnTimePassed;

    public bool isSafeMode = true; //媽媽來了模式
    public event UnityAction<bool> OnSafeModeChange;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void StartGame(GameSaveData gameSaveData)
    {
        bool isNewGame = gameSaveData.IsEmpty;
        StartCoroutine(startGame(isNewGame));
    }

    private IEnumerator startGame(bool isNewGame)
    {
        if (isNewGame)
        {
            yield return (SceneTransitionManager.Instance.PlayTransition(SceneTransitionType.LoadingFadeOut));
            yield return NewGameSetting();
            StartCoroutine(SceneTransitionManager.Instance.PlayTransition(SceneTransitionType.BlackFadeOut));
        }
        else
        {
            StartCoroutine(SceneTransitionManager.Instance.PlayTransition(SceneTransitionType.LoadingFadeOut));
        }

        LocationType StartLocation = Player.Instance.CurrentLocation;
        yield return SwichLocation(name ,StartLocation);
        yield return HomePageUIManagr.Instance.EnterHomePageUI();
        PhoneController.Instance.ShowPhone();
    }

    public IEnumerator NewGameSetting()
    {
        yield return SetPlayerName();
        EventManager.Instance.RegisterStory(new Story_D1_0());
        yield return (SceneTransitionManager.Instance.PlayTransition(SceneTransitionType.BlackFadein));
    }

    private IEnumerator SetPlayerName()
    {
        Debug.Log("開始設定名稱");
        PlayerNameSetter playerNameSetter = PlayerNameSetter.Instance;
        playerNameSetter.OpenPanel();

        yield return new WaitUntil(() => playerNameSetter.IsConfirm);

        string newPlayerName = playerNameSetter.GetInputName();
        Player.Instance.CharactorName = newPlayerName;

        Debug.Log("設定完成");
        yield return null;
    }








    // 時間推進
    public IEnumerator PassToTime(DayTime targetDayTime, bool PlayAnimation = true, string EventName = "", DailyEventAnimationType animationType = DailyEventAnimationType.None)
    {
        int hoursNeed = TimeFlowSystem.Instance.GetHoursNeededToReach(targetDayTime);
        Debug.Log($"目前 {TimeFlowSystem.Instance.CurrentClockHour} 點，前往 {targetDayTime} 需要經過 {hoursNeed} 小時");

        yield return PassingHour(hoursNeed, PlayAnimation, EventName, animationType);
    }

    public IEnumerator PassToTime(int hours, bool PlayAnimation = true, string EventName = "", DailyEventAnimationType animationType = DailyEventAnimationType.None)
    {
        int hoursNeed = TimeFlowSystem.Instance.GetHoursNeededToReach(hours);
        Debug.Log($"目前 {TimeFlowSystem.Instance.CurrentClockHour} 點，前往 {hours} 需要經過 {hoursNeed} 小時");
        yield return PassingHour(hoursNeed, PlayAnimation, EventName, animationType);
    }
    public IEnumerator PassingHour(int PassingHours, bool PlayAnimation = true, string EventName = "", DailyEventAnimationType animationType = DailyEventAnimationType.None)
    {
        if (PassingHours <= 0) yield break;

        int oldTotalHour = TimeFlowSystem.Instance.CurrentClockHour;
        int nextTargetTotalHour = TimeFlowSystem.Instance.GetNextClockHour(PassingHours);
        WeatherType weatherBefore = WeatherManager.Instance.CurrentWeather;

        GameTransistion.Instance.UpdateTimeChangeAnimationUi(EventName, oldTotalHour, nextTargetTotalHour % 24, animationType);

        // 1. 播放日常事件的時間流逝動畫
        if (PlayAnimation)
        {
            GameTransistion.Instance.SetBgiType(GameTransitionBgiType.Normal);
            yield return GameTransistion.Instance.PlayTransition(GameTransitionType.clockEnter);
            yield return GameTransistion.Instance.TimeChangeFadeIn();
            yield return GameTransistion.Instance.TimeChangeFadeOut();
        }

        // 2. 更新系統時間數據
        TimeFlowSystem.Instance.SetClock_Hour(nextTargetTotalHour);
        OnTimePassed?.Invoke(PassingHours, oldTotalHour);
        OnDisplay_DayTimeChange?.Invoke();

        bool isWeatherChanged = (weatherBefore != WeatherManager.Instance.CurrentWeather);
        bool isNextDay = nextTargetTotalHour >= 24;

        if (!PlayAnimation && (isWeatherChanged || isNextDay))
        {
            yield return GameTransistion.Instance.PlayTransition(GameTransitionType.clockEnter);
        }

        // 3. 處理換日演出
        if (isNextDay)
        {
            WeakDaysManager.Instance.NextDay();
            GameTransistion.Instance.SetBgiType(GameTransitionBgiType.ChangeColor);
            yield return DisplayNewDayAnimation();
            yield return EventManager.Instance.TryExecuteStory(EventKey.OnNewDay);
        }


        // 4. 處理天氣演出 (★ 將 Invoke 移到這裡，確保換日結束後才觸發天氣 UI ★)
        if (isWeatherChanged)
        {
            GameTransistion.Instance.SetBgiType(GameTransitionBgiType.ChangeColor);
            yield return GameTransistion.Instance.DisplayEnterOnWeatherChange();
            OnDisplay_WeatherChange?.Invoke(); // 與 ChangeWeatherTo() 保持一致
            yield return GameTransistion.Instance.DisplayExitOnWeatherChange();
        }

        // 5. 收尾與退出轉場
        if (!PlayAnimation && (isWeatherChanged || isNextDay))
            StartCoroutine(GameTransistion.Instance.PlayTransition(GameTransitionType.clockExit));

        if (PlayAnimation)
        {
            GameTransistion.Instance.SetBgiType(GameTransitionBgiType.Normal);
            StartCoroutine(GameTransistion.Instance.PlayTransition(GameTransitionType.clockExit));
        }

        yield return WeatherManager.Instance.ChackWeather();
    }

    private IEnumerator DisplayNewDayAnimation()
    {
        yield return GameTransistion.Instance.DisplayEnterOnDateChange();
        OnDisplay_DateChange.Invoke();
        yield return GameTransistion.Instance.DisplayExitOnDateChange();
    }







    // 天氣變化
    public IEnumerator ChangeWeatherTo(WeatherType targetWeather)
    {
        WeatherManager.Instance.ChangeWeatherTo(targetWeather);
        yield return GameTransistion.Instance.PlayTransition(GameTransitionType.clockEnter);
        yield return GameTransistion.Instance.DisplayEnterOnWeatherChange();
        OnDisplay_WeatherChange.Invoke();
        yield return GameTransistion.Instance.DisplayExitOnWeatherChange();
        yield return GameTransistion.Instance.PlayTransition(GameTransitionType.clockExit);
    }

    public void changeWeatherTo(WeatherType targetWeather)
    {
        WeatherManager.Instance.ChangeWeatherTo(targetWeather);
        OnDisplay_WeatherChange.Invoke();
    }




    //  日常事件
    public IEnumerator OnInteractObj(InteractableObject Obj_, CharactorName charactorName = CharactorName.None)
    {
        List<DailyEvent> Options = Obj_.events;
        yield return Obj_.OnClickDisplay();
        ShowDailyEventSelectPanel(Obj_.Name , Options, charactorName);
    }

    public void ShowDailyEventSelectPanel(string CallerName, List<DailyEvent> events, CharactorName charactorName = CharactorName.None, bool CanClosePanel = true)
    {
        string eventName = "";
        foreach (DailyEvent e in events){ eventName += $"{e.EventName}  "; }
        Debug.Log($"[{CallerName}] Call > ShowDailyEventSelectPanel {eventName}");

        if (charactorName == CharactorName.Hina) { Hina.Instance.OnCall(); }
        if (charactorName == CharactorName.Kaoru) { /*Hina.Instance.OnCall();*/ }
        DailyEventPanel.Instance.SetupOptionPanel(events, CanClosePanel);
        DailyEventPanel.Instance.ShowEventPanel();
    }

    public void ProcessDailyEvent(DailyEvent dailyEvent)
    {
        DailyEventPanel.Instance.CloseEventPanel();
        StartCoroutine(StartEventFinish(dailyEvent));
    }

    private IEnumerator StartEventFinish(DailyEvent dailyEvent)
    {
        LocationManager.Instance.SetActiveMapInteractable(false);
        yield return dailyEvent.EventEnter();
        yield return LocationManager.Instance.StayLocation();
        LocationManager.Instance.SetActiveMapInteractable(true);
    }









    // 地點切換
    public IEnumerator SwichLocation(string CallerName ,LocationType locationType, int passingHour = 0)
    {
        Debug.Log($"[{CallerName}] > SwichLocation {locationType}");

        GameTransistion.Instance.UpdateLocationAnimationUi(locationType.ToString(), passingHour);

        yield return LocationManager.Instance.OnExitActiveLocationMap();

        GameTransistion.Instance.SetBgiType(GameTransitionBgiType.Normal);
        StartCoroutine(GameTransistion.Instance.PlayTransition(GameTransitionType.circleEnter));
        yield return GameTransistion.Instance.PlayLocationTransistionEnter();
        yield return LocationManager.Instance.ColseActiveLocationMap();

        yield return PassingHour(passingHour, false);
        LocationManager.Instance.SwichLocation(locationType);
        CharacterManager.Instance.MoveCharactor(CharactorName.Player, locationType);

        DailyEventPanel.Instance.CloseEventPanel();
        ShopManager.Instance.CloseShop();
        ConfirmationPopup.Instance.Hide();


        StartCoroutine(GameTransistion.Instance.PlayLocationTransistionExit());
        StartCoroutine(GameTransistion.Instance.PlayTransition(GameTransitionType.circleExit));
        yield return LocationManager.Instance.ShowActiveLocationMap();
        yield return LocationManager.Instance.OnEnterActiveLocationMap();

        LocationManager.Instance.UpdateActiveLocationMap();
    }








    // 劇情撥放
    public IEnumerator PlayScenario(string ScenarioTitleName)
    {
        yield return DialogManager.Instance.PlayScenario(ScenarioTitleName);
    }

    public IEnumerator PlayDynamicDialog(string title, bool isBgTransparent, string bgImageName, params DynamicDialogLine[] lines)
    {
        if (DialogManager.Instance != null)
        {
            yield return DialogManager.Instance.PlayDynamicDialog(title, isBgTransparent, bgImageName, lines);
        }
        else
        {
            Debug.LogError("[GameController] 找不到 DialogManager，無法播放動態劇本！");
        }
    }

    public IEnumerator PlayDynamicDialog(string title, params DynamicDialogLine[] lines)
    {
        if (DialogManager.Instance != null)
        {
            yield return DialogManager.Instance.PlayDynamicDialog(title, true, "", lines);
        }
        else
        {
            Debug.LogError("[GameController] 找不到 DialogManager，無法播放動態劇本！");
        }
    }





    // ==========================================
    // 霏那情緒與被動天氣系統 (協程版)
    // ==========================================

    public IEnumerator ChangeHinaMood(HinaMood newMood)
    {
        if (Hina.Instance.CurrentMood == newMood) yield break;

        HinaMood targetMood = newMood;

        // 強制轉換邏輯
        if (Hina.Instance.CurrentMood == HinaMood.Excited)
        {
            targetMood = HinaMood.Happy;
            Debug.Log("從興奮狀態改變，強制轉化為：開心");
        }
        else if (Hina.Instance.CurrentMood == HinaMood.Ashamed)
        {
            targetMood = HinaMood.Shy;
            Debug.Log("從羞恥狀態脫離，強制轉化為：害羞");
        }

        HinaMood oldMood = Hina.Instance.CurrentMood;
        Hina.Instance.CurrentMood = targetMood;
        Debug.Log($"霏那的情緒變成了：{Hina.Instance.GetHinaMoodStringCN(targetMood)}");

        // 如果進入了羞恥狀態，重置 Bad End 倒數計時器
        if (targetMood == HinaMood.Ashamed)
        {
            Hina.Instance.ashamedHoursLeft = 24;
        }

        if (oldMood != targetMood)
        {
            Debug.Log($"⚠️ 霏那的心情從【{Hina.Instance.GetHinaMoodStringCN(oldMood)}】變成了【{Hina.Instance.GetHinaMoodStringCN(targetMood)}】！");
        }
    }

    public IEnumerator ImproveHinaMood()
    {
        HinaMood oldMood = Hina.Instance.CurrentMood;
        HinaMood targetMood = oldMood;
        Hina.Instance.addHappyCount();
        switch (oldMood)
        {
            case HinaMood.Sad:
            case HinaMood.Angry:
            case HinaMood.Anxious:
            case HinaMood.Disgusted:
                targetMood = HinaMood.Normal;
                break;
            case HinaMood.Normal:
            case HinaMood.Calm:
            case HinaMood.Bored:
                targetMood = HinaMood.Happy;
                break;
            case HinaMood.Happy:
                targetMood = (UnityEngine.Random.value > 0.5f) ? HinaMood.Excited : HinaMood.Confident;
                break;
            case HinaMood.Ashamed:
                targetMood = HinaMood.Shy;
                break;
            case HinaMood.Shy:
                targetMood = HinaMood.Normal;
                break;
        }

        if (targetMood != oldMood)
        {
            yield return ChangeHinaMood(targetMood);
            // 改在情緒確實變好後，機率觸發晴天
            yield return TryPassiveWeatherChange(WeatherType.Sunny);
        }
    }

    public IEnumerator WorsenHinaMood()
    {
        HinaMood oldMood = Hina.Instance.CurrentMood;
        HinaMood targetMood = oldMood;
        Hina.Instance.addSadCount();
        switch (oldMood)
        {
            case HinaMood.Excited:
            case HinaMood.Confident:
                targetMood = HinaMood.Happy;
                break;
            case HinaMood.Happy:
                targetMood = HinaMood.Normal;
                break;
            case HinaMood.Normal:
            case HinaMood.Calm:
            case HinaMood.Bored:
                if (Hina.Instance.Pressure >= 80) targetMood = HinaMood.Angry;
                else if (Hina.Instance.Pressure >= 50) targetMood = HinaMood.Anxious;
                else targetMood = HinaMood.Sad;
                break;
            case HinaMood.Sad:
                if (Hina.Instance.Pressure >= 70) targetMood = HinaMood.Disgusted;
                break;
        }

        if (targetMood != oldMood)
        {
            yield return ChangeHinaMood(targetMood);
            // 改在情緒確實變差後，機率觸發雨天
            yield return TryPassiveWeatherChange(WeatherType.Rainy);
        }
    }

    private IEnumerator TryPassiveWeatherChange(WeatherType targetWeather)
    {
        float maxAbilityForControl = 100f;
        float baseOutControlChance = 80f;

        float abilityFactor = Mathf.Clamp(Hina.Instance.HinaAbilityValues, 0, maxAbilityForControl) / maxAbilityForControl;
        float actualChance = baseOutControlChance * (1f - abilityFactor);

        if (UnityEngine.Random.Range(0f, 100f) < actualChance)
        {
            if (targetWeather != WeatherType.Null && WeatherManager.Instance.CurrentWeather != targetWeather)
            {
                Debug.Log($"🌧️ 被動天氣失控觸發！機率:{actualChance}%，因情緒改變，天氣轉為:{targetWeather}");

                // 播放動態對話提示玩家
                yield return PlayDynamicDialog(
                    "系統提示",
                    new DynamicDialogLine("OS", "天氣似乎受到了霏那情緒起伏的影響...")
                );

                // 呼叫原本寫好的天氣過場動畫
                yield return ChangeWeatherTo(targetWeather);
            }
        }
    }




    // ==========================================
    // 啟動額外小遊戲
    // ==========================================
    
    //public Play





    //安全模式開關

    public void SetSaveMode(bool saveMode)
    {
        Debug.Log($"安全模式設定 = {saveMode}"); 
        isSafeMode = saveMode;
        OnSafeModeChange?.Invoke(isSafeMode);
    }
}
