using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EditScene : State<SceneType>
{
    public override SceneType StateType => SceneType.EditScene;

    protected override IEnumerator OnEnter()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene("DemoScene_Dialog");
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
        if (scene.name == "DemoScene_Dialog")
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;

            initilizeDemoScene_DialogScene();
        }
    }


    private void initilizeDemoScene_DialogScene()
    {
        GameSaveData gameSaveData = new GameSaveData();
        DemoSceneManager.Instance.Initilize(gameSaveData);
        DemoUIManager.Instance.Initilize();
    }

}