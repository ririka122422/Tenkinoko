using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // ⚠️ 必須加入這個來處理滑鼠 Hover 事件

public class MenuSelecter : MonoBehaviour
{
    [SerializeField] GameObject RootCancas;

    [Header("UI Buttons")]
    [SerializeField] Button openButton;

    [SerializeField] Button Button_QSave;
    [SerializeField] Button Button_Save;
    [SerializeField] Button Button_Load;
    [SerializeField] Button Button_Setting;
    //[SerializeField] Button Button_Gallery;
    [SerializeField] Button Button_StartMenu;

    [Header("MenuSelecter Panels")]
    [SerializeField] GameObject MenuPanel;

    [Header("Animation Settings")]
    [SerializeField] private float animDuration = 0.15f; // 動畫播放時間

    private RectTransform menuRect;
    private Coroutine scaleCoroutine;
    private Coroutine visibilityCoroutine;

    // 記錄滑鼠目前的停靠狀態
    private bool isHoveringButton = false;
    private bool isHoveringPanel = false;

    public void Start()
    {
        RootCancas.SetActive(true);

        menuRect = MenuPanel.GetComponent<RectTransform>();

        // 初始狀態：將選單縮小到 0 並隱藏
        menuRect.localScale = Vector3.zero;
        MenuPanel.SetActive(false);

        // --- 1. 自動綁定 Hover 偵測事件 ---
        // 當滑鼠進出大頭按鈕時
        AddHoverListener(openButton.gameObject, (isHovering) => {
            isHoveringButton = isHovering;
            CheckMenuVisibility();
        });

        // 當滑鼠進出選單面板時
        AddHoverListener(MenuPanel, (isHovering) => {
            isHoveringPanel = isHovering;
            CheckMenuVisibility();
        });

        openButton.BindAudio();

        Button_Setting.BindAudio();
        Button_QSave.BindAudio();
        Button_Save.BindAudio();
        Button_Load.BindAudio();
        Button_StartMenu.BindAudio();


        if (Button_Setting != null) Button_Setting.onClick.AddListener(OnSettingClicked);
        if (Button_QSave != null) Button_QSave.onClick.AddListener(OnQuickSaveClicked);
        if (Button_Save != null) Button_Save.onClick.AddListener(OnSaveClicked);
        if (Button_Load != null) Button_Load.onClick.AddListener(OnLoadClicked);
        if (Button_StartMenu != null) Button_StartMenu.onClick.AddListener(OnBackToStartMenuClicked);

    }

    private void OnDestroy()
    {
        if (Button_Setting != null) Button_Setting.onClick.RemoveListener(OnSettingClicked);
        if (Button_QSave != null) Button_QSave.onClick.RemoveListener(OnQuickSaveClicked);
        if (Button_Save != null) Button_Save.onClick.RemoveListener(OnSaveClicked);
        if (Button_Load != null) Button_Load.onClick.RemoveListener(OnLoadClicked);
        if (Button_StartMenu != null) Button_StartMenu.onClick.RemoveListener(OnBackToStartMenuClicked);
    }

    // --- 自動加入 Hover 監聽器的輔助函式 ---
    private void AddHoverListener(GameObject targetObj, Action<bool> onHoverStateChanged)
    {
        UIHoverListener listener = targetObj.AddComponent<UIHoverListener>();
        listener.OnHoverChanged = onHoverStateChanged;
    }

    // --- 判斷是否該顯示選單的核心邏輯 ---
    private void CheckMenuVisibility()
    {
        if (visibilityCoroutine != null) StopCoroutine(visibilityCoroutine);
        visibilityCoroutine = StartCoroutine(VisibilityRoutine());
    }

    private IEnumerator VisibilityRoutine()
    {
        // 💡 給予極短的緩衝時間 (0.1秒)
        // 這樣玩家滑鼠從「按鈕」移動到「選單」的過程中，選單才不會閃爍或突然關閉
        yield return new WaitForSeconds(0.1f);

        bool shouldShow = isHoveringButton || isHoveringPanel;

        if (shouldShow && !MenuPanel.activeSelf)
        {
            MenuPanel.SetActive(true);
            if (scaleCoroutine != null) StopCoroutine(scaleCoroutine);
            scaleCoroutine = StartCoroutine(ScaleMenu(Vector3.one)); // 展開到 1
        }
        else if (!shouldShow && MenuPanel.activeSelf)
        {
            if (scaleCoroutine != null) StopCoroutine(scaleCoroutine);
            scaleCoroutine = StartCoroutine(ScaleMenu(Vector3.zero, () => {
                MenuPanel.SetActive(false); // 縮完後關閉物件節省效能
            }));
        }
    }

    // --- 處理縮放動畫的協程 ---
    private IEnumerator ScaleMenu(Vector3 targetScale, Action onComplete = null)
    {
        Vector3 startScale = menuRect.localScale;
        float time = 0;

        while (time < animDuration)
        {
            time += Time.deltaTime;
            float t = time / animDuration;
            // 加上一點 EaseOut 的平滑效果
            t = t * (2f - t);

            menuRect.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }

        menuRect.localScale = targetScale;
        onComplete?.Invoke();
    }

    // ... (其餘邏輯函式保持不變) ...
    private void OnQuickSaveClicked() { if (SaveLoadManager.Instance != null) SaveLoadManager.Instance.QuickSave(); }
    private void OnSaveClicked() { if (SaveLoadManager.Instance != null) SaveLoad_UIManager.Instance.ShowMode(true); }
    private void OnLoadClicked() { if (SaveLoadManager.Instance != null) SaveLoad_UIManager.Instance.ShowMode(false); }
    private void OnSettingClicked() { if (SettingPanelManager.Instance != null) SettingPanelManager.Instance.ShowSettingPanel(); }
    // private void OnGalleryClicked() { if (GalleryManager.Instance != null) GalleryManager.Instance.ShowGalleryPanel(); }

    private void OnBackToStartMenuClicked()
    {
        ActionChacker.Instance.ShowPanel(
            () => Debug.Log("取消"),
            () => SceneController.Instance.GoToStartMenu(),
            "是否返回主選單",
            "若尚未存檔 進度將會消失"
        );
    }
}

// ==========================================================
// 輔助類別：用來捕捉滑鼠進入/離開 UI 的事件
// ==========================================================
public class UIHoverListener : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Action<bool> OnHoverChanged;

    public void OnPointerEnter(PointerEventData eventData)
    {
        OnHoverChanged?.Invoke(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OnHoverChanged?.Invoke(false);
    }
}