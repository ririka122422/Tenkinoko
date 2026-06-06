using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // 1. 記得引用這行

public class GameScene : State<SceneType>
{
    public override SceneType StateType => SceneType.GameScene;
    private GameSaveData CurrentGameData;

    public GameScene(GameSaveData gameSaveData)
    {
        CurrentGameData = gameSaveData;
    }

    protected override IEnumerator OnEnter()
    {
        // 註冊場景加載完成的事件
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene("GameScene");

        // 切音樂
        yield break;
    }

    protected override IEnumerator OnExit()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        yield return SceneTransitionManager.Instance.PlayTransition(SceneTransitionType.LoadingFadein);
        yield break;
    }

    // 這就是等待場景切換完成後會被呼叫的函式
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "GameScene")
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;

            // 執行初始化
            initilizeGameScene(CurrentGameData);
        }
    }

    private void initilizeGameScene(GameSaveData gameSaveData)
    {
        Debug.Log(new string('=', 20));
        Debug.Log("正在初始化 GameScene...");

        SaveLoad_UIManager.Instance.ClosePanel();

        WeakDaysManager.Instance.InitializeDate(gameSaveData);
        WeatherManager.Instance.InitializeWeather(gameSaveData);
        DialogManager.Instance.Initilize(gameSaveData);
        ShopManager.Instance.initilize(gameSaveData);
        InventoryManager.Instance.Initilize(gameSaveData);
        InteractableObjectManager.Instance.Initilize(gameSaveData);
        LocationManager.Instance.InitializeLocations(gameSaveData);

        PlayerNameSetter.Instance.Initialize();
        Hint.Instance.initialize();
        DailyEventPanel.Instance.Initilize();
        HomePageUIManagr.Instance.UpdatePlayerParameterUI();
        CallenderPanelManager.Instance.Initilize();
        MissionManager.Instance.Initilize(gameSaveData);
        TimeFlowSystem.Instance.Initilize(gameSaveData);
        EventManager.Instance.Initilize(gameSaveData);
        PhoneController.Instance.Initilize();
        CrossyRoadGameController.Instance.Initilize(gameSaveData);
        CharacterManager.Instance.InitializeAllCharacters(gameSaveData);


        Debug.Log("GameScene 初始化完成！");
        Debug.Log(new string('=', 20));
        Debug.Log("開始遊戲");
        GameController.Instance.StartGame(gameSaveData);
    }
}