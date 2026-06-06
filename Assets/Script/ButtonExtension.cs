using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static class ButtonExtension
{
    public static void BindAudio(this Button btn, string Hover = "Sfx_Hover", string Click = "Sfx_Click")
    {
        if (btn == null) return;

        // 1. 綁定點擊音效
        btn.onClick.AddListener(() =>
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(Click);
        });

        // 2. 綁定 Hover 音效 (動態加 EventTrigger)
        EventTrigger trigger = btn.gameObject.GetComponent<EventTrigger>();
        if (trigger == null) trigger = btn.gameObject.AddComponent<EventTrigger>();

        // 檢查是否已經綁定過同樣的事件 (避免重複綁定導致聲音重疊)
        // 簡單做法：假設 BindAudio 每次都會在 RemoveAllListeners 後呼叫，或者只呼叫一次

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerEnter;
        entry.callback.AddListener((data) =>
        {
            if (btn.interactable && AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(Hover);
        });
        trigger.triggers.Add(entry);
    }
}