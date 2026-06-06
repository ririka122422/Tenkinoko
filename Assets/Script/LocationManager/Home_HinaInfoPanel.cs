using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Home_HinaInfoPanel : MonoBehaviour
{
    public static Home_HinaInfoPanel Instance;

    [Header("顯示模式設定")]
    [Tooltip("開啟時：由外部觸發顯示，並跟隨目標。\n關閉時：永遠顯示在編輯器預設位置，且不隱藏。")]
    public bool isTrackingMode = true;

    [SerializeField] Image HomeHina;
    [SerializeField] Image RootPanel;

    [Header("UI 元件")]
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] TMP_Text HinaMood;
    [SerializeField] TMP_Text HinaFavorability;
    [SerializeField] TMP_Text HinaAbilityValues;
    [SerializeField] TMP_Text HinaPreasureValues;
    [SerializeField] TMP_Text HinaSP;

    [Header("數值變動動畫")]
    [SerializeField] Animator Animator_Favorability;
    [SerializeField] TMP_Text Text_addFavorability;
    [SerializeField] Animator Animator_HinaPreasure;
    [SerializeField] TMP_Text Text_addPreasure;

    [Header("目標跟隨設定")]
    [Tooltip("面板顯示時相對於 HomeHina 『頂端邊緣』的偏移量 (建議設小一點，例如 Y=20)")]
    [SerializeField] Vector2 targetOffset = new Vector2(0f, 20f);

    [Header("滑鼠跟隨設定 (保留)")]
    [Tooltip("讓面板稍微偏離游標，避免擋住滑鼠點擊")]
    [SerializeField] Vector2 mouseOffset = new Vector2(20f, -20f);

    private RectTransform rootRect;
    private Canvas parentCanvas;
    private Coroutine fadeCoroutine;

    // 用來記錄編輯器中的預設位置
    private Vector3 defaultLocalPosition;

    public bool ActivePositionOverTarget;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // 取得 UI 相關元件
        rootRect = RootPanel.GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();

        // 記錄初始在編輯器中擺放的預設位置
        defaultLocalPosition = rootRect.localPosition;

        // 確保有 CanvasGroup 元件可用於淡入淡出
        if (canvasGroup == null) canvasGroup = RootPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = RootPanel.gameObject.AddComponent<CanvasGroup>();

        // 根據初始設定決定一開始的顯示狀態
        if (isTrackingMode)
        {
            canvasGroup.alpha = 0f;
            RootPanel.gameObject.SetActive(false);
        }
        else
        {
            canvasGroup.alpha = 1f;
            RootPanel.gameObject.SetActive(true);
            UpdateInfo();
        }
    }

    private void Start()
    {
        Hina.Instance.OnAddHinaFavorability += OnAddHinaFavorability;
        Hina.Instance.OnAddHinaPressure += OnAddHinaPreasure;
        Hina.Instance.OnAddHinaHinaSp += UpdateInfo;
        Hina.Instance.OnAddHinaAbility += UpdateInfo;

        UpdateInfo();
    }

    /// <summary>
    /// 動態切換顯示模式 (可用於遊戲運行中的設定切換)
    /// </summary>
    public void SetTrackingMode(bool track)
    {
        isTrackingMode = track;

        if (!isTrackingMode)
        {
            // 切換為「不跟蹤」：停止淡出入，恢復預設位置，強制顯示
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            rootRect.localPosition = defaultLocalPosition;
            canvasGroup.alpha = 1f;
            RootPanel.gameObject.SetActive(true);
            UpdateInfo();
        }
        else
        {
            // 切換為「跟蹤」：先隱藏起來，等待外部呼叫 ShowPanel
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            canvasGroup.alpha = 0f;
            RootPanel.gameObject.SetActive(false);
        }
    }

    // ==========================================
    // 開關面板的方法 (含 0.3 秒淡入淡出)
    // ==========================================
    public void ShowPanel()
    {
        UpdateInfo();

        // 如果不跟蹤，表示面板已經永遠固定顯示在畫面上，直接略過後續的移動與淡入
        if (!isTrackingMode) return;

        // 顯示前先確認並設定在 HomeHina 頭頂的位置
        PositionOverTarget();

        RootPanel.gameObject.SetActive(true);

        // 停止可能正在進行的淡出動畫，並開始淡入
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeAlpha(1f, 0.3f));
    }

    public void HidePanel()
    {
        // 如果不跟蹤，表示面板要永遠顯示，直接忽略隱藏指令
        if (!isTrackingMode) return;

        // 停止可能正在進行的淡入動畫，並開始淡出
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeAlphaAndHide(0f, 0.3f));
    }

    public void UpdateInfo(int value = 0)//數值是配合Update用的，無意義。
    {
        HinaMood.text = $"{Hina.Instance.GetHinaMoodStringCN()}";
        HinaFavorability.text = $"{Hina.Instance.Favorability}";
        HinaAbilityValues.text = $"{Hina.Instance.HinaAbilityValues}";
        HinaPreasureValues.text = $"{Hina.Instance.Pressure}";
        HinaSP.text = $"{Hina.Instance.GetHinaSpDiscrip()}";
    }

    // ==========================================
    // 淡入淡出協程邏輯
    // ==========================================
    private IEnumerator FadeAlpha(float targetAlpha, float duration)
    {
        float startAlpha = canvasGroup.alpha;
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    private IEnumerator FadeAlphaAndHide(float targetAlpha, float duration)
    {
        // 先等待淡出完成
        yield return StartCoroutine(FadeAlpha(targetAlpha, duration));

        // 完全透明後才關閉物件
        RootPanel.gameObject.SetActive(false);
    }

    // ==========================================
    // 目標定位邏輯 (相對於 HomeHina 頂端)
    // ==========================================
    private void PositionOverTarget()
    {
        if (HomeHina == null || parentCanvas == null || rootRect.parent == null) return;

        RectTransform targetRect = HomeHina.GetComponent<RectTransform>();
        if (targetRect == null) return;

        RectTransform parentRect = rootRect.parent as RectTransform;
        Camera uiCamera = parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : parentCanvas.worldCamera;

        // 1. 取得 HomeHina 圖片的四個世界座標角落
        // corners[0] = 左下, corners[1] = 左上, corners[2] = 右上, corners[3] = 右下
        Vector3[] corners = new Vector3[4];
        targetRect.GetWorldCorners(corners);

        // 2. 計算頂端邊緣的中心點 (左上和右上的中心點)
        Vector3 topCenterWorld = (corners[1] + corners[2]) / 2f;

        // 3. 將頂端中心點的世界座標轉換為螢幕座標
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(uiCamera, topCenterWorld);

        // 4. 將螢幕座標轉換為面板父層的區域座標
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            screenPoint,
            uiCamera,
            out Vector2 localPoint))
        {
            // 5. 套用偏移量 (此時 localPoint 已經精準在頭頂邊緣了)
            rootRect.localPosition = localPoint + targetOffset;
        }
    }

    // === 接收事件後要執行的邏輯 ===
    private void OnAddHinaFavorability(int addedValue)
    {
        if (Animator_Favorability != null)
        {
            // 1. 在播放動畫前，先把傳過來的數字更新到文字上
            if (Text_addFavorability != null)
            {
                if (addedValue >= 0)
                    Text_addFavorability.text = $"+{addedValue}";
                else
                    Text_addFavorability.text = $"{addedValue}";
            }

            // 2. 更新完文字後，立刻強制從第 0 幀播放動畫
            Animator_Favorability.Play("ShowAnimation", -1, 0f);
        }
        UpdateInfo();
    }

    private void OnAddHinaPreasure(int addedValue)
    {
        if (Animator_HinaPreasure != null)
        {
            // 1. 在播放動畫前，先把傳過來的數字更新到文字上
            if (Text_addPreasure != null)
            {
                if (addedValue >= 0)
                    Text_addPreasure.text = $"+{addedValue}";
                else
                    Text_addPreasure.text = $"{addedValue}";
            }

            // 2. 更新完文字後，立刻強制從第 0 幀播放動畫
            Animator_HinaPreasure.Play("ShowAnimation", -1, 0f);
        }
        UpdateInfo();
    }


    // ==========================================
    // 游標跟隨邏輯 (保留)
    // ==========================================
    /*
    private void Update()
    {
        // 如果面板是開啟狀態，每一幀更新位置
        if (RootPanel.activeSelf)
        {
            FollowMouse();
        }
    }
    */

    private void FollowMouse()
    {
        // 確保有 Canvas 以及父物件
        if (parentCanvas == null || rootRect.parent == null) return;

        RectTransform parentRect = rootRect.parent as RectTransform;

        // 判斷目前的 Canvas 模式，Overlay 模式必須傳 null，Camera 模式傳 worldCamera
        Camera uiCamera = parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : parentCanvas.worldCamera;

        // 將螢幕的游標座標轉換為「父層物件」內的區域座標 (Local Point)
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            Input.mousePosition,
            uiCamera,
            out Vector2 localPoint))
        {
            // 在區域座標下直接加上偏移量
            rootRect.localPosition = localPoint + mouseOffset;
        }
    }
}