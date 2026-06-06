using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


// === 打工場所 ===
public class LE_WorkPlace : Location
{
    string SunnyBgi_Name = "BGI_WorkPlace";

    [Header("背景")]
    [SerializeField] Image Bgi;

    [Header("場景互動物件按鈕")]
    [SerializeField] Button Button_Table;

    private List<DailyEvent> WorkPlaceOptions = new List<DailyEvent>
    {
        new WorkNap(),

        new WorkSlacking(),
        new WorkNormal(),
        new WorkHard(),
        new WorkOvertime(),

        new WorkLate(),

        new LeaveWorkPlace()
    };
    protected override void initilize()
    {
        Button_Table.onClick.AddListener(() => ShowEventOptions(WorkPlaceOptions));
    }

    private void ShowEventOptions(List<DailyEvent> options)
    {
        GameController.Instance.ShowDailyEventSelectPanel(name, options);
    }
    public override IEnumerator OnEnterLocation()
    {
        SetBgm();
        yield return EventManager.Instance.TryExecuteStory(EventKey.ArriveWorkPlace);
        yield return GameController.Instance.PlayScenario("事件：進入打工");
        ShowEventOptions(WorkPlaceOptions);
    }
    public override IEnumerator OnExitLocation()
    {
        yield break;
    }
    public override IEnumerator StayLocation()
    {
        yield return EventManager.Instance.TryExecuteStory(EventKey.StayWorkPlace);
    }

    public override void UpdateLocation()
    {
        SetBgm();
        Bgi.sprite = GetBgiSprit();
    }

    private void SetBgm()
    {
        DayTime dayTime = TimeFlowSystem.Instance.GetCurrentDayTime();
        if (dayTime == DayTime.Morning || dayTime == DayTime.Noon || dayTime == DayTime.Afternoon)
            AudioManager.Instance.SwichBgm("打工", false, 1);
        else if (dayTime == DayTime.Night || dayTime == DayTime.Midnight)
            AudioManager.Instance.SwichBgm("打工", false, 1);

    }

    public override Sprite GetBgiSprit(DayTime time, WeatherType weather)
    {
        return ImageManager.Instance.DialogImageSO.GetCgByName(SunnyBgi_Name); // 注意這裡你的變數是 DialogImageSO 還是 ImageManager 直接提供，請確認引用
    }
    public override string GetBgiName(DayTime time, WeatherType weather)
    {
        return (SunnyBgi_Name); // 注意這裡你的變數是 DialogImageSO 還是 ImageManager 直接提供，請確認引用
    }
}