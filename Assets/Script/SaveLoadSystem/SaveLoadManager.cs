using System.Collections.Generic;
using UnityEngine;
using System.IO; // 必引用：用於檔案讀寫
using System.Linq;
using System; // 引用：用於字典與List轉換


// --- 輔助包裝類別 (為了解決 JsonUtility 不能存字典的問題) ---
[System.Serializable]
public class SaveDataContainer
{
    // 我們把資料存成 List，因為 JSON 喜歡 List
    public List<GameSaveData> SaveList = new List<GameSaveData>();
}

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance;

    [Header("存檔系統設定")]
    public int MaxSlots = 10;

    // 存檔檔案的名稱 (存放在 persistentDataPath 下)
    private const string SAVE_FILE_NAME = "ShinTenkinoko_GameSaveData_260524.json";

    // 運行時的資料庫 (用字典方便快速查找)
    private Dictionary<int, GameSaveData> _saveSlots = new Dictionary<int, GameSaveData>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Initilize()
    {
        // 1. 先初始化空的結構
        InitializeSaveSlots();

        // 2. 嘗試從硬碟讀取舊存檔覆蓋
        LoadSaveDataFile();
    }

    /// <summary>
    /// 初始化：先產生 0~9 號的空資料，確保字典不為 null
    /// </summary>
    private void InitializeSaveSlots()
    {
        _saveSlots.Clear();
        for (int i = 0; i < MaxSlots; i++)
        {
            GameSaveData emptyData = new GameSaveData();
            emptyData.SaveSlotIndex = i;
            emptyData.IsEmpty = true; // 標記為空

            _saveSlots.Add(i, emptyData);
        }
        // Debug.Log("初始化 10 格空存檔完成");
    }

    /// <summary>
    /// 從硬碟讀取 JSON 檔案，並填入字典
    /// </summary>
    private void LoadSaveDataFile()
    {
        // 組合檔案路徑： C:/Users/xxx/AppData/LocalLow/公司名/遊戲名/MyGameSaveData.json
        string path = Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);

        // 檢查檔案是否存在
        if (File.Exists(path))
        {
            try
            {
                // A. 讀取文字
                string json = File.ReadAllText(path);

                // B. 解析 JSON 回 Container
                SaveDataContainer container = JsonUtility.FromJson<SaveDataContainer>(json);

                // C. 將 List 資料倒回 Dictionary
                if (container != null && container.SaveList != null)
                {
                    foreach (var data in container.SaveList)
                    {
                        // 安全檢查：確保 index 在合法範圍
                        if (data.SaveSlotIndex >= 0 && data.SaveSlotIndex < MaxSlots)
                        {
                            // 覆蓋原本的空資料
                            _saveSlots[data.SaveSlotIndex] = data;
                        }
                    }
                    Debug.Log($"[SaveLoadManager] 讀取成功！路徑：{path}");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveLoadManager] 讀取存檔失敗：{e.Message}");
            }
        }
        else
        {
            Debug.Log("[SaveLoadManager] 找不到存檔紀錄，將使用全新的空存檔。");
        }
    }

    /// <summary>
    /// 將目前的字典存入硬碟
    /// </summary>
    private void SaveAllToDisk()
    {
        // A. 準備包裝盒 (將 Dictionary 轉為 List)
        SaveDataContainer container = new SaveDataContainer();
        container.SaveList = _saveSlots.Values.ToList();

        // B. 轉成 JSON 字串
        string json = JsonUtility.ToJson(container, true); // true = 排版美化

        // C. 寫入檔案
        string path = Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
        File.WriteAllText(path, json);

        Debug.Log($"[SaveLoadManager] 寫入成功！路徑：{path}");
    }

    // --- 公開功能 ---

    /// <summary>
    /// 取得特定格子的資料 (給 UI 顯示用)
    /// </summary>
    public GameSaveData GetSaveData(int index)
    {
        if (_saveSlots.ContainsKey(index))
            return _saveSlots[index];
        return null;
    }
    /// <summary>
    /// [新增] 快速存檔：直接存入第 0 格
    /// </summary>
    public void QuickSave()
    {
        if (SceneController.Instance.CurrentStateEnum == SceneType.EditScene)
        {
            Debug.LogWarning("非遊戲中無法使用");
            return;
        }

        Debug.Log("[SaveLoadManager] 執行快速存檔 (Slot 0)...");
        SaveGame(0);

        // 如果此時 UI 是開著的，順便刷新一下 UI
        if (SaveLoad_UIManager.Instance != null && SaveLoad_UIManager.Instance.gameObject.activeSelf)
        {
            SaveLoad_UIManager.Instance.RefreshUI();
        }
    }
    /// <summary>
    /// 執行存檔：更新某一格的資料，然後寫入硬碟
    /// </summary>
    public void SaveGame(int index)
    {
        if(SceneController.Instance.CurrentStateEnum != SceneType.GameScene)
        {
            Debug.LogWarning("非遊戲中無法使用");
            return;
        }

        if (!_saveSlots.ContainsKey(index)) return;

        // 1. 建立新的存檔資料
        GameSaveData newData = new GameSaveData();
        newData.SaveSlotIndex = index;

        newData.SaveDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm");
        newData.ShortCutImageName = LocationManager.Instance.GetCurrentLocationBgiName();

        // WeakDaysManager
        DateTime inGameDayTime = WeakDaysManager.Instance.CurrentDate;
        newData.inGameDay = inGameDayTime.Day;
        newData.inGameMonth = inGameDayTime.Month;
        newData.inGameYear = inGameDayTime.Year;
        newData.RemainingDates = WeakDaysManager.Instance.RemainingDates;
        newData.TotalDaysPlayed = WeakDaysManager.Instance.TotalDaysPlayed;

        // WeatherManager
        newData.CurrentWeather = WeatherManager.Instance.CurrentWeather.ToString();
        newData.PreviousWeather = WeatherManager.Instance.PreviousWeather.ToString();
        newData.MoistureContent = WeatherManager.Instance.MoistureContent;

        // DialogManager
        newData.LastPlayedMainStoryTitle = DialogManager.Instance.LastPlayedMainStoryTitle;
        newData.PlayedScriptTitles = DialogManager.Instance.GetPlayedScriptTitles();// [新增] 將已經播放過的劇本清單寫入存檔

        // TimeFlowSystem
        newData.inGameCurrentDayTime = TimeFlowSystem.Instance.CurrentDayTime.ToString();
        newData.CurrentClockHour = TimeFlowSystem.Instance.CurrentClockHour;

        // LocationManager
        //

        // InventoryManager
        newData.inventoryList = InventoryManager.Instance.GetInventorySaveData();

        // ShoopManager
        newData.shopRecords = ShopManager.Instance.GetShopSaveData();

        //EventManager 場上掛的故事
        newData. ActiveStoryClassNames = EventManager.Instance.GetActiveStoryClassNames();

        //InteractableObjectManager
        newData.InteractableObjects = InteractableObjectManager.Instance.GetAllSaveData();

        //MissionManager
        newData.CurrentMissionHintText = MissionManager.Instance.CurrentToDoMissionHint.text;
        newData.IsFinishCh0 = MissionManager.Instance.FinishCh0;
        newData.IsFinishCh1 = MissionManager.Instance.FinishCh1;
        newData.SavedMissions = new List<Mission>(MissionManager.Instance.CurrentMissionList);


        //Crossy Road
        if (CrossyRoadGameController.Instance != null && CrossyRoadGameController.Instance.GameRoot.activeSelf)
        {
            newData.IsInCrossyRoad = true;

            // 儲存玩家精確座標
            Vector3 playerPos = CR_PlayerController.Instance.transform.position;
            newData.CR_PlayerPosX = playerPos.x;
            newData.CR_PlayerPosY = playerPos.y;
            newData.CR_PlayerPosZ = playerPos.z;

            // 儲存當前導航目標
            newData.CR_ActiveNavTargetID = CrossyRoadGameController.Instance.GetCurrentNavTargetID();
            newData.targetLocation = CrossyRoadGameController.Instance.targetLocation.ToString();
        }
        else
        {
            newData.IsInCrossyRoad = false;
        }

        // Player
        Player player = Player.Instance;
        newData.CharactorName = player.CharactorName;
        newData.Money = player.Money;
        newData.MaxSP = player.MaxSP;
        newData.SP = player.SP;
        newData.moveStep = player.moveStep;
        newData.CP = player.CP;
        newData.BaseHourlyWage = player.BaseHourlyWage;
        newData.FiredPenaltyDays = player.FiredPenaltyDays;

        newData.ClassCount_LoveAndLit = player.ClassCount_LoveAndLit;
        newData.ClassCount_Humanities = player.ClassCount_Humanities;
        newData.ClassCount_Entrepreneurship = player.ClassCount_Entrepreneurship;
        newData.ClassCount_FoodScience = player.ClassCount_FoodScience;

        newData.Player_CurrentLocation = player.CurrentLocation.ToString();
        newData.Player_NextLocation = player.NextLocation.ToString();
        newData.Player_PreviousLocation = player.PreviousLocation.ToString();

        // Hina
        Hina hina = Hina.Instance;
        newData.Hina_Favorability = hina.Favorability;
        newData.Hina_MoodStability = hina.MoodStability;
        newData.Hina_Pressure = hina.Pressure;
        newData.HinaSp = hina.HinaSp;
        newData.HinaAbilityValues = hina.HinaAbilityValues;

        newData.Hina_CurrentLocation = hina.CurrentLocation.ToString();
        newData.Hina_NextLocation = hina.NextLocation.ToString();
        newData.Hina_PreviousLocation = hina.PreviousLocation.ToString();

        newData.Hina_CurrentMood = hina.CurrentMood.ToString();

        newData.Hina_CurrentHomeState = hina.currentHomeState.ToString();
        newData.Hina_PreviousHomeState = hina.previousHomeState.ToString();

        newData.Hina_HCount = hina.HCount;

        newData.isExhaustedSleep = hina.isExhaustedSleep;
        newData.hasEatenDinner = hina.hasEatenDinner;

        newData.ashamedHoursLeft = hina.ashamedHoursLeft;
        newData.canBathCd = hina.canBathCd; 

        // Kaoru
        Kaoru kaoru = Kaoru.Instance;
        newData.Kaoru_Favorability = kaoru.Favorability;

        newData.Kaoru_CurrentLocation = kaoru.CurrentLocation.ToString();
        newData.Kaoru_NextLocation = kaoru.NextLocation.ToString();
        newData.Kaoru_PreviousLocation = kaoru.PreviousLocation.ToString();

        // C. 儲存章節與其他資訊
        // (這裡未來可以接 DialogManager.Instance.LastPlayedMainStoryTitle)
        //newData.ChapterTitle = "範例章節";
        newData.Description = "存檔測試...";
        newData.IsEmpty = false;

        // 2. 更新字典
        _saveSlots[index] = newData;

        // 3. 立刻寫入硬碟
        SaveAllToDisk();
    }

    /// <summary>
    /// 執行讀檔
    /// </summary>
    public void LoadGame(int index)
    {
        if (!_saveSlots.ContainsKey(index)) return;
        GameSaveData data = _saveSlots[index];

        if (data.IsEmpty)
        {
            Debug.LogWarning("這是空存檔，無法讀取");
            return;
        }

        Debug.Log($"正在讀取 Slot {index}: {data.LastPlayedMainStoryTitle}");

        //撥放轉場動畫
        SceneController.Instance.ChangeState(new GameScene(data));
    }

    /// <summary>
    /// [新增] 刪除存檔：將指定格子的資料覆寫為空，並寫入硬碟
    /// </summary>
    public void DeleteSave(int index)
    {
        if (!_saveSlots.ContainsKey(index)) return;

        // 建立一個新的空資料覆蓋上去
        GameSaveData emptyData = new GameSaveData();
        emptyData.SaveSlotIndex = index;
        emptyData.IsEmpty = true;

        _saveSlots[index] = emptyData;

        // 立刻寫入硬碟
        SaveAllToDisk();
        Debug.Log($"[SaveLoadManager] 已刪除存檔 Slot {index}");
    }
}
