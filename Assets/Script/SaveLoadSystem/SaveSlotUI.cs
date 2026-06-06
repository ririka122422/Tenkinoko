using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class SaveSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private int _myIndex;

    [Header("UI 元件")]
    [SerializeField] private TextMeshProUGUI indexText;
    [SerializeField] private TextMeshProUGUI dateText;
    [SerializeField] private TextMeshProUGUI chapterText;
    [SerializeField] private TextMeshProUGUI TargetText;
    [SerializeField] private TextMeshProUGUI TotalDaysPlayed; 
    [SerializeField] private TextMeshProUGUI CurrentClockHour;
    [SerializeField] private TextMeshProUGUI CurrentLocation;
    [SerializeField] private Image ShortCut;

    [SerializeField] private Button btnSelf;
    [SerializeField] private Button btnDelete;
    [SerializeField] private GameObject NoDataMask;

    [Header("Hover 顏色設定 - 文字 (IndexText)")]
    [SerializeField] private Color textNormalColor = Color.white;
    [SerializeField] private Color textHoverColor = new Color(0.2f, 0.6f, 1f, 1f);

    [Header("Hover 顏色設定 - 圖片")]
    [SerializeField] private Image hoverTargetImage;
    [SerializeField] private Color imageNormalColor = Color.white;
    [SerializeField] private Color imageHoverColor = new Color(1f, 0.8f, 0.2f, 1f); // 預設給個不同的顏色區分

    private System.Action<int> _onClickCallback;
    private System.Action<int> _onDeleteCallback;

    public void Initialize(int index, System.Action<int> clickCallback, System.Action<int> deleteCallback)
    {
        _myIndex = index;
        _onClickCallback = clickCallback;
        _onDeleteCallback = deleteCallback;

        if (indexText != null)
        {
            indexText.text = (_myIndex == 0) ? "Auto" : $"No.{_myIndex}";
        }

        if (btnSelf != null)
        {
            btnSelf.onClick.RemoveAllListeners();
            btnSelf.onClick.AddListener(() => _onClickCallback?.Invoke(_myIndex));
        }

        if (btnDelete != null)
        {
            btnDelete.onClick.RemoveAllListeners();
            btnDelete.onClick.AddListener(() => _onDeleteCallback?.Invoke(_myIndex));
        }

        ResetHoverColor();
    }

    public void SetDisplay(GameSaveData data, bool isSaveMode)
    {
        bool isEmpty = data == null || data.IsEmpty;

        if (isEmpty)
        {
            if (NoDataMask != null) NoDataMask.SetActive(true);
            if (dateText) dateText.text = "----";
            if (chapterText) chapterText.text = "NO DATA";
            if (TargetText) TargetText.text = "----";
            if (btnDelete != null) btnDelete.gameObject.SetActive(false);
            if (TotalDaysPlayed != null) TotalDaysPlayed.text = $"無資訊";
            if (CurrentClockHour != null) CurrentClockHour.text = $"無資訊";
            if (CurrentLocation != null) CurrentLocation.text = $"無資訊";
        }
        else
        {
            if (NoDataMask != null) NoDataMask.SetActive(false);
            if (dateText) dateText.text = data.SaveDateTime;
            if (chapterText) chapterText.text = data.LastPlayedMainStoryTitle;
            if (TargetText) TargetText.text = $"{data.RemainingDates}";
            if (btnDelete != null) btnDelete.gameObject.SetActive(true);
            if (ShortCut) ShortCut.sprite = ImageManager.Instance.GetCgByName(data.ShortCutImageName);
            if (TotalDaysPlayed != null) TotalDaysPlayed.text = $"第{data.TotalDaysPlayed}天";
            if (CurrentClockHour != null) CurrentClockHour.text = $"{getTimeName(data.inGameCurrentDayTime)} {data.CurrentClockHour}點";
            if (CurrentLocation != null) CurrentLocation.text = $"{GetLocationName(data.Player_CurrentLocation)}";
        }

        if (btnSelf != null)
        {
            btnSelf.interactable = !(!isSaveMode && isEmpty);
        }

        ResetHoverColor();
    }

    // --- 滑鼠移入事件 ---
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (btnSelf != null && btnSelf.interactable)
        {
            // 分別套用文字與圖片的 Hover 顏色
            if (indexText != null) indexText.color = textHoverColor;
            if (hoverTargetImage != null) hoverTargetImage.color = imageHoverColor;
        }
    }

    // --- 滑鼠移出事件 ---
    public void OnPointerExit(PointerEventData eventData)
    {
        ResetHoverColor();
    }

    // --- 恢復預設顏色 ---
    private void ResetHoverColor()
    {
        // 分別套用文字與圖片的 Normal 顏色
        if (indexText != null) indexText.color = textNormalColor;
        if (hoverTargetImage != null) hoverTargetImage.color = imageNormalColor;
    }

    private string getTimeName(string dayTime)
    {
        switch (dayTime)
        {
            case "Morning":
                return "早上";
            case "Noon":
                return "中午";
            case "Afternoon":
                return "下午";
            case "Night":
                return "晚上";
            case "Midnight":
                return "深夜";
            default:
                return "???";
        }
    }
    public string GetLocationName(string type)
    {
        switch (type)
        {
            case "None":
                return "無";
            case "Road":
                return "道路上";
            case "Home":
                return "家裡";
            case "School":
                return "學校";
            case "WorkPlace":
                return "工作";
            case "ShoppingStreet":
                return "商店街";
            case "NightMarket":
                return "夜市";
            default:
                return "無";
        }
    }
}