using System.Collections.Generic;
using System;
using UnityEngine;

// --- 資料結構 (Model) ---
[Serializable]
public class GameSaveData
{
    public int SaveSlotIndex = -1;
    public string SaveDateTime;
    public string ShortCutImageName = "BGI_Home_Sunny";

    // WeakDaysManager
    public int inGameMonth = 4;
    public int inGameDay = 28;
    public int inGameYear = 2026;
    public int RemainingDates = 0;
    public int TotalDaysPlayed = 1;

    // WeatherManager
    public string CurrentWeather = "Rainy";
    public string PreviousWeather = "Rainy";
    public int MoistureContent = 1500;

    // DialogManager
    public string LastPlayedMainStoryTitle;
    public string Description = "--";   //暫無
    public List<string> PlayedScriptTitles = new List<string>(); // [新增] 紀錄已經播放過的劇情標題'

    // TimeFlowSystem
    public int CurrentClockHour = 7;
    public string inGameCurrentDayTime = "Morning";    // 時段 (例如 晚上)

    // LocationManager


    // CrossyRoadGameController
    public bool IsInCrossyRoad = false;      // 存檔當下是否正在過馬路場景中
    public float CR_PlayerPosX = 0f;         // 玩家世界座標 X
    public float CR_PlayerPosY = 0f;         // 玩家世界座標 Y
    public float CR_PlayerPosZ = 0f;         // 玩家世界座標 Z
    public string CR_ActiveNavTargetID = ""; // 當前正在導航的目標 ID (空字串代表無導航)
    public string targetLocation = "Home";      // 要開啟的存檔

    // InventoryManager
    public List<InventorySaveData> inventoryList = new List<InventorySaveData>();

    // ShoopManager
    public List<ShopSaveData> shopRecords = new List<ShopSaveData>();

    // EventManager
    public List<string> ActiveStoryClassNames = new List<string>();

    // InteractableObjectManager
    public List<InteractableObjectSaveData> InteractableObjects = new List<InteractableObjectSaveData>();

    // MissionManager
    public string CurrentMissionHintText = "";
    public bool IsFinishCh0 = false;
    public bool IsFinishCh1 = false; 
    public List<Mission> SavedMissions = new List<Mission>();

    // Player
    public string CharactorName = "玩家";
    public int Money = 2000;
    public int MaxSP = 5;
    public int SP = 3;
    public int moveStep = 0;
    public int CP = 20;
    public int BaseHourlyWage = 250;
    public int FiredPenaltyDays = 0; // 被炒魷魚後不能上班的天數

    public int ClassCount_LoveAndLit = 0;
    public int ClassCount_Humanities = 0;
    public int ClassCount_Entrepreneurship = 0;
    public int ClassCount_FoodScience = 0;

    public string Player_CurrentLocation = "Home";
    public string Player_NextLocation = "None";
    public string Player_PreviousLocation = "Home";

    // Hina
    public int Hina_Favorability = 10;
    public int Hina_MoodStability = 10;
    public int Hina_Pressure = 10;
    public int HinaSp = 20;
    public int HinaAbilityValues = 0;

    public string Hina_CurrentLocation = "Home711";
    public string Hina_NextLocation = "None";
    public string Hina_PreviousLocation = "None";

    public string Hina_CurrentMood = "Happy";

    public string Hina_CurrentHomeState = "NotHome";
    public string Hina_PreviousHomeState = "NotHome";

    public int Hina_HCount = 0;

    public bool isWokenUpInMorning = false; // 早上是否被叫醒
    public bool willSleepNextHour = false;
    public int midnightAwakeHoursLeft = 0;  // 半夜醒來剩餘小時數
    public bool isExhaustedSleep = false; // 新增：是否因為太累而強制補眠中
    public bool hasEatenDinner = false; // 今天吃過晚餐了嗎？

    public int ashamedHoursLeft = 24; // 羞恥狀態的 Bad End 倒數
    public int canBathCd = 0; // 下次可洗澡的CD

    // Kaoru
    public int Kaoru_Favorability = 30;

    public string Kaoru_CurrentLocation = "School";
    public string Kaoru_NextLocation = "None";
    public string Kaoru_PreviousLocation = "None";

    public bool IsEmpty = true;
}
[Serializable]
public class ShopSaveData
{
    public string ItemID;
    public int BoughtCount;
}
[Serializable]
public class InventorySaveData
{
    public string ItemID;
    public int Amount;
}
[Serializable]
public class InteractableObjectSaveData
{
    public string ObjectID;             // 哪個物件 (例如 "Home_Bed")
    public List<string> EventClassNames; // 它身上掛了什麼 (例如 ["Sleep", "SleepMore"])
}
