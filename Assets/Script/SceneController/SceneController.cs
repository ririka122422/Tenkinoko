using UnityEngine;

public class SceneController : StateController<SceneType>
{
    public static SceneController Instance;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    protected override void Start() //遊戲起點
    {
        Debug.Log("遊戲啟動");
        InitializeGame();
    }

    private void InitializeGame()
    {
        SaveLoadManager.Instance.Initilize();
        SaveLoad_UIManager.Instance.Initilize();
        SettingPanelManager.Instance.Initialize();
        GalleryManager.Instance.Initilize();
        GoToStartMenu();
    }


    public void GoToStartMenu()
    {
        Debug.Log("進入標題畫面");
        ChangeState(new StartScene());
    }
    public void GoToGameScene(GameSaveData gameSaveData)
    {
        Debug.Log("進入遊戲畫面");
        ChangeState(new GameScene(gameSaveData));
    }
    public void GoToEditerScene()
    {
        Debug.Log("進入劇情預覽");
        ChangeState(new EditScene());
    }
}


public enum SceneType
{
    StartScene,
    GameScene,
    EditScene
}