using UnityEngine;
using TMPro; // 如果是用舊版 Text，請改用 UnityEngine.UI
using UnityEngine.UI;
using System.Collections;

public class PlayerNameSetter : MonoBehaviour
{
    public static PlayerNameSetter Instance;

    [Header("UI 元件")]
    [SerializeField] private GameObject panel;           // 整個設定名字的 UI 面板
    [SerializeField] private TMP_InputField inputName;   // 輸入框
    [SerializeField] private Button btnConfirm;          // 確認按鈕
    [SerializeField] private TextMeshProUGUI txtError;   // (選用) 錯誤訊息提示

    // 狀態旗標：告訴 GameController 是否已經完成輸入
    public bool IsConfirm { get; private set; } = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);


    }
    public void Initialize()
    {
        // 綁定按鈕事件
        btnConfirm.onClick.AddListener(OnConfirmClick);

        // 初始隱藏
        panel.SetActive(false);
        if (txtError != null) txtError.text = "";
    }

    // 由 GameController 呼叫，打開面板
    public void OpenPanel()
    {
        inputName.text = ""; // 清空輸入框
        IsConfirm = false;   // 重置狀態
        panel.SetActive(true);
    }

    // 按下確認按鈕
    private void OnConfirmClick()
    {
        // 簡單的防呆：不能空白
        if (string.IsNullOrWhiteSpace(inputName.text))
        {
            if (txtError != null) txtError.text = "名字不能為空！";
            return;
        }
        StartCoroutine(ClosePanel());
    }

    private IEnumerator ClosePanel()
    {
        yield return null;
        // 輸入正確，標記完成並關閉面板
        IsConfirm = true;
        panel.SetActive(false);
    }

    // 取得輸入的名字
    public string GetInputName()
    {
        return inputName.text;
    }
}