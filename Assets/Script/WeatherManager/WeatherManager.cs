using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class WeatherManager : MonoBehaviour
{
    public static WeatherManager Instance;

    // 新增：當含水量變化時推播事件 (給 UI 更新用)
    public UnityAction<int> OnMoistureChanged;

    [Header("含水量系統")]
    public int MoistureContent = 1500;
    public int MaxMoisture = 2000;
    private int hoursUntilNextWeatherChange = 0; // 距離下次天氣改變還剩幾小時

    [Header("目前天氣")]
    public WeatherType CurrentWeather;
    public WeatherType PreviousWeather;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        // 解耦核心：監聽時間流逝事件。當 GameController 廣播時間過去了，這裡自動執行。
        if (GameController.Instance != null)
        {
            GameController.Instance.OnTimePassed += HandleTimePassed;
        }
    }

    private void OnDestroy()
    {
        // 養成好習慣，銷毀時解除安裝事件
        if (GameController.Instance != null)
        {
            GameController.Instance.OnTimePassed -= HandleTimePassed;
        }
    }

    public void InitializeWeather(GameSaveData gameSaveData)
    {
        CurrentWeather = ParseWeatherType(gameSaveData.CurrentWeather);
        PreviousWeather = ParseWeatherType(gameSaveData.PreviousWeather);
        MoistureContent = gameSaveData.MoistureContent; 

        // 初始化自然天氣變化的計時器
        ResetWeatherTimer();
    }

    // ===================================================
    // 自然天氣與含水量邏輯
    // ===================================================

    /// <summary>
    /// 處理時間流逝的事件 (使用迴圈模擬，確保跨越多小時的邏輯正確)
    /// </summary>
    private void HandleTimePassed(int passingHours, int startHour)
    {
        int oldMoisture = MoistureContent;
        for (int i = 0; i < passingHours; i++)
        {
            // 1. 每小時根據「當前天氣」增減含水量
            ApplyHourlyMoistureEffect();

            // 2. 天氣變化倒數計時減少
            hoursUntilNextWeatherChange--;

            // 3. 檢查是否該自然改變天氣了
            if (hoursUntilNextWeatherChange <= 0)
            {
                TriggerNaturalWeatherChange();
                ResetWeatherTimer(); // 重置 4~12 小時的計時器
            }
        }

        int changeMoisture = MoistureContent - oldMoisture;
        OnMoistureChanged?.Invoke(changeMoisture);
    }

    /// <summary>
    /// 每小時根據天氣計算含水量的變化
    /// </summary>
    private void ApplyHourlyMoistureEffect()
    {
        switch (CurrentWeather)
        {
            case WeatherType.Rainy:
                AddMoisture(5);
                break;
            case WeatherType.Typhoon: // 假設颱風天也算增加
                AddMoisture(15);
                break;
            case WeatherType.Sunny:
                AddMoisture(-5);
                break;
            case WeatherType.Cloudy:
                // 陰天 +0，所以不作事
                break;
        }
    }

    /// <summary>
    /// 觸發自然天氣轉變 (根據設計圖的區間邏輯)
    /// </summary>
    private void TriggerNaturalWeatherChange()
    {
        WeatherType nextWeather = CurrentWeather;

        if (MoistureContent > 1200)
        {
            nextWeather = WeatherType.Rainy;
        }
        else if (MoistureContent < 800)
        {
            nextWeather = WeatherType.Sunny;
        }
        else // 800 ~ 1200 之間
        {
            // 隨機正常天氣
            WeatherType[] randomPool = { WeatherType.Sunny, WeatherType.Cloudy, WeatherType.Rainy };
            nextWeather = randomPool[Random.Range(0, randomPool.Length)];
        }

        // 如果天氣真的有變，才改變
        if (nextWeather != CurrentWeather)
        {
            ChangeWeatherTo(nextWeather);
        }
    }

    private void ResetWeatherTimer()
    {
        // 根據含水量決定穩定度
        if (MoistureContent >= 800 && MoistureContent <= 1200)
        {
            // 正常區間：維持 2 ~ 3 天 (48~72 小時)
            // Random.Range 包含最小值，不包含最大值，所以填 48, 73
            hoursUntilNextWeatherChange = Random.Range(24, 73);
            Debug.Log($"[天氣系統] 目前處於穩定區間，下次自然變動將在 {hoursUntilNextWeatherChange} 小時後。");
        }
        else
        {
            // 極端區間（太乾或太濕）：維持 4 ~ 12 小時，強迫系統較快做出反應
            hoursUntilNextWeatherChange = Random.Range(4, 13);
            Debug.Log($"[天氣系統] 目前處於不穩定區間，下次自然變動將在 {hoursUntilNextWeatherChange} 小時後。");
        }
    }

    private void AddMoisture(int value)
    {
        MoistureContent = Mathf.Clamp(MoistureContent + value, 0, MaxMoisture);
    }

    public IEnumerator ChackWeather()
    {
        // 【結局檢查】
        if (MoistureContent >= MaxMoisture)
        {
            // 觸發淹水結局
            yield return EndingManager.Instance.TriggerEndingCoroutine(EndingType.Bad_TaipeiFlooded);
            yield break;
        }
        else if (MoistureContent <= 0)
        {
            // 觸發乾旱結局
            yield return EndingManager.Instance.TriggerEndingCoroutine(EndingType.Bad_TaipeiDried);
            yield break;
        }
    }

    // 在 WeatherManager.cs 中更新以下兩個方法

    public void ChangeWeatherTo(WeatherType newWeather)
    {
        PreviousWeather = CurrentWeather;

        // 即使新天氣與當前天氣相同（例如祈願失敗或自然判定維持原樣），
        // 我們依然更新狀態並「重置計時器」，避免計時器卡在 0
        if (newWeather != WeatherType.NoChange)
        {
            CurrentWeather = newWeather;
            Debug.Log($"=== 天氣狀態更新：{PreviousWeather} > {CurrentWeather} ===");
        }
        else
        {
            Debug.Log($"=== 天氣維持不變 ===");
        }

        // 【重要】中心化重置：確保所有途徑改變天氣後都會重新倒數
        ResetWeatherTimer();
    }

    public string GetCurentWeatherStateDiscrip()
    {
        if (MoistureContent >= 800 && MoistureContent <= 1200)
        {
            return "穩定";
        }
        else
        {
            return "不穩定！";
        }
    }

    public WeatherType ParseWeatherType(string weatherType)
    {
        WeatherType targetWeather = WeatherType.Sunny;

        if (System.Enum.TryParse(weatherType, out targetWeather))
        {
            return targetWeather;
        }
        else
        {
            Debug.LogError($"無法解析 {weatherType}");
            return targetWeather;
        }
    }
}

public enum WeatherType
{
    Sunny,
    Rainy,
    Cloudy,
    Typhoon,

    GetRandom,//隨機，也是預設玩法
    NoChange,//不變動
    Null
}
