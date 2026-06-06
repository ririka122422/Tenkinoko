using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Reflection;

// 用來儲存單條對話紀錄的結構
[Serializable]
public struct LogData
{
    public string SpeakerName;
    public string Content;
}

// 用來快速傳遞動態對話的結構
[Serializable]
public struct DynamicDialogLine
{
    public string Speaker;
    public string Content;

    public DynamicDialogLine(string speaker, string content)
    {
        Speaker = speaker;
        Content = content;
    }
}


public class DialogManager : MonoBehaviour
{
    public static DialogManager Instance;

    [Header("資料來源")]
    public DialogSO DialogData;
    // --- 全局劇本緩存 ---
    // Key: 劇本標題 (例如 "Chapter1_Start"), Value: 劇本物件
    private Dictionary<string, DialogScript> globalScriptMap = new Dictionary<string, DialogScript>();

    // 用來快速查詢某個標題是否屬於「主線」
    private HashSet<string> mainStoryTitleSet = new HashSet<string>();

    [Header("存檔與狀態")]
    public string LastPlayedMainStoryTitle = "序章";
    // [新增] 紀錄遊戲運行期間已經播放過的劇本標題
    private HashSet<string> playedScriptTitles = new HashSet<string>();
    // 公開目前的狀態供存檔系統讀取
    public string CurrentScriptTitle { get; private set; } = "";
    public int CurrentLineIndex => currentLineIndex;

    [Header("動態變數")]
    // 儲存劇本中需要被替換的變數，例如 Key: "AddValue", Value: "20"
    private Dictionary<string, string> dialogVariables = new Dictionary<string, string>();

    [Header("UI 元件")]
    public GameObject DialogCanvas;
    public Image DialogBGI_ColorPanel;//最底下的背景顏色，預設黑色不透明
    public GameObject Panel_DialogText;
    public TextMeshProUGUI Dialog_Text;
    public TextMeshProUGUI Name_Text;
    public GameObject Name_BGI;

    public Button Dialog_Tab;
    public Button Dialog_Skip;

    [Header("Auto 模式設定")]
    public Button Dialog_Auto;       // Auto 按鈕
    public Image Auto_Icon;          // 顯示 Auto 狀態的圖示
    [SerializeField] float autoBaseWaitTime = 1.0f; // Auto 基礎等待時間
    [SerializeField] float autoSpeedPerChar = 0.1f; // Auto 每個字的額外等待時間
    private bool isAutoMode = false;

    [Header("Log 紀錄設定")]
    public Button Dialog_Log;
    public GameObject Log_Panel;
    public Button Log_Close;
    public TextMeshProUGUI Log_FullText;
    public RectTransform Log_ContentRect;

    private List<LogData> dialogHistory = new List<LogData>();

    [Header("對話設定")]
    [SerializeField] float defaultTypingSpeed = 0.05f;

    [Header("演出腳色實例")]
    public Dialog_CharactorDisplay Dialog_Hina;
    public Dialog_CharactorDisplay Dialog_Kaoru;
    public Dialog_CharactorDisplay Dialog_BGI;

    [Header("標題與章節特效")]
    public Dialog_TitleDisplay TitleUI;
    public Dialog_TitleDisplay FullScreneTitleUI;

    [Header("除錯設定")]
    public bool DebugMode = false;

    private Dictionary<string, Dictionary<string, DialogScript>> loadedScriptFiles = new Dictionary<string, Dictionary<string, DialogScript>>();

    private DialogScript currentScript;
    private int currentLineIndex = 0;

    private bool isTyping = false;
    private bool skipTyping = false;
    private bool goNext = false;
    private Coroutine typingCoroutine;

