using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.Collections;

public class SystemCommandProcesser : MonoBehaviour
{
    [Header("UI 元件")]
    public GameObject commandPanel;
    public Button openButton;
    public Button closeButton;
    public TMP_InputField commandInputField;
    public Button sendButton;

    private void Start()
    {
        openButton.onClick.AddListener(OpenPanel);
        closeButton.onClick.AddListener(ClosePanel);
        sendButton.onClick.AddListener(OnSendButtonClicked);
        commandInputField.onSubmit.AddListener(OnInputSubmit);

        commandPanel.SetActive(false);
    }

    private void OpenPanel()
    {
        commandPanel.SetActive(true);
        commandInputField.text = "";
        commandInputField.ActivateInputField();
    }

    private void ClosePanel()
    {
        commandPanel.SetActive(false);
    }

    private void OnSendButtonClicked()
    {
        ProcessCommand(commandInputField.text);
    }

    private void OnInputSubmit(string input)
    {
        ProcessCommand(input);
        commandInputField.ActivateInputField();
    }

    // ===================================================
    // 指令解析控制
    // ===================================================
    private void ProcessCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return;

        // 以空格切分輸入字串，例如 "PH 2" 會變為 ["PH", "2"]
        string[] args = input.Trim().Split(' ');

        string command = args[0].ToUpper();

        switch (command)
        {
            // --- 系統指令 ---
            case "SM":
            case "SAFEMODE":
                ExecuteSafeMode(args);
                break;

            // --- 時間與天氣指令 ---
            case "PH":
                ExecutePassingHour(args);
                break;
            case "PTT":
                ExecutePassToTime(args);
                break;
            case "CW":
                ExecuteChangeWeather(args);
                break;

            // --- 玩家數值指令 ---
            case "ADDMONEY":
            case "AM": // 縮寫 AM (Add Money)
                ExecutePlayerStat(args, "Money");
                break;
            case "ADDSP":
            case "ASP":
                ExecutePlayerStat(args, "SP");
                break;
            case "ADDCP":
            case "ACP":
                ExecutePlayerStat(args, "CP");
                break;

            // --- 霏那數值指令 ---
            case "HFAV": // 霏那好感度 (Hina Favorability)
                ExecuteHinaStat(args, "Favorability");
                break;
            case "HPRE": // 霏那壓力 (Hina Pressure)
                ExecuteHinaStat(args, "Pressure");
                break;
            case "HSP":  // 霏那精力
                ExecuteHinaStat(args, "SP");
                break;
            case "HABI": // 霏那能力值 (Hina Ability Values)
                ExecuteHinaStat(args, "Ability");
                break;

            // --- 薰子數值指令 ---
            case "KFAV": // 薰子好感度 (Kaoru Favorability)
                ExecuteKaoruStat(args, "Favorability");
                break;

            default:
                Debug.LogWarning($"[DebugUI] 未知指令: {command}");
                break;
        }

        commandInputField.text = "";
    }

    // ===================================================
    // 各指令之執行邏輯
    // ===================================================

    // --- 新增：提供安全模式的開關方法 ---
    private void ExecuteSafeMode(string[] args)
    {
        if (args.Length > 1 && int.TryParse(args[1], out int mode))
        {
            // 輸入 1 代表開啟 (true)，0 代表關閉 (false)
            bool isSafe = mode == 1;
            GameController.Instance.SetSaveMode(isSafe);
            Debug.Log($"[DebugUI] 執行 SafeMode: 設定為 {(isSafe ? "開啟" : "關閉")}");
        }
        else
        {
            Debug.LogWarning("[DebugUI] 格式錯誤！範例: SM 1 (開啟) 或 SM 0 (關閉)");
        }
    }

    private void ExecutePassingHour(string[] args)
    {
        if (args.Length > 1 && int.TryParse(args[1], out int hours))
        {
            Debug.Log($"[DebugUI] 執行 PassingHour: 經過 {hours} 小時");
            StartCoroutine(GameController.Instance.PassingHour(hours, true, "PH時間魔法"));
        }
        else Debug.LogWarning("[DebugUI] 格式錯誤！範例: PH 2");
    }

    private void ExecutePassToTime(string[] args)
    {
        if (args.Length > 1 && int.TryParse(args[1], out int targetHour))
        {
            Debug.Log($"[DebugUI] 執行 PassToTime: 前往 {targetHour} 點");
            StartCoroutine(GameController.Instance.PassToTime(targetHour, true, "PTT時間魔法"));
        }
        else Debug.LogWarning("[DebugUI] 格式錯誤！範例: PTT 22");
    }

    private void ExecuteChangeWeather(string[] args)
    {
        if (args.Length > 1 && int.TryParse(args[1], out int weatherCode))
        {
            // 以下假設 WeatherType Enum 包含 Sunny, Cloudy, Rainy
            // 如果 Enum 名稱不同，請修改對應的 case
            WeatherType targetWeather = WeatherType.Sunny;

            switch (weatherCode)
            {
                case 1: targetWeather = WeatherType.Sunny; break;
                case 2: targetWeather = WeatherType.Cloudy; break;
                case 3: targetWeather = WeatherType.Rainy; break;
                default:
                    Debug.LogWarning("[DebugUI] 天氣代碼錯誤：1=晴天, 2=多雲, 3=雨天");
                    return;
            }

            Debug.Log($"[DebugUI] 執行 ChangeWeatherTo: {targetWeather}");
            StartCoroutine(GameController.Instance.ChangeWeatherTo(targetWeather));
        }
        else Debug.LogWarning("[DebugUI] 格式錯誤！範例: CW 2");
    }

    private void ExecutePlayerStat(string[] args, string statType)
    {
        if (args.Length > 1 && int.TryParse(args[1], out int value))
        {
            if (Player.Instance == null) { Debug.LogError("找不到 Player.Instance"); return; }

            switch (statType)
            {
                case "Money": Player.Instance.addMoney(value); break;
                case "SP": Player.Instance.add_SP(value); break;
                case "CP": Player.Instance.add_CP(value); break;
            }
            Debug.Log($"[DebugUI] 玩家 {statType} 增加/減少了 {value}");
        }
        else Debug.LogWarning($"[DebugUI] 格式錯誤！範例: {args[0]} 1000");
    }

    private void ExecuteHinaStat(string[] args, string statType)
    {
        if (args.Length > 1 && int.TryParse(args[1], out int value))
        {
            if (Hina.Instance == null) { Debug.LogError("找不到 Hina.Instance"); return; }

            switch (statType)
            {
                case "Favorability": Hina.Instance.addHinaFavorability(value, true); break;
                case "Pressure": Hina.Instance.AddPressure(value); break;
                case "SP": Hina.Instance.AddHinaSp(value); break;
                case "Ability": Hina.Instance.AddHinaAbilityValues(value); break;
            }
            Debug.Log($"[DebugUI] 霏那 {statType} 變動了 {value}");
        }
        else Debug.LogWarning($"[DebugUI] 格式錯誤！範例: {args[0]} 10");
    }

    private void ExecuteKaoruStat(string[] args, string statType)
    {
        if (args.Length > 1 && int.TryParse(args[1], out int value))
        {
            if (Kaoru.Instance == null) { Debug.LogError("找不到 Kaoru.Instance"); return; }

            switch (statType)
            {
                case "Favorability": Kaoru.Instance.addKaoruFavorability(value); break;
            }
            Debug.Log($"[DebugUI] 薰 {statType} 變動了 {value}");
        }
        else Debug.LogWarning($"[DebugUI] 格式錯誤！範例: {args[0]} 10");
    }
}
