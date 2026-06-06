using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveLoad_UIManager : MonoBehaviour
{
    public static SaveLoad_UIManager Instance;

    [Header("UI 連結")]
    [SerializeField] private GameObject RootPanel;
    public Animator Animator;

    [Header("存檔列表")]
    [SerializeField] private SaveSlotUI quickSaveSlotUI; // 快速存檔格 (Index 0)
    [SerializeField] private Transform slotContent;      // 列表容器
    [SerializeField] private SaveSlotUI slotPrefab;      // 存檔格預製物

    [Header("操作按鈕")]
    [SerializeField] private Button btnClose;

    private List<SaveSlotUI> _scrollListSlots = new List<SaveSlotUI>();
    private bool _isSaveMode = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

    }

    public void Initilize()
    {
        GenerateSlots();
        btnClose.onClick.AddListener(ClosePanel);
    }
    private void GenerateSlots()
    {
        if (quickSaveSlotUI != null)
        {
            quickSaveSlotUI.Initialize(0, OnSlotClicked, OnSlotDeleteClicked);
        }

        // --- 修改這裡：清空 Content 但保留 quickSaveSlotUI ---
        foreach (Transform child in slotContent)
        {
            // 如果這個子物件就是快速存檔格，跳過不刪除
            if (quickSaveSlotUI != null && child.gameObject == quickSaveSlotUI.gameObject)
            {
                continue; // 跳到下一個迴圈
            }

            // 否則就刪除它
            Destroy(child.gameObject);
        }

        _scrollListSlots.Clear();

        int maxSlots = SaveLoadManager.Instance.MaxSlots;

        for (int i = 1; i < maxSlots; i++)
        {
            SaveSlotUI ui = Instantiate(slotPrefab, slotContent);
            ui.Initialize(i, OnSlotClicked, OnSlotDeleteClicked);
            _scrollListSlots.Add(ui);
        }

        // [新增] 確保快速存檔格永遠排在 Content 的最上面 (Index 0)
        if (quickSaveSlotUI != null)
        {
            quickSaveSlotUI.transform.SetSiblingIndex(0);
        }
    }

    public void ShowMode(bool isSaveMode)
    {
        if (SceneController.Instance.CurrentStateEnum == SceneType.EditScene)
        {
            Debug.LogWarning("非遊戲中無法使用");
            return;
        }

        _isSaveMode = isSaveMode;
        StartCoroutine(ShowUI());
        RefreshUI();
    }

    public void ClosePanel()
    {
        StartCoroutine(HideUI());
    }

    public void RefreshUI()
    {
        // 1. 刷新快速存檔格
        if (quickSaveSlotUI != null)
        {
            GameSaveData quickData = SaveLoadManager.Instance.GetSaveData(0);
            quickSaveSlotUI.SetDisplay(quickData, _isSaveMode);
        }

        // 2. 刷新列表存檔格
        for (int i = 0; i < _scrollListSlots.Count; i++)
        {
            int realDataIndex = i + 1;
            GameSaveData data = SaveLoadManager.Instance.GetSaveData(realDataIndex);
            _scrollListSlots[i].SetDisplay(data, _isSaveMode);
        }
    }
    // --- 點擊存檔格的主要邏輯 ---
    private void OnSlotClicked(int index)
    {
        GameSaveData currentData = SaveLoadManager.Instance.GetSaveData(index);
        bool isEmpty = currentData == null || currentData.IsEmpty;

        if (_isSaveMode)
        {
            // 【存檔模式】

            // 1. 如果是快速存檔 (Index == 0)，直接存入不跳提示
            if (index == 0)
            {
                ExecuteSave(index);
                return;
            }

            // 2. 如果是一般存檔 (Index > 0)，一律跳出確認視窗
            // 根據是否為空存檔，顯示不同的標題與提示文字
            string title = isEmpty ? "建立存檔" : "覆寫存檔";
            string message = isEmpty ? "確定要在此位置建立新的存檔嗎？" : "此位置已有存檔資料，\n確定要覆寫嗎？";

            ActionChacker.Instance.ShowPanel(
                () => Debug.Log("取消存檔"),
                () => ExecuteSave(index),
                title,
                message
            );
        }
        else
        {
            // 【讀檔模式】
            if (isEmpty) return; // 雙重防呆，雖然 UI 按鈕應該已被禁用

            string title = currentData.LastPlayedMainStoryTitle;
            ActionChacker.Instance.ShowPanel(
                () => Debug.Log("取消載入"),
                () => OnClickLoadGame(index),
                "載入存檔",
                $"確定要載入此進度嗎？\n{title}"
            );
        }
    }

    private void OnClickLoadGame(int index)
    {
        ClosePanel();
        SaveLoadManager.Instance.LoadGame(index);
    }

    private void ExecuteSave(int index)
    {
        SaveLoadManager.Instance.SaveGame(index);
        RefreshUI();
    }

    // --- 點擊刪除按鈕的邏輯 ---
    private void OnSlotDeleteClicked(int index)
    {
        ActionChacker.Instance.ShowPanel(
            () => Debug.Log("取消刪除"),
            () => ExecuteDelete(index),
            "刪除存檔",
            "確定要刪除此存檔嗎？\n刪除後將無法恢復！"
        );
    }

    private void ExecuteDelete(int index)
    {
        SaveLoadManager.Instance.DeleteSave(index);
        RefreshUI();
    }


    private IEnumerator ShowUI()
    {
        Animator.SetBool("isShow", true);
        yield return new WaitForEndOfFrame();
        CameraSetting.Instance.SetBlurTo(15, 0.2f);

        yield return new WaitForSeconds(0.3f);
    }

    private IEnumerator HideUI()
    {
        Animator.SetBool("isShow", false);
        yield return new WaitForEndOfFrame();
        CameraSetting.Instance.SetBlurTo(0, 0.2f);

        yield return new WaitForSeconds(0.3f);
    }
}