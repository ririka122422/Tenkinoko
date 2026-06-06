using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System; // �Ω� Action

public class ConfirmationPopup : MonoBehaviour
{
    public static ConfirmationPopup Instance;

    [Header("UI Components")]
    public GameObject panelRoot;
    public TextMeshProUGUI messageText;
    public Button confirmBtn;
    public Button cancelBtn;

    private Action onConfirmCallback;
    private Action onCancelCallback;

    private TMP_Text confirmBtnText;
    private TMP_Text cancelBtnText;
    private string defaultConfirmText;
    private string defaultCancelText;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        panelRoot.SetActive(false);
        confirmBtn.onClick.AddListener(OnConfirm);
        cancelBtn.onClick.AddListener(OnCancel);

        confirmBtnText = confirmBtn.GetComponentInChildren<TMP_Text>();
        cancelBtnText = cancelBtn.GetComponentInChildren<TMP_Text>();
        if (confirmBtnText != null) defaultConfirmText = confirmBtnText.text;
        if (cancelBtnText != null) defaultCancelText = cancelBtnText.text;
    }

    public void Show(string message, Action onConfirm, Action onCancel = null, string confirmText = null, string cancelText = null, bool showCancelButton = true)
    {
        messageText.text = message;
        onConfirmCallback = onConfirm;
        onCancelCallback = onCancel;

        if (confirmBtnText != null)
            confirmBtnText.text = confirmText ?? defaultConfirmText;
        if (cancelBtnText != null)
            cancelBtnText.text = cancelText ?? defaultCancelText;

        cancelBtn.gameObject.SetActive(showCancelButton);

        panelRoot.SetActive(true);
    }

    public void Hide()
    {
        messageText.text = "";
        onConfirmCallback = null;
        onCancelCallback = null;
        panelRoot.SetActive(false);
    }

    void OnConfirm()
    {
        panelRoot.SetActive(false);
        if (onConfirmCallback != null) onConfirmCallback.Invoke();
    }

    void OnCancel()
    {
        panelRoot.SetActive(false);
        if (onCancelCallback != null) onCancelCallback.Invoke();
    }
}