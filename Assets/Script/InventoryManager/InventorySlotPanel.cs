using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.EventSystems; // 新增這行：處理滑鼠事件

// 在類別名稱後方加上 IPointerEnterHandler, IPointerExitHandler
public class InventorySlotPanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI Components")]
    public Image iconImage;
    public TextMeshProUGUI amountText;
    public TextMeshProUGUI nameText;
    public Button slotButton;

    [Header("Color Settings")]
    public Image backgroundImage;
    public Color normal = Color.white;
    public Color onSelect = Color.gray;

    private InventorySlot currentSlot;

    public void Setup(InventorySlot slot, Action<InventorySlotPanel> onClickCallback)
    {
        currentSlot = slot;

        if (slot.item != null)
        {
            iconImage.sprite = slot.item.icon;
            iconImage.enabled = true;
            if (nameText != null) nameText.text = slot.item.itemName;
            amountText.text = slot.quantity.ToString();
        }

        SetSelected(false);
        slotButton.onClick.RemoveAllListeners();
        slotButton.onClick.AddListener(() => onClickCallback(this));
    }

    public void SetSelected(bool isSelected)
    {
        if (backgroundImage != null)
            backgroundImage.color = isSelected ? onSelect : normal;
    }

    public InventorySlot GetSlot()
    {
        return currentSlot;
    }

    // === 新增：滑鼠進入格子時觸發 ===
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentSlot != null && currentSlot.item != null)
        {
            // 呼叫 Manager 顯示 Tooltip
            InventoryUI_Manager.Instance.ShowTooltip(currentSlot);
        }
    }

    // === 新增：滑鼠離開格子時觸發 ===
    public void OnPointerExit(PointerEventData eventData)
    {
        // 呼叫 Manager 隱藏 Tooltip
        InventoryUI_Manager.Instance.HideTooltip();
    }
}