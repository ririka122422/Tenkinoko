using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System; // 需要引用 System 來使用 Action

public class Phone_MissionTitleUI : MonoBehaviour
{
    public Mission Mission;
    public TMP_Text MissionTitle;
    public Image isFinish;
    public Button Button;

    /// <summary>
    /// 初始化這個任務按鈕的顯示與功能
    /// </summary>
    /// <param name="missionData">任務資料</param>
    /// <param name="onClickCallback">當被點擊時，要通知主面板的方法</param>
    public void Setup(Mission missionData, Action<Mission> onClickCallback)
    {
        Mission = missionData;
        MissionTitle.text = Mission.Name;

        // 根據任務是否完成來顯示或隱藏圖示
        if (isFinish != null)
        {
            isFinish.gameObject.SetActive(Mission.MissionFinish);
        }

        // 清除舊的事件並綁定新的點擊事件
        Button.onClick.RemoveAllListeners();
        Button.onClick.AddListener(() =>
        {
            onClickCallback?.Invoke(Mission);
        });
    }
}