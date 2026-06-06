using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using TMPro;

public class Hina_HGame : MonoBehaviour
{
    public static Hina_HGame Instance;
    public bool IsGameFinished { get; private set; } = false;

    [Header("UI 面板")]
    [SerializeField] GameObject GamePanel;
    [SerializeField] Button ExitGame;

    [Header("服裝設定 - 上衣")]
    [SerializeField] Image TopImage;
    [Tooltip("上衣差分圖 (順序: 0=全穿, 最後一張=全脫)")]
    [SerializeField] List<Sprite> TopSprites;
    [SerializeField] GameObject TopInteractArea;
    private int currentTopLayer;

    [Header("服裝設定 - 褲子")]
    [SerializeField] Image BottomImage;
    [Tooltip("褲子差分圖 (順序: 0=全穿, 最後一張=全脫)")]
    [SerializeField] List<Sprite> BottomSprites;
    [SerializeField] GameObject BottomInteractArea;
    private int currentBottomLayer;

    [Header("安全模式設定")]
    [SerializeField] Button SwichSafeMaskBtn;
    [SerializeField] GameObject SafeMask;

    [SerializeField] TMP_Text SafeModeHint;
    private bool isSafeMaskEnable = true;

    [Header("滑動設定")]
    [SerializeField] float dragThreshold = 50f;
    private Vector2 dragStartPos;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (GamePanel != null) GamePanel.SetActive(false);

        if (ExitGame != null) ExitGame.onClick.AddListener(OnExitClicked);
        if (SwichSafeMaskBtn != null) SwichSafeMaskBtn.onClick.AddListener(ToggleSafeMode);

        // 初始化服裝層數：0 代表「全穿」(List 的第一張圖)
        currentTopLayer = 0;
        currentBottomLayer = 0;

        SetupDragEvent(TopInteractArea, true);
        SetupDragEvent(BottomInteractArea, false);

        UpdateClothingUI();

        GameController.Instance.OnSafeModeChange += OnSaveModeChange;
    }

    public void OpenGame()
    {
        if (GamePanel != null) GamePanel.SetActive(true);
        IsGameFinished = false;

        // 每次進入遊戲確保安全模式是開啟的
        isSafeMaskEnable = true;
        if (SafeMask != null) SafeMask.SetActive(isSafeMaskEnable);

        // 【新增修改】每次進入遊戲時，將衣服層數重置為 0 (全穿狀態)
        currentTopLayer = 0;
        currentBottomLayer = 0;

        UpdateClothingUI();
    }

    private void OnExitClicked()
    {
        if (GamePanel != null) GamePanel.SetActive(false);
        IsGameFinished = true;
    }

    private void ToggleSafeMode()
    {
        isSafeMaskEnable = !isSafeMaskEnable;
        if (SafeMask != null) SafeMask.SetActive(isSafeMaskEnable);
    }

    private void SetupDragEvent(GameObject interactObj, bool isTop)
    {
        if (interactObj == null) return;

        EventTrigger trigger = interactObj.GetComponent<EventTrigger>();
        if (trigger == null) trigger = interactObj.AddComponent<EventTrigger>();

        EventTrigger.Entry entryBegin = new EventTrigger.Entry();
        entryBegin.eventID = EventTriggerType.BeginDrag;
        entryBegin.callback.AddListener((data) => { dragStartPos = ((PointerEventData)data).position; });
        trigger.triggers.Add(entryBegin);

        EventTrigger.Entry entryEnd = new EventTrigger.Entry();
        entryEnd.eventID = EventTriggerType.EndDrag;
        entryEnd.callback.AddListener((data) => { OnDragEnd((PointerEventData)data, isTop); });
        trigger.triggers.Add(entryEnd);

        EventTrigger.Entry entryDrag = new EventTrigger.Entry();
        entryDrag.eventID = EventTriggerType.Drag;
        entryDrag.callback.AddListener((data) => { });
        trigger.triggers.Add(entryDrag);
    }

    private void OnDragEnd(PointerEventData data, bool isTop)
    {
        Vector2 dragEndPos = data.position;
        float dragDistanceY = dragEndPos.y - dragStartPos.y;

        if (Mathf.Abs(dragDistanceY) > dragThreshold)
        {
            if (dragDistanceY > 0)
            {
                // Y變大 (往上滑) -> 穿起衣服 -> Index 減少 (往 0 靠近)
                ChangeClothing(isTop, -1);
            }
            else
            {
                // Y變小 (往下滑) -> 脫掉衣服 -> Index 增加 (往陣列尾端靠近)
                ChangeClothing(isTop, 1);
            }
        }
    }

    private void ChangeClothing(bool isTop, int direction)
    {
        if (isTop)
        {
            // 將數值限制在 0 (全穿) 到 最大層數 (全脫) 之間
            currentTopLayer = Mathf.Clamp(currentTopLayer + direction, 0, TopSprites.Count - 1);
        }
        else
        {
            currentBottomLayer = Mathf.Clamp(currentBottomLayer + direction, 0, BottomSprites.Count - 1);
        }

        UpdateClothingUI();
    }

    private void UpdateClothingUI()
    {
        if (TopImage != null && TopSprites.Count > currentTopLayer)
        {
            TopImage.sprite = TopSprites[currentTopLayer];
        }

        if (BottomImage != null && BottomSprites.Count > currentBottomLayer)
        {
            BottomImage.sprite = BottomSprites[currentBottomLayer];
        }
    }

    private void OnSaveModeChange(bool isSaveMode)
    {
        SwichSafeMaskBtn.interactable = !isSaveMode;
        SafeModeHint.gameObject.SetActive(isSaveMode);
    }
}