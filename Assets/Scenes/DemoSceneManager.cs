using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Reflection; // 用於自動搜尋

public class DemoSceneManager : MonoBehaviour
{
    public static DemoSceneManager Instance;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    [Header("玩家名字")]
    public string PlayerName = "玩家";

    public void Initilize(GameSaveData gameSaveData)
    {
        gameSaveData.Player_CurrentLocation = PlayerName;
        DialogManager.Instance.Initilize(gameSaveData);
    }
}