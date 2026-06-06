using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems; // ★ 新增：為了使用 EventTrigger 偵測游標進出

public class BathHGame : MonoBehaviour
{
    // === 單例與狀態標記 ===
    public static BathHGame Instance { get; private set; }
    public bool IsGameFinished { get; private set; } = false;

    [Header("UI 面板與文字")]
    public GameObject rootPanel;
    public TMP_Text centerText;        // 中間顯示狀態的文字
    public float typeSpeed = 0.05f;    // 打字機速度
    private Coroutine typingCoroutine;

    [Header("液體面板與按鈕")]
    public GameObject liquidPanel;     // 右側液體面板
    public Button bodyWashBtn;         // 沐浴乳按鈕
    public Button lubeBtn;             // 潤滑液按鈕

    [Header("互動按鈕與圖層")]
    public Button hinaClickArea;       // 霏那身上的點擊區域 (透明的 Button)
    public GameObject[] bubbleImages;  // 霏那身上的泡泡圖片陣列
    public Button rinseBtn;            // 沖掉按鈕
    public Button endBathBtn;          // 結束洗澡按鈕

    [Header("瑟瑟互動面板與進度")]
    public GameObject sexyPanel;       // 瑟瑟互動選項面板
    public Slider sexyProgressBar;     // 瑟瑟進度條
    public Button makeHappyBtn;        // 讓霏那開心按鈕

    // ★ 新增：瑟瑟工具與游標
    [Header("瑟瑟部位工具與游標")]
    public Button handBtn;             // 手按鈕
    public Button tongueBtn;           // 舌頭按鈕
    public Texture2D handCursorTex;    // 手的游標圖片 (Texture Type 需設為 Cursor)
    public Texture2D tongueCursorTex;  // 舌頭的游標圖片 (Texture Type 需設為 Cursor)
    public Vector2 cursorHotspot = Vector2.zero; // 游標的點擊中心點 (預設左上角 0,0)

    // 定義遊戲當前的狀態
    private enum BathState { WaitingForLiquid, BodyWash, Lube, SexyTime, Ended }
    private BathState currentState = BathState.WaitingForLiquid;

    // ★ 新增：定義目前選擇的瑟瑟工具
    private enum SexyTool { None, Hand, Tongue }
    private SexyTool currentTool = SexyTool.None;

    private int clickCount = 0;
    private float currentSexyValue = 0f;

