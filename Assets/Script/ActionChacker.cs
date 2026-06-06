using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro; // 1. 記得引入這個命名空間

public class ActionChacker : MonoBehaviour
{
    public static ActionChacker Instance;

    [Header("UI Components")]
    [SerializeField] Button Button_Yes;
    [SerializeField] Button Button_No;
    [SerializeField] TMP_Text Content_Main;
    [SerializeField] TMP_Text Content_Comment;

    [Header("Panel Control")]
    [SerializeField] GameObject PanelRoot;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        Button_Yes.BindAudio();
        Button_No.BindAudio();
    }

    public void ShowPanel(Action No_Action, Action Yes_Action, string MainContent, string CommentContent)
    {
        CameraSetting.Instance.SetBlurTo(20, 0.1f);
        Content_Main.text = MainContent;
        Content_Comment.text = CommentContent;

        Button_Yes.onClick.RemoveAllListeners();
        Button_No.onClick.RemoveAllListeners();


        Button_Yes.onClick.AddListener(() =>
        {
            Yes_Action?.Invoke();
            HidePanel();
        });

        Button_No.onClick.AddListener(() =>
        {
            No_Action?.Invoke();
            HidePanel();
        });

        if (PanelRoot != null)
            PanelRoot.SetActive(true);
        else
            gameObject.SetActive(true);

        // --- 2. 新增這段邏輯：自動選取右邊按鈕 (Yes) ---
        // 先清除目前的選取，避免 Unity 沒反應
        EventSystem.current.SetSelectedGameObject(null);
        // 設定選取右邊按鈕
        EventSystem.current.SetSelectedGameObject(Button_No.gameObject);
    }

    public void HidePanel()
    {
        CameraSetting.Instance.SetBlurTo(0, 0.1f);
        if (PanelRoot != null)
            PanelRoot.SetActive(false);
        else
            gameObject.SetActive(false);

        // 關閉後，最好把選取狀態清空，不然游標可能會殘留在隱藏的按鈕上
        EventSystem.current.SetSelectedGameObject(null);
    }
}