    private bool isSkipMode = false; 
    private bool skipDialog => isSkipMode || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);


    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Initilize(GameSaveData gameSaveData)
    {
        // 1. 初始化 UI
        DialogCanvas.SetActive(false);
        Log_Panel.SetActive(false);
        LastPlayedMainStoryTitle = gameSaveData.LastPlayedMainStoryTitle; // 假設 GameSaveData 有這個欄位
        // [新增] 讀取存檔中已經播放過的劇本紀錄
        playedScriptTitles.Clear();
        if (gameSaveData.PlayedScriptTitles != null)
        {
            foreach (var title in gameSaveData.PlayedScriptTitles)
            {
                playedScriptTitles.Add(title);
            }
        }
        // 2. 綁定按鈕
        if (Dialog_Tab != null) Dialog_Tab.onClick.AddListener(OnDialogTabClick);
        if (Dialog_Skip != null)
        {
            Dialog_Skip.onClick.RemoveAllListeners();
            Dialog_Skip.onClick.AddListener(OnclickSkipDialog);
        }
        if (Dialog_Auto != null)
        {
            Dialog_Auto.onClick.RemoveAllListeners();
            Dialog_Auto.onClick.AddListener(ToggleAutoMode);
        }
        if (Dialog_Log != null)
        {
            Dialog_Log.onClick.RemoveAllListeners();
            Dialog_Log.onClick.AddListener(OpenLog);
        }
        if (Log_Close != null)
        {
            Log_Close.onClick.RemoveAllListeners();
            Log_Close.onClick.AddListener(CloseLog);
        }

        // 3. 預先讀取所有劇本 (這一步完成你的需求)
        PreloadAllScripts();
        OnDisplayDialogInitialize();
    }
    // ===================================================
    // 動態劇本核心邏輯
    // ===================================================

    /// <summary>
    /// 播放動態生成的劇本 (完整設定版：支援背景透明度與背景圖片)
    /// </summary>
    public IEnumerator PlayDynamicDialog(string title, bool isBgTransparent, string bgImageName, params DynamicDialogLine[] lines)
    {
        if (lines == null || lines.Length == 0) yield break;

        DialogScript dynamicScript = new DialogScript(title);

        // --- 1. 動態產生背景的 MOVE 指令 ---
        List<string> bgCommands = new List<string>();

        // 處理黑色底板透明度
        if (isBgTransparent)
        {
            bgCommands.Add("BGI_Transparent"); // 讓最底下的黑底透明
        }
        else
        {
            bgCommands.Add("BGI_Opaque"); 
        }

        // 處理背景圖片
        if (!string.IsNullOrEmpty(bgImageName))
        {
            bgCommands.Add($"BGI / SetImg / {bgImageName}"); 
            bgCommands.Add("BGI / Show"); 
        }
        else
        {
            bgCommands.Add("BGI / Hide"); // 如果沒給圖，預設隱藏 BGI 避免殘留
        }

        // 將這些背景指令作為劇本的第一個動作加入
        dynamicScript.AddMove(bgCommands); // 

        //2
        foreach (var line in lines)
        {
            // 【修改這裡】：如果傳入的是 "OS" 或者是空字串，我們就把它變成 "" (空字串)
            // 這樣底層 UI 的 !string.IsNullOrWhiteSpace() 就會判定為 false，自動隱藏名字框
            string safeSpeaker = (line.Speaker == "OS" || string.IsNullOrEmpty(line.Speaker)) ? "" : line.Speaker;

            dynamicScript.AddDialog(safeSpeaker, line.Content);
        }

        // 呼叫現有的播放序列
        yield return RunDialogSequence(dynamicScript, 0);
    }

    /// <summary>
    /// 播放動態生成的劇本 (簡易版：預設透明背景、無背景圖)
    /// </summary>
    public IEnumerator PlayDynamicDialog(string title, params DynamicDialogLine[] lines)
    {
        // 呼叫上方的方法，預設透明 (true)、無背景圖 ("")
        yield return PlayDynamicDialog(title, true, "", lines);
    }

    /// <summary>
    /// 利用反射掃描 DialogSO，將所有劇本解析並存入 Dictionary
    /// </summary>
    private void PreloadAllScripts()
    {
        if (DialogData == null) return;

        globalScriptMap.Clear();
        mainStoryTitleSet.Clear();

        //Debug.Log("[DialogManager] 開始預載所有劇本...");

        // 1. 載入主線 (MainStoryGroup)
        if (DialogData.MainStory != null)
        {
            LoadScriptsFromObject(DialogData.MainStory, isMainStory: true);
        }

        // 2. 載入地點事件 (LocationEventDialogGroup)
        if (DialogData.LocationEventDialog != null)
        {
            LoadScriptsFromObject(DialogData.LocationEventDialog, isMainStory: false);
        }

        Debug.Log($"[DialogManager] 預載完成。共載入 {globalScriptMap.Count} 個劇本片段。");
    }
    /// <summary>
    /// [新增] 查詢某個標題的劇情是否已經播放過
    /// </summary>
    public bool HasPlayedScript(string titleKey)
    {
        return playedScriptTitles.Contains(titleKey);
    }

    /// <summary>
    /// [新增] 取得目前所有已播放過的劇本標題清單 (供存檔系統調用)
    /// </summary>
    public List<string> GetPlayedScriptTitles()
    {
        return new List<string>(playedScriptTitles); // 將 HashSet 轉為 List 供 JSON 序列化
    }
    /// <summary>
    /// 掃描一個物件內所有的 TextAsset 欄位並解析
    /// </summary>
    private void LoadScriptsFromObject(object targetGroup, bool isMainStory)
    {
        FieldInfo[] fields = targetGroup.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);

        foreach (var field in fields)
        {
            if (field.FieldType == typeof(TextAsset))
            {
                TextAsset file = field.GetValue(targetGroup) as TextAsset;
                if (file != null)
                {
                    // 解析檔案內容
                    var scriptsInFile = DialogParser.Parse(file.text);

                    // 將解析出的每個段落加入全局緩存
                    foreach (var kvp in scriptsInFile)
                    {
                        string title = kvp.Key;
                        DialogScript scriptObj = kvp.Value;

                        if (!globalScriptMap.ContainsKey(title))
                        {
                            globalScriptMap.Add(title, scriptObj);

                            // 如果這是主線檔案，把這個標題標記為「主線」
                            if (isMainStory)
                            {
                                mainStoryTitleSet.Add(title);
                            }
                        }
                        else
                        {
                            Debug.LogWarning($"[DialogManager] 警告：劇本標題重複 '{title}' (在檔案 {file.name} 中)。將保留舊有資料。");
                        }
                    }
                }
            }
        }
    }

    void Update()
    {
        if (!DialogCanvas.activeSelf) return;

        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
        {
            StopAutoMode();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!Log_Panel.activeSelf)
            {
                OnDialogTabClick();
            }
        }

        HandleScrollInput();
    }

    private void HandleScrollInput()
    {
        float scroll = Input.mouseScrollDelta.y;

        // 如果沒有滾動，直接返回
        if (Mathf.Abs(scroll) < 0.1f) return;

        // 情境 A: Log 面板開啟中
        if (Log_Panel.activeSelf)
        {
            if (scroll < 0) // 往下滾 -> 關閉 Log
            {
                // 進階版：判斷 ScrollView 是否已經滾動到底部
                ScrollRect sr = Log_Panel.GetComponentInChildren<ScrollRect>();
                if (sr != null)
                {
                    // verticalNormalizedPosition: 1 是頂部, 0 是底部
                    // 如果已經在底部 (或是內容很少不需要捲動)，再往下滾就關閉面板
                    if (sr.verticalNormalizedPosition <= 0.01f)
                    {
                        CloseLog();
                    }
                    // 否則讓 ScrollRect 自己處理文字捲動，這裡不做事
                }
                else
                {
                    CloseLog();
                }
            }
        }
        // 情境 B: 劇情進行中 (且 Log 關閉)
        else
        {
            // 因為 Update 開頭已經檢查過 DialogCanvas.activeSelf，所以這裡不用再檢查

            if (scroll > 0) // 往上滾 -> 開 Log
            {
                OpenLog();
            }
            else if (scroll < 0) // 往下滾 -> 下一句 (相當於 Tab)
            {
                OnDialogTabClick();
            }
        }
    }

    // --- Auto 模式控制 ---
    public void ToggleAutoMode()
    {
        isAutoMode = !isAutoMode;
        // 如果開啟 Auto，要確保 Skip 被關閉
        if (isAutoMode) isSkipMode = false;
        UpdateAutoUI();
    }

    private void StopAutoMode()
    {
        if (isAutoMode)
        {
            isAutoMode = false;
            UpdateAutoUI();
        }
    }

    private void UpdateAutoUI()
    {
        if (Auto_Icon != null)
        {
            Auto_Icon.color = isAutoMode ? Color.yellow : Color.white;
        }
    }

    // --- Log 系統 ---
    public void OpenLog()
    {
        StopAutoMode();
        // 如果正在 Skip (按鈕模式)，打開 Log 時建議暫停 Skip
        isSkipMode = false;

        Log_Panel.SetActive(true);

        StringBuilder sb = new StringBuilder();
        foreach (var data in dialogHistory)
        {
            if (!string.IsNullOrEmpty(data.SpeakerName))
            {
                sb.AppendLine($"<color=#FFD700>【{data.SpeakerName}】</color>");
                sb.AppendLine($"{data.Content}\n");
            }
            else
            {
                sb.AppendLine($"{data.Content}\n");
            }
        }

        Log_FullText.text = sb.ToString();
        LayoutRebuilder.ForceRebuildLayoutImmediate(Log_ContentRect);
        StartCoroutine(ScrollToBottom());
    }

    IEnumerator ScrollToBottom()
    {
        yield return new WaitForEndOfFrame();
        ScrollRect sr = Log_Panel.GetComponentInChildren<ScrollRect>();
        if (sr != null) sr.verticalNormalizedPosition = 0f;
    }

    public void CloseLog()
    {
        Log_Panel.SetActive(false);
    }

    /// <summary>
    /// 【核心功能】直接用標題播放劇情
    /// </summary>
    public IEnumerator PlayScenario(string titleKey)
    {
        //檢查是不是主線，並查看撥放完了沒?若已撥放完則跳過，沒撥放過則直接撥放，有放過但被存檔導致沒放完則繼續從存檔處撥放。
        yield return PlayScenarioRoutine(titleKey);
    }

    public IEnumerator PlayScenarioRoutine(string titleKey, int startLineIndex = 0)
    {
        if (!globalScriptMap.ContainsKey(titleKey))
        {
            Debug.LogError($"[DialogManager] 找不到劇本標題: {titleKey}");
            yield break;
        }

        DialogScript script = globalScriptMap[titleKey];
        // [新增] 紀錄已經播放過此劇本 (HashSet 自動處理重複，不用擔心加兩次)
        playedScriptTitles.Add(titleKey);

        // 檢查並記錄主線進度
        if (mainStoryTitleSet.Contains(titleKey))
        {
            LastPlayedMainStoryTitle = titleKey;
            Debug.Log($"[DialogManager] 更新主線進度為: {titleKey}");
        }

        yield return RunDialogSequence(script, startLineIndex);
    }
    /// <summary>
    /// 執行劇本邏輯 (支援從特定行數開始，用於讀檔)
    /// </summary>
    private IEnumerator RunDialogSequence(DialogScript script, int startIndex)
    {
        currentScript = script;
        CurrentScriptTitle = script.title;
        currentLineIndex = 0;

        isSkipMode = false;
        dialogHistory.Clear();

        // [修改] 總是印出開始，但如果 DebugMode 開啟，顯示更多資訊
        //Debug.Log($"[DialogManager] 開始播放劇本: {script.title} (從第 {startIndex} 行)");

        DialogCanvas.SetActive(true);

        OnDisplayDialogInitialize();

        while (currentLineIndex < currentScript.lines.Count)
        {
            DialogLine line = currentScript.lines[currentLineIndex];

            // 讀檔/快進 處理邏輯 (快速執行，不印 Log 除非 DebugMode 開啟)
            if (currentLineIndex < startIndex)
            {
                if (line.lineType == LineType.Move)
                {
                    foreach (string command in line.moveCommands)
                    {
                        StartCoroutine(ExecuteMoveCommand(command, isInstant: true));
                    }
                }
                currentLineIndex++;
                continue;
            }

            if (line.lineType == LineType.Move)
            {
                foreach (string command in line.moveCommands)
                {
                    // 呼叫指令執行
                    yield return StartCoroutine(ExecuteMoveCommand(command, isInstant: false));
                }
                currentLineIndex++;
            }
            else if (line.lineType == LineType.Dialog)
            {
                // [新增] Debug Log：印出對話內容
                if (DebugMode)
                {
                    Debug.Log($"<color=#00FF00>[執行 Dialog]</color> {line.speakerName}: {line.dialogContent}");
                }

                string finalSpeaker = GetProcessedText(line.speakerName);
                Name_Text.text = finalSpeaker;
                Name_BGI.SetActive(!string.IsNullOrWhiteSpace(finalSpeaker));

                string finalContent = GetProcessedText(line.dialogContent);
                dialogHistory.Add(new LogData { SpeakerName = finalSpeaker, Content = finalContent });

                if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                typingCoroutine = StartCoroutine(TypeText(finalContent));

                yield return new WaitUntil(() => !isTyping);

                if (skipDialog)
                {
                    yield return null;
                }
                else
                {
                    float autoTimer = 0f;
                    float waitDuration = autoBaseWaitTime + (finalContent.Length * autoSpeedPerChar);

                    while (!goNext)
                    {
                        if (isAutoMode)
                        {
                            autoTimer += Time.deltaTime;
                            if (autoTimer >= waitDuration) goNext = true;
                        }

                        if (Log_Panel.activeSelf)
                        {
                            yield return null;
                            continue;
                        }

                        if (skipDialog) goNext = true;

                        yield return null;
                    }
                }

                goNext = false;
                currentLineIndex++;
            }
        }

        EndDialog();
    }

    private void EndDialog()
    {
        //Debug.Log($"[DialogManager] 劇本播放結束: {CurrentScriptTitle}");
        DialogCanvas.SetActive(false);
        StopAutoMode();
        isSkipMode = false;
        dialogHistory.Clear();
        CurrentScriptTitle = ""; // 清空狀態
        currentLineIndex = 0;
    }
    private string GetProcessedText(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        string pName = getPlayerName();
        pName = string.IsNullOrEmpty(pName) ? "你" : pName;
        return input.Replace("*PlayerName*", pName).Replace("*男主*", pName);
    }
    private string getPlayerName()
    {
        if (Player.Instance != null)
            return Player.Instance.CharactorName;
        else if (DemoSceneManager.Instance != null)
            return DemoSceneManager.Instance.PlayerName;
        else return "玩家";
    }

    private IEnumerator TypeText(string text)
    {
        Panel_DialogText.SetActive(true);
        isTyping = true;
        skipTyping = false;
        Dialog_Text.text = text;
        Dialog_Text.ForceMeshUpdate();
        int totalChars = Dialog_Text.textInfo.characterCount;
        Dialog_Text.maxVisibleCharacters = 0;

        // Skip 模式下速度為 0
        float speed = skipDialog ? 0 : defaultTypingSpeed;

        for (int i = 0; i <= totalChars; i++)
        {
            if (skipTyping || skipDialog)
            {
                Dialog_Text.maxVisibleCharacters = totalChars;
                break;
            }
            Dialog_Text.maxVisibleCharacters = i;
            yield return new WaitForSeconds(speed);
        }
        isTyping = false;
    }

    private IEnumerator ExecuteMoveCommand(string command, bool isInstant)
    {
        if (DebugMode && !isInstant)
        {
            Debug.Log($"<color=#00FFFF>[執行 Command]</color> {command}");
        }

        string[] parts = command.Split('/');
        string head = parts[0].Trim();

        // 讀檔恢復模式的 Delay 處理
        if (head == "Delay")
        {
            if (isInstant) yield break;
            if (parts.Length >= 2 && float.TryParse(parts[1].Trim(), out float delayTime))
            {
                float timer = 0f;
                while (timer < delayTime)
                {
                    if (skipDialog) break;
                    timer += Time.deltaTime;
                    yield return null;
                }
            }
            yield break;
        }

        // 切換 BGM (保持不變)
        if (head == "SwitchBgm")
        {
            if (parts.Length >= 2)
            {
                string bgmName = parts[1].Trim();
                float duration = isInstant ? 0 : 1.0f;
                if (!isInstant && parts.Length >= 3 && float.TryParse(parts[2].Trim(), out float parsedDuration))
                    duration = parsedDuration;

                if (AudioManager.Instance != null) AudioManager.Instance.SwichBgm(bgmName, false, duration);
            }
            yield break;
        }

        // 標題系統 (保持不變)
        if (head == "Title")
        {
            bool forceInstant = isInstant || skipDialog;
            HandleTitleCommand(parts, forceInstant);
            yield break;
        }

        if (head == "DialogTextPad")
        {
            if (parts.Length >= 2)
            {
                string state = parts[1].Trim();
                if (state == "Show")
                {
                    Panel_DialogText.SetActive(true);
                }
                else if (state == "Hide")
                {
                    Panel_DialogText.SetActive(false);
                }
            }
            yield break;
        }

        // 全局背景透明度控制
        if (head == "BGI_Transparent")
        {
            if (DialogBGI_ColorPanel != null)
            {
                DialogBGI_ColorPanel.color = new Color(0, 0, 0, 0); // Alpha設為0變透明
            }
            yield break;
        }
        if (head == "BGI_Opaque")
        {
            if (DialogBGI_ColorPanel != null)
            {
                DialogBGI_ColorPanel.color = new Color(0, 0, 0, 1f); // Alpha設為1恢復黑色不透明
            }
            yield break;
        }

        // 角色立繪指令 
        if (parts.Length < 2) yield break;

        string characterName = head;
        string cmd = parts[1].Trim();
        Dialog_CharactorDisplay currentCharacter = GetCharacterDisplay(characterName);

        if (currentCharacter == null) yield break;

        switch (cmd)
        {
            case "Show": currentCharacter.ShowImage(); break;
            case "Hide": currentCharacter.HideImage(); break;
            case "BackUp": currentCharacter.BackUpImage(); break;
            case "SetPos":
                if (parts.Length >= 3 && int.TryParse(parts[2].Trim(), out int pos))
                {
                    currentCharacter.SetPosistion(pos);
                    if (parts.Length >= 4 && int.TryParse(parts[3].Trim(), out int layer))
                        currentCharacter.transform.SetSiblingIndex(layer);
                }
                break;
            case "SetScale":
                if (parts.Length >= 3)
                {
                    string scaleValue = parts[2].Trim();
                    if (scaleValue == "Def") currentCharacter.SetScal(1);
                    else if (int.TryParse(scaleValue, out int scale)) currentCharacter.SetScal(scale);
                }
                break;
            case "SetImg":
                if (parts.Length >= 3)
                {
                    string imageName = parts[2].Trim();
                    Sprite sprite = ImageManager.Instance.GetCgByName(imageName);
                    if (sprite != null) currentCharacter.SwichImage(sprite);
                }
                break;
            case "SetAnime":
                if (parts.Length >= 3)
                {
                    string animeName = parts[2].Trim();
                    currentCharacter.PlayAnime(animeName);
                }
                break;
        }

        if (!isInstant) yield return null;
    }

    // === 修改後的 HandleTitleCommand ===
    private void HandleTitleCommand(string[] parts, bool isInstant)
    {
        if (parts.Length >= 2)
        {
            string subCmd = parts[1].Trim();
            string content = (parts.Length >= 3) ? parts[2].Trim() : "";

            // 這裡將劇本指令映射到具體的動畫名稱
            // 請確保 Dialog_TitleDisplay 的 List<AnimationClip> 中有對應名稱的動畫

            if (subCmd == "FullScreenTitle")
            {
                string animName = parts[2].Trim();
                string text = parts[3].Trim();
                FullScreneTitleUI.PlayTitle(animName, text, isInstant);
            }
            else if (subCmd == "BaseTitle")
            {
                string animName = parts[2].Trim();
                string text = parts[3].Trim();
                TitleUI.PlayTitle(animName, text, isInstant);
            }
        }
    }

    private Dialog_CharactorDisplay GetCharacterDisplay(string characterName)
    {
        switch (characterName)
        {
            case "Hina": return Dialog_Hina;
            case "Kaoru": return Dialog_Kaoru;
            case "BGI": return Dialog_BGI;
            default: return null;
        }
    }

    private void OnDisplayDialogInitialize()
    {
        // [新增] 初始化時將背景恢復為黑色不透明
        if (DialogBGI_ColorPanel != null)
        {
            DialogBGI_ColorPanel.color = new Color(0, 0, 0, 1f); // R, G, B, Alpha(1為不透明)
        }

        // 隱藏角色與背景 (加入 BGI)
        if (Dialog_Hina != null) Dialog_Hina.HideImage();
        if (Dialog_Kaoru != null) Dialog_Kaoru.HideImage();
        if (Dialog_BGI != null) Dialog_BGI.HideImage();

        // 隱藏標題
        if (TitleUI != null) TitleUI.Hide();
        if (FullScreneTitleUI != null) FullScreneTitleUI.Hide();

        // 隱藏對話框
        if (Panel_DialogText != null) Panel_DialogText.SetActive(false);

        //文字初始化
        Dialog_Text.text = "";
        Name_Text.text = "";
        Name_BGI.SetActive(!string.IsNullOrWhiteSpace(Name_Text.text));
    }

    // --- 按鈕事件處理 ---

    private void OnDialogTabClick()
    {
        StopAutoMode();
        isSkipMode = false;
        if (isTyping) skipTyping = true;
        else goNext = true;
    }

    public void OnclickSkipDialog()
    {
        isSkipMode = true;
        StopAutoMode();

        if (isTyping)
        {
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            if (Dialog_Text != null && Dialog_Text.textInfo != null)
            {
                Dialog_Text.maxVisibleCharacters = Dialog_Text.textInfo.characterCount;
            }
            isTyping = false;
        }
        goNext = true;
    }

    public void ClearScriptCache()
    {
        loadedScriptFiles.Clear();
    }
}