using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// === 家的事件設定 ===
public class LE_Home : Location
{
    public static LE_Home Instance;

    public ScheduledEvent OnEnerHome;

    [Header("背景")]
    [SerializeField] Image Bgi;

    [Header("場景互動物件按鈕")]
    [SerializeField] Button Button_Bed;
    [SerializeField] Button Button_Desk;
    [SerializeField] Button Button_Table;
    [SerializeField] Button Button_Tv;
    [SerializeField] Button Button_Sofa;
    [SerializeField] Button Button_Hina;

    [SerializeField] Button Button_Door;
    //[SerializeField] Button Button_Photo; // 暫時保留
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    protected override void initilize()
    {
        InteractableObjectManager iObj_Manager = InteractableObjectManager.Instance;
        GameController gameController = GameController.Instance;

        Button_Bed.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_home_Bed)));
        Button_Desk.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_home_Desk)));
        Button_Table.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_home_Table)));
        Button_Sofa.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_home_Sofa)));
        Button_Tv.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_home_Tv)));
        Button_Door.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_home_Door)));
        Button_Hina.onClick.AddListener(() => StartCoroutine(gameController.OnInteractObj(iObj_Manager.Obj_home_Hina, CharactorName.Hina)));

        Button_Bed.BindAudio();
        Button_Desk.BindAudio();
        Button_Table.BindAudio();
        Button_Sofa.BindAudio();
        Button_Tv.BindAudio();
        Button_Door.BindAudio();
        Button_Hina.BindAudio();

    }

    public override IEnumerator OnEnterLocation()
    {
        yield return EventManager.Instance.TryExecuteStory(EventKey.ArriveHome);
    }
    public override IEnumerator OnExitLocation()
    {
        yield return EventManager.Instance.TryExecuteStory(EventKey.LeaveHome);
        if(Hina.Instance.CurrentLocation == LocationType.Home)
            if(WeatherManager.Instance.MoistureContent >= 1850)
                yield return GameController.Instance.PlayScenario("事件：提醒淹水嚴重");
            else if (WeatherManager.Instance.MoistureContent >= 1700)
                yield return GameController.Instance.PlayScenario("事件：提醒淹水普通");

        SetMapInteractable(false);
    }

    public override IEnumerator StayLocation()
    {
        yield return EventManager.Instance.TryExecuteStory(EventKey.StayHome);

        yield return Hina.Instance.ChackHinaEnding();

        if (Check.isCurrentDayTime(DayTime.Noon))
        {
            yield return TryGetOutHome();
        }
        else if (Check.isCurrentDayTime(DayTime.Night))
        {
            yield return TryOnNightGoSleep();
            yield return TryHinaGetFood();
        }
    }

    public override void UpdateLocation()
    {
        SetBgm();
        Bgi.sprite = GetBgiSprit();
        Home_Hina.Instance.UpdateHomeHinaColor();
    }

    private void SetBgm()
    {
        DayTime dayTime = TimeFlowSystem.Instance.GetCurrentDayTime();
        if(dayTime == DayTime.Morning || dayTime == DayTime.Noon || dayTime == DayTime.Afternoon)
            AudioManager.Instance.SwichBgm("霏那養成", false, 1);
        else if (dayTime == DayTime.Night || dayTime == DayTime.Midnight)
            AudioManager.Instance.SwichBgm("薰養成", false, 1);
    }
    /*
    private IEnumerator TryHinaSaveWorld()
    {
        HinaSaveWorld hinaSaveWorldEvent = new HinaSaveWorld();

        if (hinaSaveWorldEvent.CanInteractable())
        {
            yield return hinaSaveWorldEvent.EventEnter();
        }
    }*/
    private IEnumerator TryGetOutHome()
    {
        if (Check.isCurrentDayTime(DayTime.Noon))
        {
            if (Check.isDayType(DayType.SchoolDay))
            {
                yield return GameController.Instance.PlayDynamicDialog(
                    $"上學囉",
                    new DynamicDialogLine("OS", "上課要遲到了。"),
                    new DynamicDialogLine("OS", "趕緊出門吧。")
                );
                GameController.Instance.ProcessDailyEvent(new TpToSchool());
            }
            if (Check.isDayType(DayType.WorkDay))
            {
                yield return GameController.Instance.PlayDynamicDialog(
                    $"上班囉",
                    new DynamicDialogLine("OS", "打工的時間到了。"),
                    new DynamicDialogLine("OS", "趕緊出門吧。")
                );
                GameController.Instance.ProcessDailyEvent(new TpToWorkPlace());
            }
        }
    }

    private IEnumerator TryHinaGetFood()
    {
        if (Player.Instance.CurrentLocation == LocationType.Home &&
            !Hina.Instance.hasEatenDinner &&
            Hina.Instance.currentHomeState != HinaHomeState.sleep &&
            Check.isCurrentDayTime(DayTime.Night))
        {
            yield return Hina.Instance.WantEat();
        }
    }

    private IEnumerator TryOnNightGoSleep()
    {
        Sleep sleepEvent = new Sleep();
        //自動觸發睡覺事件
        //10點觸發
        if (Check.isCurrentTimeHours(22))
        {
            yield return sleepEvent.EventEnter();
        }
    }

    public void ShowOutDoorButton(bool statue)
    {
        Button_Door.gameObject.SetActive(statue);
    }
    public void ShowCookingButton(bool statue)
    {
        Button_Table.gameObject.SetActive(statue);
    }

    public override Sprite GetBgiSprit(DayTime time, WeatherType weather)
    {
        if (time == DayTime.Morning || time == DayTime.Noon || time == DayTime.Afternoon)
        {
            if (weather == WeatherType.Sunny) return ImageManager.Instance.GetCgByName("BGI_Home_Sunny");
            if (weather == WeatherType.Cloudy) return ImageManager.Instance.GetCgByName("BGI_Home_Cloud");
            if (weather == WeatherType.Rainy) return ImageManager.Instance.GetCgByName("BGI_Home_Rain");
        }
        else if (time == DayTime.Night)
        {
            if (Check.isCurrentTimeHours(23))
            {
                return ImageManager.Instance.GetCgByName("BGI_Home_Night_LightOff");
            }
            else
            {
                return ImageManager.Instance.GetCgByName("BGI_Home_Night_LightOn");
            }
        }
        else if (time == DayTime.Midnight)
        {
            return ImageManager.Instance.GetCgByName("BGI_Home_Night_LightOff");
        }
        return null;
    }
    public override string GetBgiName(DayTime time, WeatherType weather)
    {
        if (time == DayTime.Morning || time == DayTime.Noon || time == DayTime.Afternoon)
        {
            if (weather == WeatherType.Sunny) return ("BGI_Home_Sunny");
            if (weather == WeatherType.Cloudy) return ("BGI_Home_Cloud");
            if (weather == WeatherType.Rainy) return ("BGI_Home_Rain");
        }
        else if (time == DayTime.Night)
        {
            if (Check.isCurrentTimeHours(23))
            {
                return ("BGI_Home_Night_LightOff");
            }
            else
            {
                return ("BGI_Home_Night_LightOn");
            }
        }
        else if (time == DayTime.Midnight)
        {
            return ("BGI_Home_Night_LightOff");
        }
        return null;
    }

}
