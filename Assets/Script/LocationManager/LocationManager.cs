using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class LocationManager : MonoBehaviour
{
    public static LocationManager Instance;
    private Location ActiveLocationMap;

    //public Animator TransistionAnimator;
    //[SerializeField] TMP_Text TargetLocation;
    //public GameObject AnimatorCanvas;

    // 儲存每個地點對應的處理器
    private Dictionary<LocationType, Location> _locationEventsMap;
    public Location LE_Road;
    public Location LE_Home;
    public Location LE_School;
    public Location LE_WorkPlace;
    public Location LE_ShoppingStreet;
    public Location LE_NightMarket;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void InitializeLocations(GameSaveData gameSaveData)
    {
        // 註冊地點與對應的腳本
        _locationEventsMap = new Dictionary<LocationType, Location>
        {
            { LocationType.Road, LE_Road },
            { LocationType.Home, LE_Home },
            { LocationType.School, LE_School },
            { LocationType.WorkPlace, LE_WorkPlace },
            { LocationType.ShoppingStreet, LE_ShoppingStreet },
            { LocationType.NightMarket, LE_NightMarket },

        };
        LE_Road.Initilize();
        LE_Home.Initilize();
        LE_School.Initilize();
        LE_WorkPlace.Initilize();
        LE_ShoppingStreet.Initilize();
        LE_NightMarket.Initilize();


        GameController.Instance.OnDisplay_WeatherChange += UpdateActiveLocationMap;
        GameController.Instance.OnDisplay_DayTimeChange += UpdateActiveLocationMap;
    }
    public LocationType ParseLocationType(string locationType)
    {
        LocationType targetLocation = LocationType.None;

        if (System.Enum.TryParse(locationType, out targetLocation))
        {
            return targetLocation;
        }
        else
        {
            Debug.LogError($"無法解析 {locationType}");
            return targetLocation;
        }
    }

    public void SetActiveMapInteractable(bool Interactable)
    {
        if(ActiveLocationMap != null)
        {
            //Debug.Log($"{ActiveLocationMap} interactable > {Interactable}");
            ActiveLocationMap.SetMapInteractable(Interactable);
        }
    }

    public void UpdateActiveLocationMap()
    {
        if (ActiveLocationMap != null)
        {
            ActiveLocationMap.UpdateLocation();
        }
    }
    public IEnumerator OnEnterActiveLocationMap()
    {
        if (ActiveLocationMap != null)
        {
            yield return ActiveLocationMap.OnEnterLocation();
        }
    }

    public IEnumerator OnExitActiveLocationMap()
    {
        if (ActiveLocationMap != null)
        {
            yield return ActiveLocationMap.OnExitLocation();
        }
    }

    public IEnumerator ShowActiveLocationMap()
    {
        if (ActiveLocationMap != null)
        {
            yield return ActiveLocationMap.ShowLocationMap(); 
        }
    }

    public IEnumerator StayLocation()
    {
        yield return ActiveLocationMap.StayLocation();
    }

    public IEnumerator ColseActiveLocationMap()
    {
        if (ActiveLocationMap != null)
        {
            yield return ActiveLocationMap.CloseLocationMap();
        }
    }

    public void SwichLocation(LocationType locationType)
    {
        Location NewLocation = _locationEventsMap[locationType];
        //Debug.Log($"切換地圖{ActiveLocationMap} > {NewLocation}");
        /*
        //保險關閉舊地圖
        if (ActiveLocationMap != null)
        {
            if (ActiveLocationMap.LocationMap.activeInHierarchy)
                StartCoroutine(ExitLocationMap());
        }*/
        ActiveLocationMap = NewLocation;
    }

    /*
    public IEnumerator PlayTransistionEnter()
    {
        AnimatorCanvas.SetActive(true);
        TransistionAnimator.SetBool("Enter", true);
        yield return new WaitForSeconds(2);
    }
    public IEnumerator PlayTransistionExit()
    {
        TransistionAnimator.SetBool("Enter", false);
        yield return new WaitForSeconds(1);
        AnimatorCanvas.SetActive(false);
    }

    public void UpdateAnimationUi(string targetLocation, int PassTime)
    {
        targetLocation = GetLocationName(targetLocation);
        string costTime;
        if (PassTime <= 0) 
        { 
            costTime = ""; 
        }
        else 
        { 
            costTime = $"移動花了{PassTime}小時"; 
        }
        TargetLocation.text = $"{targetLocation}\n{costTime}" ;
    }
    */

    public Sprite GetCurrentLocationBgi()
    {
        string CurrentLocationBgiName = GetCurrentLocationBgiName();
        return ImageManager.Instance.GetCgByName(CurrentLocationBgiName);
    }

    public string GetCurrentLocationBgiName()
    {
        LocationType currentLoc = Player.Instance.CurrentLocation;
        DayTime currentTime = TimeFlowSystem.Instance.CurrentDayTime;
        WeatherType weather = WeatherManager.Instance.CurrentWeather;

        if (_locationEventsMap.ContainsKey(currentLoc))
        {
            string CurrentLocationBgiName = _locationEventsMap[currentLoc].GetBgiName(currentTime, weather);

            //Debug.Log($"現在背景：{_locationEventsMap[currentLoc]} > {CurrentLocationBgiName}");
            return CurrentLocationBgiName;
        }
        else
        {
            return "Defaul";
        }
    }
    public Location GetLocationByType(LocationType type)
    {
        return _locationEventsMap[type];
    }
    public IEnumerator DisplayLocationEnter()
    {
        LocationType currentLoc = Player.Instance.CurrentLocation;
        DayTime currentTime = TimeFlowSystem.Instance.CurrentDayTime;

        if (!_locationEventsMap.ContainsKey(currentLoc)) { yield break; }


    }
    public IEnumerator DisplayLocationExitDialog()
    {
        yield break;
    }

    public string GetLocationName(string type)
    {
        switch (type)
        {
            case "None":
                return "無";
            case "Road":
                return "道路上";
            case "Home":
                return "家裡";
            case "School":
                return "學校";
            case "WorkPlace":
                return "工作";
            case "ShoppingStreet":
                return "商店街";
            case "NightMarket":
                return "夜市";
            default:
                return "無";
        }
    }

}

public enum LocationType
{
    None,           // 無移動地點

    Road,           // 過馬路路上

    Home,           // 家裡
    School,         // 學校
    WorkPlace,      // 打工地點
    ShoppingStreet, // 商店街
    NightMarket,    // 夜市

    Home711,        //家裡附近的便利商店     
    KaoruHome,      //薰的家
}