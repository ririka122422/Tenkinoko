using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Reflection;
using System.Text.RegularExpressions;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class DemoUIManager : MonoBehaviour
{
    public static DemoUIManager Instance;

    #region 設定與參照
    [Header("自動化設定")]
    [Tooltip("勾選後，開始遊戲時會自動播放上次記憶的劇本")]
    public bool PlayOnStart = false;

    [Header("資料來源")]
    public DialogSO DialogData;

    [Header("UI 元件")]
    public TMP_Dropdown FileDropdown;
    public TMP_Dropdown KeyDropdown;
    public Button PlayButton;
    public Button ReloadButton;
    public TextMeshProUGUI StatusText;
    #endregion

    #region 私有變數
    private List<TextAsset> allScriptFiles = new List<TextAsset>();
    private List<string> currentFileKeys = new List<string>();

    // 存檔 Key
    private const string PREF_LAST_FILE = "DemoUI_LastFile";
    private const string PREF_LAST_KEY = "DemoUI_LastKey";
    #endregion

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Initilize()
    {
        // 1. 初始化資料與 UI
        RefreshAllData();

        // 2. 綁定按鈕與選單事件 (建議在資料恢復後才綁定，避免誤觸發)
        BindEvents();

        // 3. 如果設定為自動播放，則執行播放
        if (PlayOnStart)
        {
            Debug.Log("<color=green>[Demo] 觸發 PlayOnStart，自動播放上次存檔...</color>");
            OnPlayClicked();
        }

        StartCoroutine(SceneTransitionManager.Instance.PlayTransition(SceneTransitionType.LoadingFadeOut));
    }

    // --- 主要流程 ---

    /// <summary>
    /// 重整所有資料：讀取檔案 -> 填充 UI -> 恢復上次選擇
    /// </summary>
    private void RefreshAllData()
    {
        LoadAllFilesFromSO();
        PopulateFileDropdown();
        RestoreLastSelection();
    }

    private void BindEvents()
    {
        // 移除舊事件避免重複綁定
        FileDropdown.onValueChanged.RemoveAllListeners();
        KeyDropdown.onValueChanged.RemoveAllListeners();
        PlayButton.onClick.RemoveAllListeners();
        ReloadButton.onClick.RemoveAllListeners();

        // 綁定新事件
        FileDropdown.onValueChanged.AddListener(OnFileChanged);
        KeyDropdown.onValueChanged.AddListener(OnKeyChanged);
        PlayButton.onClick.AddListener(OnPlayClicked);
        ReloadButton.onClick.AddListener(OnReloadClicked);
    }

    #region UI 事件處理 (Event Handlers)

    private void OnPlayClicked()
    {
        if (DialogManager.Instance == null) return;

        // 播放前再次存檔確保狀態最新
        SaveSettings();

        int fileIndex = FileDropdown.value;
        int keyIndex = KeyDropdown.value;

        // 防呆檢查
        if (fileIndex >= 0 && fileIndex < allScriptFiles.Count &&
            keyIndex >= 0 && keyIndex < currentFileKeys.Count)
        {
            TextAsset file = allScriptFiles[fileIndex];
            string key = currentFileKeys[keyIndex];

            if (key == "無標題")
            {
                UpdateStatus("無法播放：選中的檔案沒有標題");
                return;
            }

            UpdateStatus($"正在播放: {key}");

            DialogInfo info = new DialogInfo(file, key);
            StartCoroutine(DialogManager.Instance.PlayScenario(key));
        }
    }
    private void OnReloadClicked()
    {
        Debug.Log("<color=yellow>[DemoUI] 正在重載劇本資料...</color>");

        // 1. 強制 Unity 重新匯入所有 TextAsset (這步還是留著，確保 Meta 檔正確)
#if UNITY_EDITOR
        AssetDatabase.Refresh();
#endif

        // 2. 清空管理器快取
        if (DialogManager.Instance != null)
        {
            DialogManager.Instance.ClearScriptCache();

            // 3. 【關鍵】重新初始化 DialogManager，這會觸發它去重新 Parse
            // 但如果 DialogManager 內部還是用 file.text，那還是舊的。
            // 所以我們需要 DialogManager 也使用 GetLatestContent 的邏輯，
            // 或者是我們在這裡「手動」把所有檔案讀出來塞給 DialogManager (比較麻煩)。

            // 最好的做法是：讓 DialogManager 的 PreloadAllScripts 也支援 Editor 讀檔邏輯。
            // 但如果你不想改 DialogManager，我們至少先確保 UI 這裡讀到的是新的。

            // 呼叫原本的 Initilize (假設你有存 GameSaveData，這裡傳 null 或預設值)

            DialogManager.Instance.Initilize(new GameSaveData());
        }

        // 4. 重新執行 UI 初始化流程
        RefreshAllData();
        UpdateStatus("已重新載入所有文檔");
    }

    // 當下拉選單值改變時 (手動選擇)
    private void OnFileChanged(int index)
    {
        UpdateKeyList(index);
        SaveSettings(); // 檔案換了，存檔
    }

    private void OnKeyChanged(int index)
    {
        SaveSettings(); // Key 換了，存檔
    }

    #endregion

    #region 資料處理 (Data Processing)
    /// <summary>
    /// 強制讀取最新檔案內容 (解決 Editor 下 TextAsset 快取問題)
    /// </summary>
    private string GetLatestContent(TextAsset file)
    {
        if (file == null) return "";

#if UNITY_EDITOR
        // 在編輯器中，直接從硬碟讀取檔案路徑，繞過 AssetDatabase Cache
        string path = AssetDatabase.GetAssetPath(file);
        if (!string.IsNullOrEmpty(path))
        {
            // 注意：這裡假設你的檔案編碼是 UTF-8
            return System.IO.File.ReadAllText(path); 
        }
#endif

        // 打包後或是讀取失敗時，回退到原本的方式
        return file.text;
    }
    private void LoadAllFilesFromSO()
    {
        allScriptFiles.Clear();
        if (DialogData == null)
        {
            Debug.LogError("[DemoUI] DialogData (SO) 未設定！");
            return;
        }

        // 使用反射抓取所有 TextAsset
        FieldInfo[] groups = typeof(DialogSO).GetFields(BindingFlags.Public | BindingFlags.Instance);
        foreach (var groupField in groups)
        {
            object groupObj = groupField.GetValue(DialogData);
            if (groupObj == null) continue;

            FieldInfo[] fileFields = groupObj.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
            foreach (var fileField in fileFields)
            {
                if (fileField.FieldType == typeof(TextAsset))
                {
                    TextAsset asset = fileField.GetValue(groupObj) as TextAsset;
                    if (asset != null && !allScriptFiles.Contains(asset))
                    {
                        allScriptFiles.Add(asset);
                    }
                }
            }
        }
    }

    // 根據選中的檔案索引，更新 Key 下拉選單
    private void UpdateKeyList(int fileIndex)
    {
        if (fileIndex < 0 || fileIndex >= allScriptFiles.Count) return;

        TextAsset selectedFile = allScriptFiles[fileIndex];
        KeyDropdown.ClearOptions();
        currentFileKeys.Clear();

        // Regex 解析標題// =========== 修改這裡 ===========
        // 原本: string content = selectedFile.text;
        string content = GetLatestContent(selectedFile);
        // ==============================

        MatchCollection matches = Regex.Matches(content, @"\{([^}]+)\}");

        foreach (Match match in matches)
        {
            string key = match.Groups[1].Value.Trim();
            if (!string.IsNullOrEmpty(key))
            {
                currentFileKeys.Add(key);
            }
        }

        if (currentFileKeys.Count == 0) currentFileKeys.Add("無標題");

        KeyDropdown.AddOptions(currentFileKeys);

        // 重置 Key 為第一個選項 (使用不通知的方式，避免遞迴觸發)
        KeyDropdown.SetValueWithoutNotify(0);
    }

    #endregion

    #region UI 更新與存檔 (UI & Storage)

    private void PopulateFileDropdown()
    {
        FileDropdown.ClearOptions();
        List<string> options = new List<string>();
        foreach (var file in allScriptFiles)
        {
            options.Add(file.name);
        }
        FileDropdown.AddOptions(options);
    }

    // 恢復上次的選擇狀態
    private void RestoreLastSelection()
    {
        string lastFileName = PlayerPrefs.GetString(PREF_LAST_FILE, "");
        string lastKeyName = PlayerPrefs.GetString(PREF_LAST_KEY, "");

        int targetFileIndex = 0;
        int targetKeyIndex = 0;

        // 1. 還原檔案索引
        if (!string.IsNullOrEmpty(lastFileName))
        {
            int index = allScriptFiles.FindIndex(x => x.name == lastFileName);
            if (index != -1) targetFileIndex = index;
        }

        // 設定檔案選單 (不觸發事件)
        FileDropdown.SetValueWithoutNotify(targetFileIndex);

        // 2. 根據檔案更新 Key 清單
        UpdateKeyList(targetFileIndex);

        // 3. 還原 Key 索引
        if (!string.IsNullOrEmpty(lastKeyName))
        {
            int index = currentFileKeys.IndexOf(lastKeyName);
            if (index != -1) targetKeyIndex = index;
        }

        // 設定 Key 選單 (不觸發事件)
        KeyDropdown.SetValueWithoutNotify(targetKeyIndex);

        UpdateStatus($"就緒 (記憶: {allScriptFiles[targetFileIndex].name})");
    }

    private void SaveSettings()
    {
        // 儲存檔案
        if (allScriptFiles.Count > 0 && FileDropdown.value < allScriptFiles.Count)
        {
            PlayerPrefs.SetString(PREF_LAST_FILE, allScriptFiles[FileDropdown.value].name);
        }

        // 儲存 Key
        if (currentFileKeys.Count > 0 && KeyDropdown.value < currentFileKeys.Count)
        {
            PlayerPrefs.SetString(PREF_LAST_KEY, currentFileKeys[KeyDropdown.value]);
        }

        PlayerPrefs.Save();
    }

    private void UpdateStatus(string msg)
    {
        if (StatusText) StatusText.text = msg;
    }

    #endregion
}