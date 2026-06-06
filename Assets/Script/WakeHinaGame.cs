using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// --- 結局與列舉 ---
public enum WakeHinaResault { Happy, Angry, Fail, GiveUp }
public enum WakeHinaGameMode { Normal, AlwaysFail }
public enum BodyPart { Head, Body, Waist } // 新增：觸摸部位

public class WakeHinaGame : MonoBehaviour
{
    public static WakeHinaGame Instance;
    public bool IsGameFinished { get; private set; } = false;

    public event UnityAction<WakeHinaResault> OnGameFinishResult;

    [Header("UI 面板 (父物件)")]
    [SerializeField] GameObject GamePanel;
    [SerializeField] GameObject HinaTalkPanel;
    [SerializeField] GameObject ActionHintPanel;

    [Header("UI 元件")]
    [SerializeField] TMP_Text ActionHint;
    [SerializeField] TMP_Text HinaTalk;
    [SerializeField] Image HinaImage;
    [SerializeField] Slider PowerSlider;
    [SerializeField] Button GiveUpBtn;

    [Header("互動區域 (需掛載 EventTrigger)")]
    [SerializeField] GameObject HeadBtn;
    [SerializeField] GameObject BodyBtn;
    [SerializeField] GameObject WaistBtn;
    [SerializeField] Button UseDollBtn; // 新增：使用晴天娃娃的按鈕

    [Header("游標設定")]
    [SerializeField] Texture2D interactCursor;   // 可觸摸游標
    [SerializeField] Texture2D forbiddenCursor;  // 新增：禁止觸摸游標
    [SerializeField] Vector2 cursorHotspot = Vector2.zero;

    [Header("觸摸限制設定 (好感度門檻)")]
    [SerializeField] int bodyTouchFavorabilityReq = 30;  // 摸身體的好感度需求
    [SerializeField] int waistTouchFavorabilityReq = 60; // 摸腰部的好感度需求

    [Header("遊戲設定")]
    [SerializeField] float maxHoldTime = 2.0f;
    private WakeHinaGameMode currentGameMode = WakeHinaGameMode.Normal; // 當前遊戲模式


    [Header("道具使用設定")]
    [SerializeField] string dollItemID = "CR_2"; // 填入你在 ItemData 裡設定的晴天娃娃 ID
    [TextArea] public string dollEndText = "早安~❤";
    [TextArea] public string dollEndHintText = "使用了神奇的晴天娃娃，讓霏那開心地醒來了！";

    // --- 霏那的回應 ---
    [Header("霏那的回應設定")]
    [TextArea] public List<string> tooLightResponses;
    [TextArea] public List<string> perfectResponses;
    [TextArea] public List<string> tooHardResponses;

    [Header("動作結果提示")]
    public string hintTooLight = "力道太輕了...";
    public string hintPerfect = "力道完美！";
    public string hintTooHard = "力道太大了！";
    public string hintCharging = "蓄力中...";
    public string hintStart = "試著叫醒霏那吧(摸她)";
    public string hintForbidden = "現在還不能摸那裡..."; // 新增：無法觸摸時的提示

    [Header("結局霏那對話")]
    [TextArea] public string happyEndText = "霏那開心地醒來了！\n早安~❤";
    [TextArea] public string angryEndText = "霏那生氣地醒來了！\n你很煩欸！💢";
    [TextArea] public string failEndText = "機會用光了，霏那完全沒醒......";
    [TextArea] public string giveUpEndText = "Zzz... Zzz...";

    [Header("結局系統提示")]
    [TextArea] public string happyEndHintText = "霏那開心地醒來了！";
    [TextArea] public string angryEndHintText = "霏那生氣地醒來了！";
    [TextArea] public string failEndHintText = "霏那完全沒醒......";
    [TextArea] public string giveUpEndHintText = "讓霏那繼續睡覺...";

    // 內部狀態
    private float currentHoldTime = 0f;
    private bool isHolding = false;
    private bool isInputLocked = false;

    private float minPerfectTime;
    private float maxPerfectTime;

    private int attemptsLeft = 3;
    private int perfectCount = 0;
    private int hardCount = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // 將按鈕與部位對應綁定
        SetupButton(HeadBtn, BodyPart.Head);
        SetupButton(BodyBtn, BodyPart.Body);
        SetupButton(WaistBtn, BodyPart.Waist);

