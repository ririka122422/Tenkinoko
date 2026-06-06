using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 睡覺小遊戲控制器。
/// Phase 1：入睡前，顯示霏那躺在床上並播放短劇情。
/// Phase 2：輾轉難眠（壓力 >= 30），時間靜默推至 23 點，顯示輾轉圖並提供「繼續睡覺」/「關心霏那」選項。
/// Phase 3：夜襲互動，衣物拖拉（附好感度門檻）+ 頭部長壓 QTE（最多 3 次）。
/// 使用方式：呼叫 OpenGame()，等待 IsGameFinished，再讀取 PendingFavorability 和 NightRaidOccurred。
/// </summary>
public class SleepGame : MonoBehaviour
{
    public static SleepGame Instance { get; private set; }
    public bool IsGameFinished { get; private set; } = false;

    /// <summary>夜襲期間累積的好感度，遊戲結束後由 Sleep 事件統一套用。</summary>
    public int PendingFavorability { get; private set; } = 0;

    /// <summary>玩家是否選擇關心霏那並進入 Phase 3。</summary>
    public bool NightRaidOccurred { get; private set; } = false;

    // ==========================================
    // === Inspector Fields
    // ==========================================

    [Header("根面板")]
    [SerializeField] GameObject RootPanel;

    [Header("黑幕轉場 (請放在所有子物件最上層)")]
    [SerializeField] Image FadeOverlay;
    [SerializeField] float fadeInDuration = 0.5f;
    [SerializeField] float fadeOutDuration = 0.4f;

    [Header("背景圖片")]
    [SerializeField] Image BackgroundImage;
    [Tooltip("Phase 1：霏那躺在床上（正常入睡）")]
    [SerializeField] Sprite Sprite_HinaOnBed;
    [Tooltip("Phase 2：霏那輾轉難眠（壓力 >= 30 時切換）")]
    [SerializeField] Sprite Sprite_HinaRestless;

    [Header("Phase 1 & 2 — 故事文字")]
    [SerializeField] GameObject StoryPanel;
    [SerializeField] TMP_Text StoryText;
    [SerializeField] float typeSpeed = 0.04f;

    [Header("Phase 2 — 選項按鈕")]
    [SerializeField] GameObject ChoicePanel;
    [SerializeField] Button Btn_ContinueSleep;
    [SerializeField] Button Btn_CareHina;

    [Header("Phase 3 — 夜襲面板")]
    [SerializeField] GameObject NightRaidPanel;
    [SerializeField] TMP_Text NightRaidHintText;
    [SerializeField] Button EndRaidBtn;

    [Header("Phase 3 — 上衣互動")]
    [SerializeField] Image TopImage;
    [Tooltip("Index 0 = 穿最多（全穿），最後 index = 脫最多")]
    [SerializeField] List<Sprite> TopSprites;
    [Tooltip("脫到該 index 所需的最低好感度（Index 0 填 0）")]
    [SerializeField] List<int> TopFavThresholds;
    [SerializeField] GameObject TopInteractArea;

    [Header("Phase 3 — 下身互動")]
    [SerializeField] Image BottomImage;
    [SerializeField] List<Sprite> BottomSprites;
    [SerializeField] List<int> BottomFavThresholds;
    [SerializeField] GameObject BottomInteractArea;

    [Header("Phase 3 — 頭部 QTE")]
    [Tooltip("長壓觸發 QTE 的互動區域")]
    [SerializeField] GameObject HeadInteractArea;
    [SerializeField] GameObject QTEPanel;
    [SerializeField] Slider QTESlider;
    [Tooltip("Good 判定區（黃色區塊的 RectTransform）")]
    [SerializeField] RectTransform QTEGoodZone;
    [Tooltip("Perfect 判定區（橘色區塊的 RectTransform）")]
    [SerializeField] RectTransform QTEGreatZone;
    [SerializeField] TMP_Text QTEHintText;
    [SerializeField] TMP_Text QTECountText;
    [SerializeField] float qtePointerSpeed = 1.2f;
    [Range(0.1f, 0.5f)]
    [SerializeField] float qteGoodWidth = 0.25f;
    [Range(0.02f, 0.1f)]
    [SerializeField] float qteGreatWidth = 0.08f;
    [SerializeField] int maxQTEUses = 3;

