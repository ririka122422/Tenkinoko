using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DailyEventPanel : MonoBehaviour
{
    public static DailyEventPanel Instance;

    [Header("References")]
    [SerializeField] List<OptionPanel> OptionPanels;

    [Header("�w�]UI Objects")]
    public GameObject SelectionPanel;
    [SerializeField] Button ClosePanel;
    [SerializeField] Image CantClosePanelMask;

    public event UnityAction OnClosePanel;
    // 子選單用：當有父協程在等待時，由此事件通知選了哪個 DailyEvent
    public event UnityAction<DailyEvent> OnEventSelected;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }


    public void Initilize()
    {
        ResetOption();
        SelectionPanel.SetActive(false);
        ClosePanel.onClick.AddListener(() => SelectEvent(new Select_Cancel()));
    }

    /// <summary>
    /// OptionPanel 點擊後呼叫此方法。
    /// 若有父協程正在監聽 OnEventSelected (子選單模式)，則通知父協程接手執行，不另開協程。
    /// 否則走一般的頂層 ProcessDailyEvent 流程。
    /// </summary>
    public void SelectEvent(DailyEvent dailyEvent)
    {
        if (OnEventSelected != null)
        {
            // 子選單模式：通知父協程選了哪個事件，再關閉面板觸發 OnClosePanel
            OnEventSelected.Invoke(dailyEvent);
            CloseEventPanel();
        }
        else
        {
            // 頂層模式：走原有的 ProcessDailyEvent 流程
            GameController.Instance.ProcessDailyEvent(dailyEvent);
        }
    }

    public class Select_Cancel : DailyEvent
    {
        public Select_Cancel() : base("��^", "", EventIcon.noIcon, EventKey.None) { }

        protected override bool canOptionShow() { return true; }
        protected override bool CanOptionInteractable() { return true; }

        protected override IEnumerator OnExecuteEffect()
        {
            // ���򳣤������������A�N�����v�ٵ����a
            yield break;
        }
    }


    public void SetupOptionPanel(List<DailyEvent> dailyEvents, bool canClosePanel = true)
    {
        ResetOption();
        List<DailyEvent> finalDisplayEvents =  GetDisplayableEvents(dailyEvents);
        List<OptionPanel> optionPanels = OptionPanels;

        for (int i = 0; i < finalDisplayEvents.Count; i++)
        {
            if (i >= optionPanels.Count) break;

            DailyEvent evt = finalDisplayEvents[i];
            OptionPanel newOptionPanel = optionPanels[i];

            newOptionPanel.gameObject.SetActive(true);
            newOptionPanel.SetupDailyEventInOptionPanel(evt);
        }

        //�j���ﶵ���B�n�A�B����^���s
        if (canClosePanel)
            CantClosePanelMask.gameObject.SetActive(false);
        else
            CantClosePanelMask.gameObject.SetActive(true);
    }

    // �L�o�޿� (�O������)
    public List<DailyEvent> GetDisplayableEvents(List<DailyEvent> rawList)
    {
        List<DailyEvent> displayList = new List<DailyEvent>();

        foreach (var evt in rawList)
        {
            if (evt.CanOptionShow())
            {
                displayList.Add(evt);
            }
        }
        return displayList;
    }


    public void CloseEventPanel()
    {
        SelectionPanel.SetActive(false);
        OnClosePanel?.Invoke();
    }

    public void ShowEventPanel()
    {
        SelectionPanel.SetActive(true);
    }

    //���éҦ��ﶵ���O
    public void ResetOption()
    {
        foreach (var Option in OptionPanels)
        {
            Option.ResetOption();
            Option.gameObject.SetActive(false);
        }
    }
}