        if (GiveUpBtn != null)
        {
            GiveUpBtn.onClick.AddListener(OnGiveUpButton);
        }
        // 新增：綁定晴天娃娃按鈕
        if (UseDollBtn != null)
        {
            UseDollBtn.onClick.AddListener(OnUseDollButton);
        }
        if (GamePanel != null) GamePanel.SetActive(false);
        if (HinaTalkPanel) HinaTalkPanel.SetActive(false);
        if (ActionHintPanel) ActionHintPanel.SetActive(false);
        if (PowerSlider) PowerSlider.gameObject.SetActive(false);
    }

    // 新增：允許傳入遊戲模式的開局方法
    public void OpenGame(WakeHinaGameMode mode = WakeHinaGameMode.Normal)
    {
        currentGameMode = mode;
        if (GamePanel != null) GamePanel.SetActive(true);
        IsGameFinished = false;
        StartCoroutine(StartWakeHina());
    }

    public IEnumerator StartWakeHina()
    {
        attemptsLeft = 4;
        perfectCount = 0;
        hardCount = 0;
        isInputLocked = false;

        HinaTalk.text = "Zzz...";

        HinaImage.sprite = ImageManager.Instance.GetCgByName("CG_OnBedHina_Morning_Sleep");
        /*
        if (WeatherManager.Instance.CurrentWeather != WeatherType.Sunny)
            HinaImage.sprite = ImageManager.Instance.GetCgByName("CG_OnBedHina_Night_Sleep");
        else
            HinaImage.sprite = ImageManager.Instance.GetCgByName("CG_OnBedHina_Morning_Sleep");
        */
        if (HinaTalkPanel) HinaTalkPanel.SetActive(true);

        if (ActionHintPanel) ActionHintPanel.SetActive(true);
        ActionHint.text = hintStart;
        // 新增：檢查背包裡有沒有晴天娃娃，決定是否顯示按鈕
        if (UseDollBtn != null)
        {
            ItemData dollData = InventoryManager.Instance.GetItemDataByID(dollItemID);
            bool hasDoll = false;
            if (dollData != null)
            {
                var slot = InventoryManager.Instance.myBag.Find(x => x.item == dollData);
                hasDoll = (slot != null && slot.quantity > 0);
            }
            UseDollBtn.interactable = hasDoll;
        }
        RandomizePerfectZone();
        ResetPowerBar();

        yield return null;
    }

    void Update()
    {
        if (IsGameFinished || isInputLocked) return;

        if (isHolding)
        {
            currentHoldTime += Time.deltaTime;
            PowerSlider.value = currentHoldTime / maxHoldTime;

            if (currentHoldTime >= maxHoldTime)
            {
                OnReleaseButton();
            }
        }
    }

    void RandomizePerfectZone()
    {
        float center = Random.Range(0.5f, 1.5f);
        float halfWidth = 0.2f;
        minPerfectTime = center - halfWidth;
        maxPerfectTime = center + halfWidth;
    }

    void HandleResult(float time)
    {
        attemptsLeft--;
        string responseText = "";
        string resultHintText = "";

        // 【新增】：如果是必敗模式，無論力道多少都當作叫不醒 (太輕)
        if (currentGameMode == WakeHinaGameMode.AlwaysFail)
        {
            responseText = GetRandomText(tooLightResponses, "Zzz... (睡得非常沉)");
            resultHintText = "不管怎麼叫，她都完全沒反應...";
        }
        else
        {
            // 原本的正常判定邏輯
            if (time < minPerfectTime)
            {
                responseText = GetRandomText(tooLightResponses, "Zzz... <sprite name=\"sleep\">");
                resultHintText = hintTooLight;
            }
            else if (time > maxPerfectTime)
            {
                responseText = GetRandomText(tooHardResponses, "不要吵我... <sprite name=\"angry\">");
                hardCount++;
                resultHintText = hintTooHard;
            }
            else
            {
                responseText = GetRandomText(perfectResponses, "嗯... <sprite name=\"blush\">");
                perfectCount++;
                resultHintText = hintPerfect;
            }
        }

        StartCoroutine(ReactionSequence(responseText, resultHintText));
    }

    IEnumerator ReactionSequence(string hinaText, string hintText)
    {
        isInputLocked = true;
        if (PowerSlider) PowerSlider.gameObject.SetActive(false);

        if (HinaTalkPanel) HinaTalkPanel.SetActive(true);
        yield return StartCoroutine(TypewriterEffect(HinaTalk, hinaText));

        if (ActionHintPanel) ActionHintPanel.SetActive(true);
        yield return StartCoroutine(TypewriterEffect(ActionHint, hintText));

        yield return new WaitForSeconds(0.5f);

        bool isEnd = CheckEndConditions();

        if (!isEnd)
        {
            RandomizePerfectZone();
            isInputLocked = false;
            UpdateAttemptsHint();
            ResetPowerBar();
            if (PowerSlider) PowerSlider.gameObject.SetActive(true);
        }
    }

    void UpdateAttemptsHint()
    {
        if (ActionHintPanel) ActionHintPanel.SetActive(true);
        ActionHint.text = $"剩餘機會: {attemptsLeft}";
    }

    bool CheckEndConditions()
    {
        if (perfectCount >= 1)
        {
            EndGame(WakeHinaResault.Happy);
            return true;
        }
        else if (hardCount >= 2)
        {
            EndGame(WakeHinaResault.Angry);
            return true;
        }
        else if (attemptsLeft <= 0)
        {
            EndGame(WakeHinaResault.Fail);
            return true;
        }
        return false;
    }

    IEnumerator TypewriterEffect(TMP_Text targetText, string fullText)
    {
        targetText.text = "";
        foreach (char c in fullText)
        {
            targetText.text += c;
            yield return new WaitForSeconds(0.05f);
        }
    }
    // --- 新增：使用晴天娃娃的方法 ---
    public void OnUseDollButton()
    {
        if (IsGameFinished || isInputLocked) return;

        ItemData dollData = InventoryManager.Instance.GetItemDataByID(dollItemID);
        if (dollData != null)
        {
            // 消耗一個晴天娃娃 (如果企劃需求是不消耗，把這行註解掉即可)
            InventoryManager.Instance.RemoveItem(dollData, 1);
        }

        // 直接觸發開心結局，並傳入專屬對話。這個呼叫完全無視 currentGameMode (AlwaysFail)
        EndGame(WakeHinaResault.Happy, dollEndText, dollEndHintText);

        // 隱藏按鈕，避免玩家在動畫期間連點
        if (UseDollBtn != null) UseDollBtn.gameObject.SetActive(false);
    }
    public void OnGiveUpButton()
    {
        if (IsGameFinished || isInputLocked) return;
        EndGame(WakeHinaResault.GiveUp);
    }
    void EndGame(WakeHinaResault endType, string overrideTalk = "", string overrideHint = "")
    {
        if (Hina.Instance == null) return;
        isInputLocked = true;

        string finalTalk = "";
        string finalHint = "";

        switch (endType)
        {
            case WakeHinaResault.Happy:
                HinaImage.sprite = ImageManager.Instance.GetCgByName("CG_OnBedHina_Morning_Happy");
                finalTalk = string.IsNullOrEmpty(overrideTalk) ? happyEndText : overrideTalk;
                finalHint = string.IsNullOrEmpty(overrideHint) ? happyEndHintText : overrideHint;
                // (已移除數值修改，移交外部處理)
                break;

            case WakeHinaResault.Angry:
                HinaImage.sprite = ImageManager.Instance.GetCgByName("CG_OnBedHina_Morning_Angry");
                finalTalk = angryEndText;
                finalHint = angryEndHintText;
                // (已移除數值修改，移交外部處理)
                break;

            case WakeHinaResault.Fail:
            case WakeHinaResault.GiveUp:
                HinaImage.sprite = ImageManager.Instance.GetCgByName("CG_OnBedHina_Morning_Sleep");
                finalTalk = endType == WakeHinaResault.Fail ? failEndText : giveUpEndText;
                finalHint = endType == WakeHinaResault.Fail ? failEndHintText : giveUpEndHintText;
                // (已移除數值修改，移交外部處理)
                break;
        }

        // 發送事件告訴外部遊戲結果，然後開始播結尾動畫
        OnGameFinishResult?.Invoke(endType);
        StartCoroutine(EndSequence(finalTalk, finalHint));
    }

    IEnumerator EndSequence(string hinaText, string hintText)
    {
        if (PowerSlider) PowerSlider.gameObject.SetActive(false);
        if (HinaTalkPanel) HinaTalkPanel.SetActive(true);
        yield return StartCoroutine(TypewriterEffect(HinaTalk, hinaText));

        if (ActionHintPanel) ActionHintPanel.SetActive(true);
        yield return StartCoroutine(TypewriterEffect(ActionHint, hintText));

        yield return new WaitForSeconds(0.5f);

        if (GamePanel != null) GamePanel.SetActive(false);
        IsGameFinished = true;

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    string GetRandomText(List<string> list, string defaultText)
    {
        if (list == null || list.Count == 0) return defaultText;
        return list[Random.Range(0, list.Count)];
    }

    // ==========================================
    // =         核心新增：動態觸碰判斷           =
    // ==========================================

    /// <summary>
    /// 檢查當前狀態是否允許觸摸該部位
    /// </summary>
    private bool CanTouch(BodyPart part)
    {
        if (Hina.Instance == null) return true; // 若無實例防呆處理

        // 如果她處於生氣或極度抗拒的狀態，可能哪裡都不給碰（視企劃需求保留）
        if (Hina.Instance.IsInteractionLimited() && Hina.Instance.CurrentMood != HinaMood.Shy)
        {
            return false;
        }

        // 依據部位檢查好感度
        switch (part)
        {
            case BodyPart.Head:
                return true; // 摸頭通常不需要太高門檻
            case BodyPart.Body:
                return Hina.Instance.Favorability >= bodyTouchFavorabilityReq;
            case BodyPart.Waist:
                return Hina.Instance.Favorability >= waistTouchFavorabilityReq;
            default:
                return false;
        }
    }

    // --- 輸入事件 (加入部位參數) ---
    public void OnPressButton(BodyPart part)
    {
        if (IsGameFinished || attemptsLeft <= 0 || isInputLocked) return;

        // 【新增】：如果不允許觸摸，彈出提示並阻止遊戲進行
        if (!CanTouch(part))
        {
            if (ActionHintPanel) ActionHintPanel.SetActive(true);
            ActionHint.text = hintForbidden;
            return;
        }

        isHolding = true;
        currentHoldTime = 0f;

        if (ActionHintPanel) ActionHintPanel.SetActive(true);
        ActionHint.text = hintCharging;

        if (PowerSlider) PowerSlider.gameObject.SetActive(true);
    }

    public void OnReleaseButton()
    {
        if (IsGameFinished || !isHolding || isInputLocked) return;

        isHolding = false;
        HandleResult(currentHoldTime);
        ResetPowerBar();
    }

    // --- 游標控制 (加入部位參數) ---
    public void OnPointerEnter(BodyPart part)
    {
        if (IsGameFinished || isInputLocked) return;

        // 【新增】：動態切換游標
        Texture2D cursorToUse = CanTouch(part) ? interactCursor : forbiddenCursor;

        if (cursorToUse != null)
        {
            Cursor.SetCursor(cursorToUse, cursorHotspot, CursorMode.Auto);
        }
    }

    public void OnPointerExit()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    void ResetPowerBar()
    {
        currentHoldTime = 0;
        if (PowerSlider) PowerSlider.value = 0;
    }

    // 修改：傳入 BodyPart
    void SetupButton(GameObject btnObj, BodyPart part)
    {
        if (btnObj == null) return;
        EventTrigger trigger = btnObj.GetComponent<EventTrigger>();
        if (trigger == null) trigger = btnObj.AddComponent<EventTrigger>();

        // 按下
        EventTrigger.Entry entryDown = new EventTrigger.Entry();
        entryDown.eventID = EventTriggerType.PointerDown;
        entryDown.callback.AddListener((data) => { OnPressButton(part); });
        trigger.triggers.Add(entryDown);

        // 放開
        EventTrigger.Entry entryUp = new EventTrigger.Entry();
        entryUp.eventID = EventTriggerType.PointerUp;
        entryUp.callback.AddListener((data) => { OnReleaseButton(); });
        trigger.triggers.Add(entryUp);

        // 滑鼠進入 (切換游標)
        EventTrigger.Entry entryEnter = new EventTrigger.Entry();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((data) => { OnPointerEnter(part); });
        trigger.triggers.Add(entryEnter);

        // 滑鼠離開 (恢復游標)
        EventTrigger.Entry entryExit = new EventTrigger.Entry();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((data) => { OnPointerExit(); });
        trigger.triggers.Add(entryExit);
    }
}