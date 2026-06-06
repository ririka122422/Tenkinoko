using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Linq; // 引用這個方便搜尋 List

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance;
    public TMP_Text CurrentToDoMissionHint;

    public bool FinishCh0 = false;
    public bool FinishCh1 = false;

    // --- [新增] 儲存任務的列表 ---
    public List<Mission> CurrentMissionList = new List<Mission>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Initilize(GameSaveData gameSaveData)
    {
        // 1. 還原 UI 文字
        SetMissionHint(gameSaveData.CurrentMissionHintText);

        // 2. 還原章節進度
        FinishCh0 = gameSaveData.IsFinishCh0;
        FinishCh1 = gameSaveData.IsFinishCh1;

        // 3. 還原任務列表
        CurrentMissionList.Clear();
        CurrentMissionList = new List<Mission>(gameSaveData.SavedMissions);

        Debug.Log($"[SaveLoadManager] 任務還原完成，目前有 {CurrentMissionList.Count} 個任務");
    }

    // 設定 UI 顯示
    public void SetMissionHint(string missionName)
    {
        CurrentToDoMissionHint.text = missionName;
    }

    // --- [實作] 註冊新任務 ---
    public void NewMission(string missionName, MissionType missionType)
    {
        // 檢查是否已經有同名任務，避免重複
        Mission existMission = CurrentMissionList.Find(x => x.Name == missionName);

        if (existMission == null)
        {
            Mission newM = new Mission(missionName, missionType);
            CurrentMissionList.Add(newM);

            // 自動更新 UI 提示
            SetMissionHint(missionName);
            Debug.Log($"[MissionManager] 新增任務: {missionName}");
        }
    }

    // --- [實作] 增加任務進度 Log ---
    public void AddMissionLog(string missionName, string log)
    {
        Mission target = CurrentMissionList.Find(x => x.Name == missionName);
        if (target != null)
        {
            string newLog = $"{WeakDaysManager.Instance.CurrentDate:MM/dd} \n{log}";
            target.addLog(log);
            Debug.Log($"[MissionManager] 任務 {missionName} 更新: {log}");
        }
        else
        {
            Debug.LogWarning($"[MissionManager] 找不到任務: {missionName}，無法更新 Log");
        }
    }

    /// <summary>
    /// 取得特定類型的所有任務 (包含已完成與未完成)
    /// </summary>
    public List<Mission> GetMissionsByType(MissionType type)
    {
        // 使用 LINQ 的 Where 語法進行過濾，最後轉回 List
        return CurrentMissionList.Where(x => x.MissionType == type).ToList();
    }

    /// <summary>
    /// (選用) 取得特定類型且「未完成」的任務
    /// 用途：顯示在 UI 上的 "當前任務" 列表
    /// </summary>
    public List<Mission> GetActiveMissionsByType(MissionType type)
    {
        return CurrentMissionList
            .Where(x => x.MissionType == type && x.MissionFinish == false)
            .ToList();
    }
    public void SetMissionFinish(string missionName)
    {
        Mission target = CurrentMissionList.Find(x => x.Name == missionName);
        if (target != null)
        {
            target.MissionFinish = true;
        }
    }
}
public enum MissionType
{
    Main,
    Sub,
    Daily
}

[System.Serializable] // <--- 關鍵：加上這行才能被存檔
public class Mission
{
    public string Name;
    public MissionType MissionType;
    public bool MissionFinish = false;

    // 建議改為 public 或是加上 [SerializeField] 讓 JsonUtility 能讀取
    public List<string> ProcessLog = new List<string>(); // <--- 關鍵：記得要 new 出來！

    public Mission(string name, MissionType missionType)
    {
        Name = name;
        MissionType = missionType;
        // ProcessLog = new List<string>(); // 寫在這裡也可以
    }

    public void addLog(string LogString)
    {
        ProcessLog.Add(LogString);
    }
}