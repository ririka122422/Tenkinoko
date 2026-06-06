using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScene : State<SceneType>
{
    public override SceneType StateType => SceneType.StartScene;

    protected override IEnumerator OnEnter()
    {
        // 註冊場景加載完成的事件
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene("StartScene");
        yield break;
    }

    protected override IEnumerator OnExit()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        yield return SceneTransitionManager.Instance.PlayTransition(SceneTransitionType.LoadingFadein);
    }

    // 這就是等待場景切換完成後會被呼叫的函式
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "StartScene")
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;

            // 執行初始化
            initilizeStartScene();
        }
    }


    private void initilizeStartScene()
    {
        StartMenuManager.Instance.Initilize();
        Debug.Log("StartScene初始化完成！");
    }

}