    private int highFavorabilityThreshold = 80;

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
        rootPanel.SetActive(false);
    }

    void Start()
    {
        BindButtons();
    }

    private void InitializeGame()
    {
        centerText.text = "";
        liquidPanel.SetActive(true);
        sexyPanel.SetActive(false);
        sexyProgressBar.gameObject.SetActive(false);
        rinseBtn.gameObject.SetActive(false);
        makeHappyBtn.gameObject.SetActive(false);
        endBathBtn.gameObject.SetActive(true);

        foreach (var bubble in bubbleImages)
        {
            bubble.SetActive(false);
        }

        currentState = BathState.WaitingForLiquid;
        clickCount = 0;
        currentSexyValue = 0f;
        sexyProgressBar.value = 0f;

        // 重置工具與游標
        currentTool = SexyTool.None;
        ResetCursor();
    }

    private void BindButtons()
    {
        hinaClickArea.onClick.AddListener(OnHinaClicked);
        bodyWashBtn.onClick.AddListener(() => OnLiquidSelected("BodyWash"));
        lubeBtn.onClick.AddListener(() => OnLiquidSelected("Lube"));
        rinseBtn.onClick.AddListener(OnRinseClicked);
        endBathBtn.onClick.AddListener(OnEndBathClicked);
        makeHappyBtn.onClick.AddListener(OnMakeHappyClicked);

        // ★ 綁定部位按鈕
        handBtn.onClick.AddListener(() => OnToolSelected(SexyTool.Hand));
        tongueBtn.onClick.AddListener(() => OnToolSelected(SexyTool.Tongue));

        // ★ 動態加入 EventTrigger 來偵測滑鼠「進入」與「離開」霏那身體
        EventTrigger trigger = hinaClickArea.gameObject.GetComponent<EventTrigger>();
        if (trigger == null) trigger = hinaClickArea.gameObject.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        // 進入事件
        EventTrigger.Entry enterEntry = new EventTrigger.Entry();
        enterEntry.eventID = EventTriggerType.PointerEnter;
        enterEntry.callback.AddListener((data) => { OnHinaPointerEnter(); });
        trigger.triggers.Add(enterEntry);

        // 離開事件
        EventTrigger.Entry exitEntry = new EventTrigger.Entry();
        exitEntry.eventID = EventTriggerType.PointerExit;
        exitEntry.callback.AddListener((data) => { OnHinaPointerExit(); });
        trigger.triggers.Add(exitEntry);
    }

    public void OpenGame()
    {
        rootPanel.SetActive(true);
        IsGameFinished = false;
        InitializeGame();
        ShowText("跟霏那一起洗澡吧！");
    }

    // --- 核心互動邏輯 ---

    private void OnHinaClicked()
    {
        switch (currentState)
        {
            case BathState.WaitingForLiquid:
                ShowText("要用哪個幫霏那洗澡呢？");
                break;

            case BathState.BodyWash:
                if (clickCount < 3 && clickCount < bubbleImages.Length)
                {
                    bubbleImages[clickCount].SetActive(true);
                    clickCount++;

                    if (clickCount >= 3)
                    {
                        rinseBtn.gameObject.SetActive(true);
                    }
                }
                break;

            case BathState.Lube:
                if (clickCount < 3)
                {
                    clickCount++;
                    if (clickCount >= 3)
                    {
                        CheckFavorabilityEvent();
                    }
                }
                break;

            case BathState.SexyTime:
                // ★ 新增防呆：如果還沒選工具，提醒玩家
                if (currentTool == SexyTool.None)
                {
                    ShowText("請先選擇要使用的部位！");
                    return;
                }

                if (currentSexyValue < 100)
                {
                    float addValue = Random.Range(5f, 10f);
                    currentSexyValue += addValue;
                    sexyProgressBar.value = currentSexyValue / 100f;

                    if (currentSexyValue >= 100)
                    {
                        currentSexyValue = 100;
                        rinseBtn.gameObject.SetActive(false);
                        makeHappyBtn.gameObject.SetActive(true);
                    }
                }
                break;
        }
    }

    private void OnLiquidSelected(string liquidType)
    {
        liquidPanel.SetActive(false);
        endBathBtn.gameObject.SetActive(false);
        clickCount = 0;

        if (liquidType == "BodyWash")
        {
            currentState = BathState.BodyWash;
            ShowText("在霏那身上擦出泡泡...");
        }
        else if (liquidType == "Lube")
        {
            currentState = BathState.Lube;
            ShowText("將潤滑液抹在霏那身上...");
        }
    }

    private void CheckFavorabilityEvent()
    {
        int currentFavorability = Hina.Instance.Favorability;

        if (currentFavorability < highFavorabilityThreshold)
        {
            ShowText("欸？！這是什麼？你要幹嘛。");
            StartCoroutine(EndBathDelay(2f));
        }
        else
        {
            ShowText("嘿嘿，滑滑的這是要做什麼呢？");
            rinseBtn.gameObject.SetActive(true);
            sexyPanel.SetActive(true);
            sexyProgressBar.gameObject.SetActive(true);
            sexyProgressBar.value = 0f;
            currentSexyValue = 0f;

            // 進入瑟瑟狀態，等待玩家選工具
            currentTool = SexyTool.None;
            currentState = BathState.SexyTime;
        }
    }

    // ★ 新增：選擇部位工具
    private void OnToolSelected(SexyTool tool)
    {
        currentTool = tool;
        if (tool == SexyTool.Hand) ShowText("準備用手讓霏那舒服...");
        else if (tool == SexyTool.Tongue) ShowText("準備用舌頭讓霏那舒服...");
    }

    // ★ 新增：滑鼠進入霏那身體區域
    private void OnHinaPointerEnter()
    {
        if (currentState == BathState.SexyTime)
        {
            if (currentTool == SexyTool.Hand && handCursorTex != null)
                Cursor.SetCursor(handCursorTex, cursorHotspot, CursorMode.Auto);
            else if (currentTool == SexyTool.Tongue && tongueCursorTex != null)
                Cursor.SetCursor(tongueCursorTex, cursorHotspot, CursorMode.Auto);
        }
    }

    // ★ 新增：滑鼠離開霏那身體區域
    private void OnHinaPointerExit()
    {
        ResetCursor();
    }

    // ★ 新增：重置游標回預設狀態
    private void ResetCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    private void OnRinseClicked()
    {
        if (currentState == BathState.BodyWash)
        {
            foreach (var bubble in bubbleImages)
            {
                bubble.SetActive(false);
            }
            rinseBtn.gameObject.SetActive(false);
            ShowText("和霏那洗了舒服的澡");

            endBathBtn.gameObject.SetActive(true);
            liquidPanel.SetActive(true);
            clickCount = 0;

            currentState = BathState.WaitingForLiquid;
        }
        else if (currentState == BathState.SexyTime)
        {
            OnEndBathClicked();
        }
    }

    private void OnMakeHappyClicked()
    {
        makeHappyBtn.gameObject.SetActive(false);
        ShowText("霏那很舒服。");

        // 隱藏游標避免畫面卡著圖案
        ResetCursor();
        StartCoroutine(EndBathDelay(2f));
    }

    private void OnEndBathClicked()
    {
        Debug.Log("結束洗澡小遊戲");

        // 確保結束時重置工具與游標
        currentTool = SexyTool.None;
        ResetCursor();

        currentState = BathState.Ended;
        IsGameFinished = true;
        rootPanel.SetActive(false);
    }

    // --- 輔助功能與協程 ---

    private void ShowText(string content)
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeText(content));
    }

    private IEnumerator TypeText(string content)
    {
        centerText.text = "";
        foreach (char letter in content.ToCharArray())
        {
            centerText.text += letter;
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    private IEnumerator EndBathDelay(float delaySeconds)
    {
        yield return new WaitForSeconds(delaySeconds);
        OnEndBathClicked();
    }
}