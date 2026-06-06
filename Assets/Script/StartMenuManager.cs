using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// using UnityEngine.EventSystems; // 這行可以拿掉了，讓 Extension 去處理就好

#if UNITY_EDITOR
using UnityEditor;
#endif

public class StartMenuManager : MonoBehaviour
{
    public static StartMenuManager Instance;

    public GameObject RootCanvas;

    [SerializeField] Button StartGame;
    [SerializeField] Button LoadGame;
    [SerializeField] Button Extra;
    [SerializeField] Button Setting;
    [SerializeField] Button Exit;

    [Header("開發用按鈕")]
    [SerializeField] Button EditScene;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        RootCanvas.SetActive(false);
    }

    public void Initilize()
    {
        // 播放背景音樂
        AudioManager.Instance.SwichBgm("雨天戶外", true);
        AudioManager.Instance.SwitchEnvironment("Evm_Rain_OutSide");
        StartCoroutine(SceneTransitionManager.Instance.PlayTransition(SceneTransitionType.LoadingFadeOut));

        // --- 1. 先統一綁定音效 (使用擴充方法) ---
        // 這樣寫非常直觀：這些按鈕都要有聲音
        StartGame.BindAudio();
        LoadGame.BindAudio();
        Extra.BindAudio();
        Setting.BindAudio();
        Exit.BindAudio(); 
        EditScene.BindAudio();

        // --- 2. 綁定按鈕邏輯 (要做什麼事) ---
        // 記得先移除舊的監聽器，避免重複綁定 (特別是如果 Initilize 會被呼叫多次的話)
        RemoveAllListeners();

        StartGame.onClick.AddListener(OnclickStartGame);
        Setting.onClick.AddListener(OnClickSetting);
        Exit.onClick.AddListener(OnClickExit);
        LoadGame.onClick.AddListener(OnclickLoadGame);
        EditScene.onClick.AddListener(OnClickEditerScene);
        Extra.onClick.AddListener(() => GalleryManager.Instance.ShowGalleryPanel());

        RootCanvas.SetActive(true);
        ActionChacker.Instance.HidePanel();
    }

    // 為了保持 Initilize 乾淨，建議加一個清除所有按鈕邏輯的小函式
    private void RemoveAllListeners()
    {
        StartGame.onClick.RemoveAllListeners();
        LoadGame.onClick.RemoveAllListeners();
        Extra.onClick.RemoveAllListeners();
        Setting.onClick.RemoveAllListeners();
        Exit.onClick.RemoveAllListeners();
        EditScene.onClick.RemoveAllListeners();
    }

    // --- 以下為按鈕邏輯，保持不變 ---

    private void OnclickStartGame()
    {/*
        ActionChacker.Instance.ShowPanel(
            null,
            () =>
            {
                GameSaveData EmptyGameData = new GameSaveData();
                SceneController.Instance.GoToGameScene(EmptyGameData);
            },
            "開始新遊戲",
            "要從頭開始嗎?"
        );*/
        GameSaveData EmptyGameData = new GameSaveData();
        SceneController.Instance.GoToGameScene(EmptyGameData);
    }
    private void OnclickLoadGame()
    {
        SaveLoad_UIManager.Instance.ShowMode(false);
    }
    private void OnClickSetting()
    {
        SettingPanelManager.Instance.ShowSettingPanel();
    }

    private void OnClickExit()
    {
        ActionChacker.Instance.ShowPanel(
            null,
            () => StartCoroutine(QuitGame()),
            "離開遊戲",
            "確定要結束遊戲回到桌面嗎？"
        );
    }

    private IEnumerator QuitGame()
    {
        yield return SceneTransitionManager.Instance.PlayTransition(SceneTransitionType.LoadingFadein);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }



    private void OnClickEditerScene()
    {
        AudioManager.Instance.PlaySFX("Sfx_Default");
#if UNITY_EDITOR
        GameSaveData EmptyGameData = new GameSaveData();
        SceneController.Instance.GoToEditerScene();
#endif
        return;
    }
}