using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ==========================================
// 【新增】遊戲難度 Enum 與設定包
// ==========================================
public enum CR_GameDifficulty
{
    Easy,
    Normal,
    Hard
}

[System.Serializable]
public class DifficultyConfig
{
    public CR_GameDifficulty Difficulty;

    [Header("車速倍率"), Range(0.5f, 3f)]
    public float CarSpeedMultiplier = 1f;

    [Header("道路維修出現機率 (%)"), Range(0f, 100f)]
    public float RoadblockProbability = 20f;
}

[System.Serializable]
public class EnvironmentConfig
{
    public string ConfigName;

    [Header("環境光設定")]
    public Color LightColor = Color.white;
    public float LightIntensity = 1f;

    [Header("玩法設定")]
    //public int StepsPerSP = 15;
    //public string UIDescription = "每走15格 / 1 SP";
    public bool EnableSlipMechanic = false;
    public bool EnableRainEff = false;
}

[System.Serializable]
public class CR_Route
{
    public string RouteName;
    public LocationType TargetLocation;

    [Header("路線地圖設定")]
    public GameObject RouteMapRoot;
    public Transform PlayerHomeSpawnPoint;
    public Transform TargetLocationSpawnPoint;

    public Transform PlayerHomeEnterPoint;
    public Transform TargetLocationEnterPoint;
}

public class CrossyRoadGameController : MonoBehaviour
{
    public static CrossyRoadGameController Instance;
    public GameObject GameRoot;

    private INavigableTarget currentNavTarget = null;

    [Header("難度設定")]
    public CR_GameDifficulty currentDifficulty = CR_GameDifficulty.Normal;
    public List<DifficultyConfig> DifficultySettings = new List<DifficultyConfig>();
    public DifficultyConfig CurrentDifficultyConfig { get; private set; } // 供其他腳本讀取的當前設定

    [Header("路線管理")]
    public List<CR_Route> AllRoutes = new List<CR_Route>();
    private CR_Route currentActiveRoute = null;
    public LocationType targetLocation;

    [Header("視覺特效與環境")]
    public GameObject RainVFX;
    public GameObject Water;
    public Material Water_Normal;
    public Material Water_Bad;
    public GameObject City;
    public Light SceneDirectionalLight;

    [Header("各天氣與時段的環境設定")]
    public EnvironmentConfig ConfigSunnyMorning;
    public EnvironmentConfig ConfigSunnyAfternoon;
    public EnvironmentConfig ConfigNight;
    public EnvironmentConfig ConfigCloudy;
    public EnvironmentConfig ConfigRainy;
    public EnvironmentConfig ConfigRainyNight;

