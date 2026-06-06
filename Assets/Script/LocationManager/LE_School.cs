using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// === 學校 ===
public class LE_School : Location
{
    private string sunnyBgiName = "BGI_Class";
    private string cloudBgiName = "BGI_Class_Cloud";
    private string RainBgiName = "BGI_Class_Rain";

    private string NightBgiName = "BGI_Class_Night";    //無素材

    [Header("背景")]
    [SerializeField] Image Bgi;

    [Header("場景互動物件按鈕")]
    [SerializeField] Button Button_Kaoru;
    [SerializeField] Button Button_Door;
    [SerializeField] Button Button_Bento;
    [SerializeField] Button Button_PencilCase;

    protected override void initilize()
    {
        InteractableObjectManager iObj_Manager = InteractableObjectManager.Instance;
        GameController gameController = GameController.Instance;

        Button_Kaoru.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_School_Kaoru)));
        Button_Door.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_School_Door)));
        Button_Bento.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_School_Bento)));
        Button_PencilCase.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_School_PencilCase)));

        Button_Kaoru.BindAudio();
        Button_Door.BindAudio();
        Button_Bento.BindAudio();
        Button_PencilCase.BindAudio();

        GameController.Instance.OnDisplay_WeatherChange += UpdateBgi;
        GameController.Instance.OnDisplay_DayTimeChange += UpdateBgi;
    }


    public override IEnumerator OnEnterLocation()
    {
        yield return EventManager.Instance.TryExecuteStory(EventKey.ArriveSchool);
        if (Check.isCurrentDayTime(DayTime.Morning))
        {
            yield return GameController.Instance.PlayDynamicDialog(
                    $"提早到學校",
                new DynamicDialogLine("OS", "似乎還沒有要上課......"),
                new DynamicDialogLine("OS", "要做什麼好呢?")
            );
        }
    }
    public override IEnumerator OnExitLocation()
    {
        yield return EventManager.Instance.TryExecuteStory(EventKey.LeaveSchool);
        SetMapInteractable(false);
    }

    public override IEnumerator StayLocation()
    {
        UpdateLocation();
        yield return EventManager.Instance.TryExecuteStory(EventKey.StaySchool);

    }

    public override void UpdateLocation()
    {
        SetBgm();
        ChackKaoruLocation();
        Bgi.sprite = GetBgiSprit();
    }
    private void SetBgm()
    {
        DayTime dayTime = TimeFlowSystem.Instance.GetCurrentDayTime();
        if (dayTime == DayTime.Morning || dayTime == DayTime.Noon || dayTime == DayTime.Afternoon)
            AudioManager.Instance.SwichBgm("學校白天", false, 1);
        else if (dayTime == DayTime.Night || dayTime == DayTime.Midnight)
            AudioManager.Instance.SwichBgm("學校白天", false, 1);

    }
    private void UpdateBgi()
    {
        Bgi.sprite = GetBgiSprit();
    }

    private void ChackKaoruLocation()
    {
        //薰的圖片要不要顯示
        //沒有新的話要不要顯示對話
        //薰今天沒來啊......
    }

    public string GetLocationEnterDialogInfo(DayTime time)
    {
        if (WeatherManager.Instance.CurrentWeather != WeatherType.Rainy)
        {
            return "上學/晴";
        }
        else
        {
            return "上學/雨/無薰";
        }
    }


    public override Sprite GetBgiSprit(DayTime time, WeatherType weather)
    {
        if (time == DayTime.Night || time == DayTime.Midnight)
        {
            return ImageManager.Instance.GetCgByName(NightBgiName);
        }

        switch (weather)
        {
            case WeatherType.Sunny: return ImageManager.Instance.GetCgByName(sunnyBgiName);
            case WeatherType.Cloudy: return ImageManager.Instance.GetCgByName(cloudBgiName);
            case WeatherType.Rainy: return ImageManager.Instance.GetCgByName(RainBgiName);
            default: return ImageManager.Instance.GetCgByName(sunnyBgiName);
        }
    }
    public override string GetBgiName(DayTime time, WeatherType weather)
    {
        if(time == DayTime.Night || time == DayTime.Midnight)
        {
            return NightBgiName;
        }

        switch (weather)
        {
            case WeatherType.Sunny: return (sunnyBgiName);
            case WeatherType.Cloudy: return (cloudBgiName);
            case WeatherType.Rainy: return (RainBgiName);
            default: return (sunnyBgiName);
        }
    }
}
