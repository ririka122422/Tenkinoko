using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using System.Collections;
using TMPro;

public class OptionPanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("�i�����O")]
    public Image Icon;
    public Button Button;
    public TMP_Text Text_EventName;
    public TMP_Text Text_EventDiscription;

    public GameObject OnSclectPanel;

    // �s�W�G�ΨӦs�� TMP �� Material Preset
    [Header("�r�����]�w")]
    public Material DefaultMaterialPreset;    // �w�]���r�����
    public Material HighlightMaterialPreset;  // ���G�ɪ��r�����

    [Header("���O���A")]
    public DailyEvent PanelDailyEvent;

    private void Start()
    {
        Button.BindAudio();
    }

    public void ResetOption()
    {
        gameObject.GetComponent<CanvasGroup>().alpha = 1f;

        PanelDailyEvent = null;

        Button.onClick.RemoveAllListeners();
        Button.image.color = Color.white;
        Text_EventName.text = " -- ";
        Text_EventDiscription.text = " -- ";

        // �٭�r����謰�w�]���A
        if (DefaultMaterialPreset != null)
        {
            Text_EventName.fontSharedMaterial = DefaultMaterialPreset;
            Text_EventDiscription.fontSharedMaterial = DefaultMaterialPreset;
        }

        OnSclectPanel.gameObject.SetActive(false);
    }

    public void SetupDailyEventInOptionPanel(DailyEvent dailyEvent, bool isCharactorCall = false)
    {
        PanelDailyEvent = dailyEvent;

        Text_EventName.text = PanelDailyEvent.EventName;
        Text_EventDiscription.text = PanelDailyEvent.EventDescription;

        Button.onClick.AddListener(OnclickButton);

        if (dailyEvent.isHighlightEvent)
        {
            // ���������G���r�����
            if (HighlightMaterialPreset != null)
            {
                Text_EventName.fontSharedMaterial = HighlightMaterialPreset;
                Text_EventDiscription.fontSharedMaterial = HighlightMaterialPreset;
            }
        }
        else
        {
            // �p�G���O���G�ƥ�A�T�O���O�w�]����]���b�^
            if (DefaultMaterialPreset != null)
            {
                Text_EventName.fontSharedMaterial = DefaultMaterialPreset;
                Text_EventDiscription.fontSharedMaterial = DefaultMaterialPreset;
            }
        }

        ChackInteractable();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        OnSclectPanel.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OnSclectPanel.gameObject.SetActive(false);
    }

    private void OnclickButton()
    {
        Button.interactable = false;
        OnSclectPanel.gameObject.SetActive(false);

        DailyEventPanel.Instance.SelectEvent(PanelDailyEvent);
    }

    public void ChackInteractable()
    {
        bool CanButtonInteractable = PanelDailyEvent.CanInteractable();
        SetInteractable(CanButtonInteractable);
    }

    public void SetInteractable(bool value)
    {
        Button.interactable = value;
        gameObject.GetComponent<CanvasGroup>().alpha = value ? 1f : 0.4f;
    }
}