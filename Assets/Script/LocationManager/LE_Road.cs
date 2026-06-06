using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LE_Road : Location
{
    public Image MapPanel;
    //public Image PlayerIcon;

    [Header("UI 顯示")]
    public TMP_Text SPInfoText; // 【新增】顯示天氣消耗說明的 Text 元素

    /*
    public Button Button_ShowMap;
    public Button Button_HideMap;
    [Header("地圖座標映射設定")]
    public Transform worldTopLeft;
    public Transform worldBottomRight;
    
    [Header("導航設定")]
    public Button SetArrowHomeButton;
    public Button SetArrowSchoolButton;
    public Button SetArrowWorkPlaceButton;
    public Button SetArrowClear;*/

    protected override void initilize()
    {
        /*
        SetArrowHomeButton.onClick.RemoveAllListeners();
        SetArrowSchoolButton.onClick.RemoveAllListeners();
        SetArrowWorkPlaceButton.onClick.RemoveAllListeners();
        SetArrowClear.onClick.RemoveAllListeners();
        Button_ShowMap.onClick.RemoveAllListeners();
        Button_HideMap.onClick.RemoveAllListeners();

        SetArrowClear.BindAudio();
        SetArrowHomeButton.BindAudio();
        SetArrowSchoolButton.BindAudio();
        SetArrowWorkPlaceButton.BindAudio();
        Button_ShowMap.BindAudio();
        Button_HideMap.BindAudio();
        CrossyRoadGameController crGameController = CrossyRoadGameController.Instance;

        // 【修改】將具體的地點傳入控制器
        SetArrowClear.onClick.AddListener(() => crGameController.ClearArrowTarget());
        //SetArrowHomeButton.onClick.AddListener(() => crGameController.SetArrowTarget(crGameController.Home));
        //SetArrowSchoolButton.onClick.AddListener(() => crGameController.SetArrowTarget(crGameController.School));
        //SetArrowWorkPlaceButton.onClick.AddListener(() => crGameController.SetArrowTarget(crGameController.WorkPlace));

        //Button_ShowMap.onClick.AddListener(ShowMap);
        Button_HideMap.onClick.AddListener(HideMap);
        */
    }

    public override IEnumerator OnEnterLocation()
    {
        //HideMap();
        WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

        // 取得現在時間 (小時)，用來判斷是上午還是下午
        int currentHour = TimeFlowSystem.Instance.CurrentClockHour;

        // 啟動遊戲並取得當下的環境設定檔
        EnvironmentConfig activeConfig = CrossyRoadGameController.Instance.StartGame(currentWeather, currentHour, CR_GameDifficulty.Easy);

        // 更新此地點 UI 的說明文字
        if (SPInfoText != null)
        {
            //SPInfoText.text = activeConfig.UIDescription;
        }
        yield return EventManager.Instance.TryExecuteStory(EventKey.AtOutDoor);
        CrossyRoadGameController.Instance.ActivePlayer();
    }

    public override IEnumerator OnExitLocation()
    {
        //HideMap();
        yield return EventManager.Instance.TryExecuteStory(EventKey.AtInDoor);
    }


    public override void UpdateLocation()
    {
        SetBgm();
    }

    private void SetBgm()
    {
        DayTime dayTime = TimeFlowSystem.Instance.GetCurrentDayTime();
        if (dayTime == DayTime.Morning || dayTime == DayTime.Noon || dayTime == DayTime.Afternoon)
            AudioManager.Instance.SwichBgm("晴天出遊", false, 1);
        else if (dayTime == DayTime.Night || dayTime == DayTime.Midnight)
            AudioManager.Instance.SwichBgm("晴天出遊", false, 1);


        if (WeatherManager.Instance.CurrentWeather == WeatherType.Rainy || WeatherManager.Instance.CurrentWeather == WeatherType.Typhoon)
            AudioManager.Instance.SwitchEnvironment("Evm_Rain_OutSide");
        else
            AudioManager.Instance.PauseEnvironment();
    }

    public override Sprite GetBgiSprit(DayTime time, WeatherType weather)
    {
        return ImageManager.Instance.GetCgByName("BGI_SchoolRoad");
    }
    public override string GetBgiName(DayTime time, WeatherType weather)
    {
        return "BGI_SchoolRoad";
    }
    /*
    public void ShowMap()
    {
        SetUpMap();
        MapPanel.gameObject.SetActive(true);
    }
    
    public void HideMap()
    {
        if (MapPanel != null)
        {
            MapPanel.gameObject.SetActive(false);
        }
    }
    */

    private void Update()
    {
        /*
        if (MapPanel != null && MapPanel.gameObject.activeSelf)
        {
            SetUpMap();
        }*/
    }
    /*
    private void SetUpMap()
    {
        Transform playerTrans = CrossyRoadGameController.Instance.GetPlayerTransform();

        if (playerTrans == null || worldTopLeft == null || worldBottomRight == null || PlayerIcon == null)
        {
            return;
        }

        Vector3 playerPos = playerTrans.position;

        float mapWidth = worldBottomRight.position.x - worldTopLeft.position.x;
        float percentX = (playerPos.x - worldTopLeft.position.x) / mapWidth;

        float mapHeight = worldTopLeft.position.z - worldBottomRight.position.z;
        float percentY = (playerPos.z - worldBottomRight.position.z) / mapHeight;

        percentX = Mathf.Clamp01(percentX);
        percentY = Mathf.Clamp01(percentY);

        RectTransform iconRect = PlayerIcon.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(percentX, percentY);
        iconRect.anchorMax = new Vector2(percentX, percentY);
        iconRect.anchoredPosition = Vector2.zero;
    }*/
}