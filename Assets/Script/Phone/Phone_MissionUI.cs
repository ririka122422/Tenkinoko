using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Phone_MissionUI : MonoBehaviour
{
    public GameObject MissionPanelRoot;

    [Header("Filters")]
    public Button MainMissionFliter;
    public Button SubMissionFliter;
    public Button DailyMissionFliter;

    [Header("Left: Title List")]
    public ScrollRect TitleScrollRect;
    public GameObject TitlePrefab;

    [Header("Right: Content")]
    public ScrollRect MissionContentScrollRect;
    public TMP_Text MissionContent;

    [Header("Controls")]
    public Button CloseMissionUI;

    // === 新增：用來記憶上一次的狀態 ===
    private MissionType lastSelectedType = MissionType.Main; // 預設為主線
    private Mission lastSelectedMission = null;

    private void Start()
    {
        // 綁定過濾器按鈕的點擊事件 (傳入 false 代表是玩家主動切換，不是重新開啟)
        MainMissionFliter.onClick.AddListener(() => LoadMissionList(MissionType.Main, false));
        SubMissionFliter.onClick.AddListener(() => LoadMissionList(MissionType.Sub, false));
        DailyMissionFliter.onClick.AddListener(() => LoadMissionList(MissionType.Daily, false));

        // 綁定關閉按鈕
        CloseMissionUI.onClick.AddListener(Close);

        MissionPanelRoot.SetActive(false);
    }

    /// <summary>
    /// 打開任務面板 (外部呼叫這個來開啟手機的任務 APP)
    /// </summary>
    public void ShowMissionPanel()
    {
        MissionPanelRoot.SetActive(true);

        // 載入上一次記錄的任務類型 (傳入 true 代表是重新開啟面板)
        LoadMissionList(lastSelectedType, true);
    }

    /// <summary>
    /// 載入特定類型的任務列表
    /// </summary>
    /// <param name="type">任務類型</param>
    /// <param name="isReopening">是否為重新開啟面板 (用來判斷要不要恢復上一次選中的任務)</param>
    private void LoadMissionList(MissionType type, bool isReopening)
    {
        // 紀錄當前選擇的類型
        lastSelectedType = type;

        // 1. 清空目前的列表
        foreach (Transform child in TitleScrollRect.content)
        {
            Destroy(child.gameObject);
        }

        // 2. 取得該類型的所有任務
        List<Mission> missions = MissionManager.Instance.GetMissionsByType(type);
        bool foundLastMission = false;

        // 3. 生成任務標題按鈕
        foreach (var mission in missions)
        {
            GameObject newTitleObj = Instantiate(TitlePrefab, TitleScrollRect.content);
            Phone_MissionTitleUI titleUI = newTitleObj.GetComponent<Phone_MissionTitleUI>();

            if (titleUI != null)
            {
                titleUI.Setup(mission, ShowMissionContent);
            }

            // 檢查上次選中的任務是否還在這個列表裡
            if (isReopening && lastSelectedMission == mission)
            {
                foundLastMission = true;
            }
        }

        // 4. 決定右邊的內容要顯示什麼
        if (isReopening && foundLastMission)
        {
            // 情況A：重新開啟面板，且上次看的任務還在 -> 恢復上次的畫面
            ShowMissionContent(lastSelectedMission);
        }
        else if (missions.Count > 0)
        {
            // 情況B：玩家點擊不同分類，或上次的任務消失了 -> 預設顯示列表的第一個任務
            ShowMissionContent(missions[0]);
        }
        else
        {
            // 情況C：這個分類底下完全沒有任務 -> 清空右側內容
            ClearContent();
        }
    }

    /// <summary>
    /// 選擇標題後，更新右側詳細內容
    /// </summary>
    /// <param name="targetMission">被選中的任務</param>
    public void ShowMissionContent(Mission targetMission)
    {
        // 紀錄當前選中的任務
        lastSelectedMission = targetMission;

        // 更新右邊的文字內容
        if (targetMission.ProcessLog != null && targetMission.ProcessLog.Count > 0)
        {
            MissionContent.text = string.Join("\n\n", targetMission.ProcessLog);
        }
        else
        {
            MissionContent.text = "目前還沒有任務紀錄。";
        }

        // 讓 ScrollRect 回到最上面
        MissionContentScrollRect.normalizedPosition = new Vector2(0, 1);
    }

    /// <summary>
    /// 當沒有任務時，清空右側內容
    /// </summary>
    private void ClearContent()
    {
        lastSelectedMission = null;
        MissionContent.text = "目前無任務。";
    }

    /// <summary>
    /// 關閉整個任務 UI 面板
    /// </summary>
    public void Close()
    {
        MissionPanelRoot.SetActive(false);
    }
}