    private GameSaveData tempLoadData = null;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // 初始化預設難度設定，避免沒設定時報錯
        if (DifficultySettings.Count == 0)
        {
            DifficultySettings.Add(new DifficultyConfig { Difficulty = CR_GameDifficulty.Easy, CarSpeedMultiplier = 0.8f, RoadblockProbability = 10f });
            DifficultySettings.Add(new DifficultyConfig { Difficulty = CR_GameDifficulty.Normal, CarSpeedMultiplier = 1.0f, RoadblockProbability = 30f });
            DifficultySettings.Add(new DifficultyConfig { Difficulty = CR_GameDifficulty.Hard, CarSpeedMultiplier = 1.5f, RoadblockProbability = 60f });
        }
    }

    public void Initilize(GameSaveData gameSaveData)
    {
        tempLoadData = gameSaveData;
        targetLocation = ParseLocationType(gameSaveData.targetLocation);
        GameRoot.SetActive(false);
    }

    public LocationType ParseLocationType(string locationType)
    {
        if (System.Enum.TryParse(locationType, out LocationType parsedLocation))
            return parsedLocation;

        Debug.LogError($"無法解析 {locationType}");
        return LocationType.None;
    }

    // 【修改】加入難度參數 (預設為 Normal，你可以在呼叫此方法時傳入指定的難度)
    public EnvironmentConfig StartGame(WeatherType weatherType, int currentHour, CR_GameDifficulty difficulty)
    {
        GameRoot.SetActive(true);
        currentDifficulty = difficulty;

        // 1. 套用難度設定
        ApplyDifficultyConfig(difficulty);

        // 2. 取得對應環境設定並套用
        EnvironmentConfig activeConfig = GetEnvironmentConfig(weatherType, currentHour);
        ApplyEnvironmentMode(activeConfig);

        // 3. 載入指定的專屬路線
        LoadRoute(targetLocation);

        // 4. 初始化該路線上的路障 (必須在載入路線後執行)
        SetupRoadblocks();

        // 5. 讀檔恢復邏輯
        if (tempLoadData != null && tempLoadData.IsInCrossyRoad)
        {
            Vector3 savedPos = new Vector3(tempLoadData.CR_PlayerPosX, tempLoadData.CR_PlayerPosY, tempLoadData.CR_PlayerPosZ);
            CR_PlayerController.Instance.SetPosistion(savedPos);
            tempLoadData.IsInCrossyRoad = false;
        }

        return activeConfig;
    }

    public void SetTargetLocationMap(LocationType targetLocation)
    {
        this.targetLocation = targetLocation;
    }

    private void ApplyDifficultyConfig(CR_GameDifficulty difficulty)
    {
        CurrentDifficultyConfig = DifficultySettings.Find(x => x.Difficulty == difficulty);

        // 如果找不到對應的設定檔，就給一個預設的防呆設定
        if (CurrentDifficultyConfig == null)
        {
            CurrentDifficultyConfig = new DifficultyConfig();
            Debug.LogWarning($"找不到 {difficulty} 的難度設定，已套用預設值。");
        }
    }

    private void SetupRoadblocks()
    {
        if (currentActiveRoute == null || currentActiveRoute.RouteMapRoot == null) return;

        float probability = CurrentDifficultyConfig.RoadblockProbability;

        // 尋找當前路線底下所有的路障並初始化
        CR_Roadblock[] roadblocks = currentActiveRoute.RouteMapRoot.GetComponentsInChildren<CR_Roadblock>(true);
        foreach (var block in roadblocks)
        {
            block.Setup(probability);
        }
    }

    private void LoadRoute(LocationType targetLocation)
    {
        currentActiveRoute = null;

        foreach (var route in AllRoutes)
        {
            if (route.RouteMapRoot != null)
                route.RouteMapRoot.SetActive(false);
        }

        foreach (var route in AllRoutes)
        {
            if (route.TargetLocation == targetLocation)
            {
                currentActiveRoute = route;
                break;
            }
        }

        if (currentActiveRoute != null)
        {
            currentActiveRoute.RouteMapRoot.SetActive(true);

            if (Player.Instance.PreviousLocation == LocationType.Home)
            {
                CR_PlayerController.Instance.SetPosistion(currentActiveRoute.PlayerHomeSpawnPoint);
                CR_PlayerController.Instance.SetArrowTarget(currentActiveRoute.TargetLocationEnterPoint);
                currentActiveRoute.TargetLocationSpawnPoint.gameObject.SetActive(true);
            }
            else
            {
                CR_PlayerController.Instance.SetPosistion(currentActiveRoute.TargetLocationSpawnPoint);
                CR_PlayerController.Instance.SetArrowTarget(currentActiveRoute.PlayerHomeEnterPoint);
                currentActiveRoute.TargetLocationSpawnPoint.gameObject.SetActive(false);
            }
        }
        else
        {
            Debug.LogError($"找不到通往 {targetLocation} 的路線設定！");
        }
    }

    public string GetCurrentNavTargetID()
    {
        if (currentActiveRoute != null)
            return currentActiveRoute.TargetLocation.ToString();
        return "";
    }

    public void ActivePlayer()
    {
        CR_PlayerController.Instance.Active();
    }

    private EnvironmentConfig GetEnvironmentConfig(WeatherType weatherType, int currentHour)
    {
        DayTime currentDayTime = TimeFlowSystem.Instance.GetCurrentDayTime();

        if (weatherType == WeatherType.Rainy)
            return (currentDayTime == DayTime.Night || currentDayTime == DayTime.Midnight) ? ConfigRainyNight : ConfigRainy;

        if (weatherType == WeatherType.Cloudy)
            return (currentDayTime == DayTime.Night || currentDayTime == DayTime.Midnight) ? ConfigNight : ConfigCloudy;

        if (weatherType == WeatherType.Sunny)
        {
            if (currentDayTime == DayTime.Night || currentDayTime == DayTime.Midnight) return ConfigNight;
            if (currentDayTime == DayTime.Morning || currentDayTime == DayTime.Noon) return ConfigSunnyMorning;
            if (currentDayTime == DayTime.Afternoon) return ConfigSunnyAfternoon;
        }
        return ConfigSunnyMorning;
    }

    private void ApplyEnvironmentMode(EnvironmentConfig config)
    {
        if (SceneDirectionalLight != null)
        {
            SceneDirectionalLight.color = config.LightColor;
            SceneDirectionalLight.intensity = config.LightIntensity;
        }

        //CR_PlayerController.Instance.SetWeatherEffect(config.StepsPerSP, config.EnableSlipMechanic);
        RainVFX.SetActive(config.EnableRainEff);

        int waterValue = WeatherManager.Instance.MoistureContent;
        if (waterValue < 1700)
        {
            Water.SetActive(false);
            City.transform.localPosition = new Vector3(0, 0, 0);
        }
        else if (waterValue >= 1700 && waterValue < 1850)
        {
            Water.SetActive(true);
            Water.GetComponent<MeshRenderer>().material = Water_Normal;
            City.transform.localPosition = new Vector3(0, 0, 0);
        }
        else if (waterValue >= 1850)
        {
            Water.SetActive(true);
            Water.GetComponent<MeshRenderer>().material = Water_Bad;
            City.transform.localPosition = new Vector3(0, -1.5f, 0);
        }
    }

    public void EnterLocation(LocationType targetLocation)
    {
        StartCoroutine(StartEnterLocation(targetLocation));
    }

    public void SetArrowTarget(INavigableTarget newTarget)
    {
        ClearArrowTarget();
        if (newTarget == null) return;

        currentNavTarget = newTarget;
        currentNavTarget.ShowLocationHintArrow();
        CR_PlayerController.Instance.SetArrowTarget(currentNavTarget.GetTargetTransform());
    }

    public void ClearArrowTarget()
    {
        if (currentNavTarget != null)
        {
            currentNavTarget.HideLocationHintArrow();
            currentNavTarget = null;
        }

        if (CR_PlayerController.Instance != null)
        {
            CR_PlayerController.Instance.SetArrowTarget(null);
        }
    }
    // 【新增】回到當前路線的起點（不回家，只是重新過馬路）
    public void RestartRoute(float delay = 1.5f)
    {
        StartCoroutine(WaitAndRestart(delay));
    }

    private IEnumerator WaitAndRestart(float delay)
    {
        yield return new WaitForSeconds(delay);

        // 根據玩家原本從哪裡過來的，決定放回哪個起點
        if (currentActiveRoute != null)
        {
            if (Player.Instance.PreviousLocation == LocationType.Home)
            {
                CR_PlayerController.Instance.SetPosistion(currentActiveRoute.PlayerHomeSpawnPoint);
                currentActiveRoute.TargetLocationEnterPoint.gameObject.SetActive(true);
            }
            else
            {
                CR_PlayerController.Instance.SetPosistion(currentActiveRoute.TargetLocationSpawnPoint);
                currentActiveRoute.TargetLocationEnterPoint.gameObject.SetActive(false);
            }

            // 重新啟動玩家（重置無敵、僵直等狀態）
            CR_PlayerController.Instance.Active();
            // 重新顯示導航箭頭
            SetArrowTarget(currentNavTarget);
        }
    }

    // 【修改】專門處理死亡結局的返回家裡
    public void DeathAndReturnHome(string deathMessage, float delay = 2f)
    {
        StartCoroutine(WaitDeathAndReturnHome(deathMessage, delay));
    }

    private IEnumerator WaitDeathAndReturnHome(string deathMessage, float delay)
    {
        yield return new WaitForSeconds(delay);

        // 1. 執行原本的回家邏輯
        yield return FinishGame();
        yield return GameController.Instance.SwichLocation(name ,LocationType.Home);

        // 2. 【新增】呼叫劇本系統顯示被撞動態劇本
        // 這裡假設你有一個 DialogManager 或類似系統可以傳入文字或觸發 ID
        // DialogManager.Instance.ShowDirectDialog($"（感覺身體一陣劇痛...）\n剛剛好像{deathMessage}了...");
    }
    public void FailGameAndReturnHome(float delay = 1.5f)
    {
        StartCoroutine(WaitAndReturnHome(delay));
    }

    private IEnumerator WaitAndReturnHome(float delay)
    {
        yield return new WaitForSeconds(delay);
        StartCoroutine(StartEnterLocation(LocationType.Home));
    }

    public IEnumerator StartEnterLocation(LocationType targetLocation)
    {
        yield return FinishGame();
        yield return GameController.Instance.SwichLocation(name, targetLocation);
    }

    public IEnumerator FinishGame()
    {
        CR_PlayerController.Instance.EndGame();
        GameRoot.SetActive(false);
        yield return null;
    }

    public Transform GetPlayerTransform()
    {
        if (CR_PlayerController.Instance != null) return CR_PlayerController.Instance.transform;
        return null;
    }
}