    [Header("安全模式遮罩")]
    [SerializeField] Button SwichSafeMaskBtn;
    [SerializeField] GameObject SafeMask;
    [SerializeField] TMP_Text SafeModeHint;

    [Header("安全模式 — 關心霏那劇情")]
    [Tooltip("安全模式下按「關心霏那」後切換的霏那開心背景圖")]
    [SerializeField] Sprite Sprite_HinaHappy_Safe;

    [Header("拖動閾值 (px)")]
    [SerializeField] float dragThreshold = 50f;

    // ==========================================
    // === 私有狀態
    // ==========================================

    private int currentTopLayer = 0;
    private int currentBottomLayer = 0;
    private int qteUsed = 0;
    private bool isSafeMaskEnable = true;

    private bool isQTEHolding = false;
    private bool isQTELocked = false;
    private float qteTargetPosition = 0.5f;

    private Vector2 dragStartPos;
    private Coroutine typingCoroutine;

    private enum SleepPhase { Phase1, Phase2, Phase3 }
    private SleepPhase currentPhase;

    // ==========================================
    // === Unity Lifecycle
    // ==========================================

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (RootPanel != null) RootPanel.SetActive(false);
    }

    private void Start()
    {
        Btn_ContinueSleep?.onClick.AddListener(OnChooseContinueSleep);
        Btn_CareHina?.onClick.AddListener(OnChooseCareHina);
        EndRaidBtn?.onClick.AddListener(OnEndRaid);
        SwichSafeMaskBtn?.onClick.AddListener(ToggleSafeMode);

        SetupDragEvent(TopInteractArea, isTop: true);
        SetupDragEvent(BottomInteractArea, isTop: false);
        SetupHeadQTE();

        GameController.Instance.OnSafeModeChange += OnSafeModeChanged;
    }

    private void Update()
    {
        if (!isQTEHolding || isQTELocked || IsGameFinished || QTESlider == null) return;

        QTESlider.value += qtePointerSpeed * Time.deltaTime;
        if (QTESlider.value >= 1f)
        {
            QTESlider.value = 1f;
            OnQTERelease();
        }
    }

    // ==========================================
    // === 黑幕轉場
    // ==========================================

    private void SetOverlayAlpha(float alpha)
    {
        if (FadeOverlay == null) return;
        Color c = FadeOverlay.color;
        c.a = alpha;
        FadeOverlay.color = c;
        FadeOverlay.gameObject.SetActive(alpha > 0f);
    }

    private IEnumerator FadeFromBlack(float duration = -1f)
    {
        if (FadeOverlay == null) yield break;
        float dur = duration < 0f ? fadeInDuration : duration;

        FadeOverlay.gameObject.SetActive(true);
        Color c = FadeOverlay.color;
        c.a = 1f;
        FadeOverlay.color = c;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            c.a = Mathf.Lerp(1f, 0f, t);
            FadeOverlay.color = c;
            yield return null;
        }

        c.a = 0f;
        FadeOverlay.color = c;
        FadeOverlay.gameObject.SetActive(false);
    }

    private IEnumerator FadeToBlack(float duration = -1f)
    {
        if (FadeOverlay == null) yield break;
        float dur = duration < 0f ? fadeOutDuration : duration;

        FadeOverlay.gameObject.SetActive(true);
        Color c = FadeOverlay.color;
        c.a = 0f;
        FadeOverlay.color = c;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            c.a = Mathf.Lerp(0f, 1f, t);
            FadeOverlay.color = c;
            yield return null;
        }

        c.a = 1f;
        FadeOverlay.color = c;
    }

    // ==========================================
    // === 開啟遊戲（入口）
    // ==========================================

    public void OpenGame()
    {
        if (RootPanel != null) RootPanel.SetActive(true);

        IsGameFinished = false;
        PendingFavorability = 0;
        NightRaidOccurred = false;
        currentPhase = SleepPhase.Phase1;
        StoryText.text = "";

        // 安全模式初始化
        isSafeMaskEnable = true;
        if (SafeMask != null) SafeMask.SetActive(true);
        if (SwichSafeMaskBtn != null)
            SwichSafeMaskBtn.interactable = !GameController.Instance.isSafeMode;
        if (SafeModeHint != null)
            SafeModeHint.gameObject.SetActive(GameController.Instance.isSafeMode);

        if (ChoicePanel != null) ChoicePanel.SetActive(false);
        if (NightRaidPanel != null) NightRaidPanel.SetActive(false);
        if (QTEPanel != null) QTEPanel.SetActive(false);
        if (StoryPanel != null) StoryPanel.SetActive(true);

        // 開幕黑幕：直接蓋黑，再淡入
        SetOverlayAlpha(1f);

        StartCoroutine(Phase1Routine());
    }

    // ==========================================
    // === Phase 1：入睡前
    // ==========================================

    private IEnumerator Phase1Routine()
    {
        if (BackgroundImage != null && Sprite_HinaOnBed != null)
            BackgroundImage.sprite = Sprite_HinaOnBed;

        // 黑幕淡出，揭示畫面
        yield return StartCoroutine(FadeFromBlack());

        // 靜默將時間推進到 23 點（不播放過場動畫）
        if (GameController.Instance != null)
        {
            yield return GameController.Instance.PassToTime(23, PlayAnimation: false);
        }

        yield return Typewriter(StoryText, ".....");
        yield return new WaitForSeconds(0.8f);
        yield return Typewriter(StoryText, "房間裡的燈光熄滅了。");
        yield return new WaitForSeconds(0.8f);
        yield return Typewriter(StoryText, "霏那安靜地躺在床上。");
        yield return new WaitForSeconds(1.0f);

        if (Hina.Instance != null && Hina.Instance.Pressure >= 30)
            StartCoroutine(Phase2Routine());
        else
            StartCoroutine(EndGameSequence());
    }

    // ==========================================
    // === Phase 2：輾轉難眠
    // ==========================================

    private IEnumerator Phase2Routine()
    {
        currentPhase = SleepPhase.Phase2;

        yield return new WaitForSeconds(0.5f);

        // 黑幕轉場：切換至輾轉難眠背景
        yield return StartCoroutine(FadeToBlack());

        if (BackgroundImage != null && Sprite_HinaRestless != null)
            BackgroundImage.sprite = Sprite_HinaRestless;

        yield return StartCoroutine(FadeFromBlack());

        yield return Typewriter(StoryText, "...");
        yield return new WaitForSeconds(0.4f);
        yield return Typewriter(StoryText, "霏那好像睡得不太安穩。");
        yield return new WaitForSeconds(0.4f);
        yield return Typewriter(StoryText, "你隱約聽到她輾轉反側的聲音。");
        yield return new WaitForSeconds(1.0f);

        if (StoryPanel != null) StoryPanel.SetActive(false);
        if (ChoicePanel != null) ChoicePanel.SetActive(true);
        // 等待玩家按下選項按鈕
    }

    private void OnChooseContinueSleep()
    {
        if (currentPhase != SleepPhase.Phase2) return;
        if (ChoicePanel != null) ChoicePanel.SetActive(false);
        if (StoryPanel != null) StoryPanel.SetActive(true);
        StartCoroutine(ShowStoryThenEnd("你讓霏那自己調整，翻了個身繼續睡覺。"));
    }

    private void OnChooseCareHina()
    {
        if (currentPhase != SleepPhase.Phase2) return;
        if (ChoicePanel != null) ChoicePanel.SetActive(false);

        if (GameController.Instance.isSafeMode)
            StartCoroutine(SafeModeCareRoutine());
        else
            StartCoroutine(Phase3Routine());
    }

    private IEnumerator SafeModeCareRoutine()
    {
        NightRaidOccurred = true; // 讓 Event_Bed 的壓力扣除邏輯照常觸發

        if (StoryPanel != null) StoryPanel.SetActive(true);

        yield return Typewriter(StoryText, "你輕輕地走到霏那身旁，輕聲問她還好嗎。");
        yield return new WaitForSeconds(0.8f);
        yield return Typewriter(StoryText, "霏那睜開眼睛，看到是你，嘴角微微上揚。");
        yield return new WaitForSeconds(0.8f);
        yield return Typewriter(StoryText, "「...謝謝你來陪我。」她輕聲說道。");
        yield return new WaitForSeconds(1.0f);

        // 黑幕轉場：切換至霏那開心背景
        yield return StartCoroutine(FadeToBlack());

        if (BackgroundImage != null && Sprite_HinaHappy_Safe != null)
            BackgroundImage.sprite = Sprite_HinaHappy_Safe;

        yield return StartCoroutine(FadeFromBlack());

        yield return new WaitForSeconds(0.3f);
        yield return Typewriter(StoryText, "霏那的臉上浮現出安心的笑容，漸漸地閉上了眼睛。");
        yield return new WaitForSeconds(1.0f);

        PendingFavorability += 5;
        yield return StartCoroutine(EndGameSequence());
    }

    // ==========================================
    // === Phase 3：夜襲互動
    // ==========================================

    private IEnumerator Phase3Routine()
    {
        currentPhase = SleepPhase.Phase3;
        NightRaidOccurred = true;
        qteUsed = 0;
        currentTopLayer = 0;
        currentBottomLayer = 0;
        isQTELocked = false;
        isQTEHolding = false;

        // 黑幕轉場：先淡出為黑，切換面板，再淡入
        yield return StartCoroutine(FadeToBlack());

        if (StoryPanel != null) StoryPanel.SetActive(false);
        if (NightRaidPanel != null) NightRaidPanel.SetActive(true);
        if (QTEPanel != null) QTEPanel.SetActive(false);

        UpdateClothingUI();
        UpdateQTECountUI();
        SetNightRaidHint("靠近霏那，輕輕地觸碰她...");

        yield return StartCoroutine(FadeFromBlack());
    }

    // --- 衣物拖動 ---

    private void SetupDragEvent(GameObject interactObj, bool isTop)
    {
        if (interactObj == null) return;

        EventTrigger trigger = interactObj.GetComponent<EventTrigger>();
        if (trigger == null) trigger = interactObj.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        EventTrigger.Entry entryBegin = new EventTrigger.Entry();
        entryBegin.eventID = EventTriggerType.BeginDrag;
        entryBegin.callback.AddListener((data) =>
        {
            dragStartPos = ((PointerEventData)data).position;
        });
        trigger.triggers.Add(entryBegin);

        EventTrigger.Entry entryEnd = new EventTrigger.Entry();
        entryEnd.eventID = EventTriggerType.EndDrag;
        entryEnd.callback.AddListener((data) =>
        {
            OnDragEnd((PointerEventData)data, isTop);
        });
        trigger.triggers.Add(entryEnd);

        // 空 Drag entry，確保 BeginDrag/EndDrag 能正常觸發
        EventTrigger.Entry entryDrag = new EventTrigger.Entry();
        entryDrag.eventID = EventTriggerType.Drag;
        entryDrag.callback.AddListener((_) => { });
        trigger.triggers.Add(entryDrag);
    }

    private void OnDragEnd(PointerEventData data, bool isTop)
    {
        if (currentPhase != SleepPhase.Phase3 || IsGameFinished) return;

        float deltaY = data.position.y - dragStartPos.y;
        if (Mathf.Abs(deltaY) > dragThreshold)
            TryChangeClothing(isTop, deltaY < 0 ? 1 : -1); // 向下拖 = 脫衣 (index++)
    }

    private void TryChangeClothing(bool isTop, int direction)
    {
        List<Sprite> sprites = isTop ? TopSprites : BottomSprites;
        List<int> thresholds = isTop ? TopFavThresholds : BottomFavThresholds;
        int current = isTop ? currentTopLayer : currentBottomLayer;

        int newLayer = Mathf.Clamp(current + direction, 0, (sprites != null ? sprites.Count : 1) - 1);
        if (newLayer == current) return;

        if (newLayer > current) // 脫衣方向
        {
            int threshold = (thresholds != null && thresholds.Count > newLayer) ? thresholds[newLayer] : 0;

            if (Hina.Instance != null && Hina.Instance.Favorability < threshold)
            {
                // 好感度不足，直接結束夜襲
                SetNightRaidHint("霏那不安地動了一下，悄悄把衣物抓緊了...");
                StartCoroutine(EndRaidSequence(isNatural: false));
                return;
            }

            // 成功脫下一件衣物，累積 +1 好感
            PendingFavorability += 1;
            SetNightRaidHint("...");
        }

        if (isTop) currentTopLayer = newLayer;
        else currentBottomLayer = newLayer;

        UpdateClothingUI();
    }

    // --- 頭部 QTE ---

    private void SetupHeadQTE()
    {
        if (HeadInteractArea == null) return;

        EventTrigger trigger = HeadInteractArea.GetComponent<EventTrigger>();
        if (trigger == null) trigger = HeadInteractArea.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        EventTrigger.Entry entryDown = new EventTrigger.Entry();
        entryDown.eventID = EventTriggerType.PointerDown;
        entryDown.callback.AddListener((_) => OnQTEPress());
        trigger.triggers.Add(entryDown);

        EventTrigger.Entry entryUp = new EventTrigger.Entry();
        entryUp.eventID = EventTriggerType.PointerUp;
        entryUp.callback.AddListener((_) => OnQTERelease());
        trigger.triggers.Add(entryUp);
    }

    private void OnQTEPress()
    {
        if (currentPhase != SleepPhase.Phase3 || IsGameFinished || isQTELocked) return;
        if (qteUsed >= maxQTEUses) return;

        qteTargetPosition = Random.Range(0.2f, 0.8f);
        UpdateQTEZoneVisuals();

        if (QTEPanel != null) QTEPanel.SetActive(true);
        if (QTESlider != null) QTESlider.value = 0f;

        isQTEHolding = true;
        SetQTEHint("蓄力中...");
    }

    private void OnQTERelease()
    {
        if (!isQTEHolding || isQTELocked) return;
        isQTEHolding = false;

        float sliderVal = QTESlider != null ? QTESlider.value : 0f;
        float distance = Mathf.Abs(sliderVal - qteTargetPosition);

        qteUsed++;
        UpdateQTECountUI();

        if (distance <= qteGreatWidth / 2f)
        {
            PendingFavorability += 2;
            SetQTEHint("完美！霏那發出了滿足的輕語...");
        }
        else if (distance <= qteGoodWidth / 2f)
        {
            SetQTEHint("霏那輕輕地動了一下。");
        }
        else
        {
            SetQTEHint("霏那稍稍皺了皺眉...");
        }

        StartCoroutine(AfterQTERoutine());
    }

    private IEnumerator AfterQTERoutine()
    {
        isQTELocked = true;
        yield return new WaitForSeconds(1.2f);

        if (QTEPanel != null) QTEPanel.SetActive(false);
        if (QTESlider != null) QTESlider.value = 0f;

        if (qteUsed >= maxQTEUses)
        {
            yield return StartCoroutine(EndRaidSequence(isNatural: true));
        }
        else
        {
            isQTELocked = false;
            SetNightRaidHint($"還可以繼續... (剩餘 {maxQTEUses - qteUsed} 次)");
        }
    }

    private void UpdateQTEZoneVisuals()
    {
        if (QTEGoodZone != null)
        {
            QTEGoodZone.anchorMin = new Vector2(qteTargetPosition - qteGoodWidth / 2f, 0);
            QTEGoodZone.anchorMax = new Vector2(qteTargetPosition + qteGoodWidth / 2f, 1);
            QTEGoodZone.offsetMin = QTEGoodZone.offsetMax = Vector2.zero;
        }
        if (QTEGreatZone != null)
        {
            QTEGreatZone.anchorMin = new Vector2(qteTargetPosition - qteGreatWidth / 2f, 0);
            QTEGreatZone.anchorMax = new Vector2(qteTargetPosition + qteGreatWidth / 2f, 1);
            QTEGreatZone.offsetMin = QTEGreatZone.offsetMax = Vector2.zero;
        }
    }

    private void UpdateQTECountUI()
    {
        if (QTECountText != null)
            QTECountText.text = $"撫摸次數：{qteUsed} / {maxQTEUses}";
    }

    // --- 主動結束按鈕 ---

    private void OnEndRaid()
    {
        if (currentPhase != SleepPhase.Phase3 || IsGameFinished || isQTELocked) return;
        StartCoroutine(EndRaidSequence(isNatural: false));
    }

    // --- 夜襲結束序列（留在 Phase 3 面板，不切回背景圖）---

    private IEnumerator EndRaidSequence(bool isNatural)
    {
        isQTELocked = true;

        if (QTEPanel != null) QTEPanel.SetActive(false);

        // 直接在夜襲面板上顯示結尾劇情文字
        if (isNatural)
        {
            yield return Typewriter(NightRaidHintText, "霏那朦朧地睜開了眼睛...");
            yield return new WaitForSeconds(0.5f);
            yield return Typewriter(NightRaidHintText, "「...謝謝你陪著我。」");
            yield return new WaitForSeconds(0.8f);
            yield return Typewriter(NightRaidHintText, "她輕輕地閉上眼，沉沉地睡去了。");
        }
        else
        {
            yield return Typewriter(NightRaidHintText, "你輕輕地替霏那蓋好被子，悄悄地回到自己的房間。");
        }

        yield return new WaitForSeconds(1.0f);
        yield return StartCoroutine(EndGameSequence());
    }

    // ==========================================
    // === 結束遊戲序列
    // ==========================================

    private IEnumerator EndGameSequence()
    {
        // 淡出為黑幕，再關閉面板
        yield return StartCoroutine(FadeToBlack());
        if (RootPanel != null) RootPanel.SetActive(false);
        IsGameFinished = true;
    }

    private IEnumerator ShowStoryThenEnd(string text)
    {
        yield return Typewriter(StoryText, text);
        yield return new WaitForSeconds(1.0f);
        yield return StartCoroutine(EndGameSequence());
    }

    // ==========================================
    // === UI 輔助
    // ==========================================

    private void UpdateClothingUI()
    {
        if (TopImage != null && TopSprites != null && TopSprites.Count > currentTopLayer)
            TopImage.sprite = TopSprites[currentTopLayer];
        if (BottomImage != null && BottomSprites != null && BottomSprites.Count > currentBottomLayer)
            BottomImage.sprite = BottomSprites[currentBottomLayer];
    }

    private void SetNightRaidHint(string text)
    {
        if (NightRaidHintText != null) NightRaidHintText.text = text;
    }

    private void SetQTEHint(string text)
    {
        if (QTEHintText != null) QTEHintText.text = text;
    }

    /// <summary>打字機效果，可指定目標 TMP_Text。</summary>
    private IEnumerator Typewriter(TMP_Text target, string content)
    {
        if (target == null) yield break;
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypewriterEffect(target, content));
        yield return typingCoroutine;
    }

    private IEnumerator TypewriterEffect(TMP_Text target, string content)
    {
        target.text = "";
        foreach (char c in content)
        {
            target.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    private void ToggleSafeMode()
    {
        isSafeMaskEnable = !isSafeMaskEnable;
        if (SafeMask != null) SafeMask.SetActive(isSafeMaskEnable);
    }

    private void OnSafeModeChanged(bool isSafeMode)
    {
        if (SwichSafeMaskBtn != null) SwichSafeMaskBtn.interactable = !isSafeMode;
        if (SafeModeHint != null) SafeModeHint.gameObject.SetActive(isSafeMode);
    }
}
