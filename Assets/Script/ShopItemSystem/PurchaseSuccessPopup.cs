using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PurchaseSuccessPopup : MonoBehaviour
{
    public static PurchaseSuccessPopup Instance;

    [Header("UI Components")]
    public GameObject panelRoot;      // 整個彈窗的父物件
    public TextMeshProUGUI messageText; // 顯示 " "
    public Button okButton;           // OK 按鈕
    public Image itemIcon;            // (選用) 顯示買到的東西圖片

    private bool isConfirmed = false; // 用來判斷玩家是否按了按鈕

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        initilize();
    }

    public void initilize()
    {
        panelRoot.SetActive(false);
        okButton.onClick.AddListener(() => isConfirmed = true);
    }

    // 這就是你要的 IEnumerator 動畫與邏輯
    public IEnumerator ShowPurchaseSuccess(string itemName, int quantity, Sprite icon)
    {
        // 1. 初始化資料
        isConfirmed = false;
        messageText.text = $"成功購買\n<color=yellow>{itemName}</color> x {quantity}";
        if (itemIcon != null) itemIcon.sprite = icon;

        panelRoot.SetActive(true);
        panelRoot.transform.localScale = Vector3.zero; // 先縮到最小準備做動畫

        // 2. 播放彈出動畫 (簡單的 Scale 放大效果)
        float timer = 0f;
        float duration = 0.2f; // 動畫時間 0.3 秒
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            // 使用 EaseOutBack 效果讓視窗有點彈性
            float scale = Mathf.Lerp(0, 1, t);
            panelRoot.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        panelRoot.transform.localScale = Vector3.one;

        // 3. 等待玩家點擊 OK 按鈕 (卡住程式流程直到點擊)
        yield return new WaitUntil(() => isConfirmed);

        // 4. 關閉視窗
        panelRoot.SetActive(false);
    }
}