using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HinaPrayGameManager : MonoBehaviour
{
    public static HinaPrayGameManager Instance;

    [Header("開發者模式")]
    [Tooltip("勾選後，UI 上會額外顯示隱藏的精確數值、機率與籤數")]
    public bool isDebugMode = false;

    [Header("天氣選擇UI")]
    [SerializeField] GameObject Panel_WeatherSelect;
    [SerializeField] Button Btn_Cancel;
    [SerializeField] Button Btn_Sunny;
    [SerializeField] Button Btn_Cloudy;
    [SerializeField] Button Btn_Rainy;

    [Header("提示與道具 UI")]
    [SerializeField] TextMeshProUGUI TMP_SunnyProb;
    [SerializeField] TextMeshProUGUI TMP_CloudyProb;
    [SerializeField] TextMeshProUGUI TMP_RainyProb;
    [SerializeField] TextMeshProUGUI TMP_HinaAbility;
    [SerializeField] TextMeshProUGUI TMP_RecommendText;

    [Header("晴天娃娃設定")]
    [SerializeField] Button Btn_UseDoll;
    [SerializeField] Button Btn_CancelDoll;
    [SerializeField] TextMeshProUGUI TMP_DollCount; // 新增：顯示晴天娃娃持有數量的文字
    [SerializeField] string dollItemID = "CR_2"; // 晴天娃娃的 Item ID

    [HideInInspector] public bool IsGameFinished = false;
    [HideInInspector] public WeatherType SelectedTargetWeather = WeatherType.Null;
    [HideInInspector] public WeatherType FinalResultWeather = WeatherType.Null;
    [HideInInspector] public bool IsSuccess = false;

    private bool isDollUsed = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        Btn_Sunny.onClick.AddListener(() => SelectWeather(WeatherType.Sunny));
        Btn_Cloudy.onClick.AddListener(() => SelectWeather(WeatherType.Cloudy));
        Btn_Rainy.onClick.AddListener(() => SelectWeather(WeatherType.Rainy));
        Btn_Cancel.onClick.AddListener(() => SelectWeather(WeatherType.NoChange));

        if (Btn_UseDoll != null)
        {
            Btn_UseDoll.onClick.AddListener(OnUseDoll);
        }
        if (Btn_CancelDoll != null)
        {
            Btn_CancelDoll.onClick.AddListener(OnCancelDoll);
        }

        Panel_WeatherSelect.SetActive(false);
    }

    public void OpenGame()
    {
        IsGameFinished = false;
        SelectedTargetWeather = WeatherType.Null;
        FinalResultWeather = WeatherType.Null;
        IsSuccess = false;
        isDollUsed = false;

        WeatherType currentWeather = WeatherManager.Instance.CurrentWeather;

        // 開放所有天氣按鈕，允許玩家選擇當前天氣以「延續時間」
        if (Btn_Sunny != null) Btn_Sunny.interactable = true;
        if (Btn_Cloudy != null) Btn_Cloudy.interactable = true;
        if (Btn_Rainy != null) Btn_Rainy.interactable = true;

        // 更新霏那能力值的文字描述 (包含 Debug 模式判斷)
        if (TMP_HinaAbility != null)
        {
            TMP_HinaAbility.text = GetHinaAbilityFormattedText();
        }

        // 更新推薦天氣提示
        UpdateRecommendText();

        // 檢查背包是否有晴天娃娃，並更新數量文字
        int dollCount = 0;
        ItemData dollData = InventoryManager.Instance.GetItemDataByID(dollItemID);
        //Debug.Log($"{dollData.itemName + dollData.id}");
        if (dollData != null)
        {
            var slot = InventoryManager.Instance.myBag.Find(x => x.item == dollData);
            if (slot != null)
            {
                dollCount = slot.quantity;
            }
        }
        bool hasDoll = dollCount > 0;

        if (TMP_DollCount != null)
        {
            TMP_DollCount.text = $"擁有數量: {dollCount}";
        }

        if (Btn_UseDoll != null && Btn_CancelDoll != null)
        {
            Btn_UseDoll.gameObject.SetActive(true); // 始終顯示使用按鈕
            Btn_UseDoll.interactable = hasDoll;     // 根據數量決定是否可點擊
            Btn_CancelDoll.gameObject.SetActive(false); // 隱藏取消按鈕
        }

        // 計算機率並轉換為「把握程度」文字更新 UI
        UpdateProbUI();
        CameraSetting.Instance.SetBlurTo(15f, 0.3f);
        Panel_WeatherSelect.SetActive(true);
    }

    private void OnUseDoll()
    {
        isDollUsed = true;

        // 切換按鈕顯示：隱藏使用，顯示取消
        if (Btn_UseDoll != null) Btn_UseDoll.gameObject.SetActive(false);
        if (Btn_CancelDoll != null) Btn_CancelDoll.gameObject.SetActive(true);

        // 重新計算機率並刷新 UI
        UpdateProbUI();
    }

    private void OnCancelDoll()
    {
        isDollUsed = false;

        // 切換按鈕顯示：隱藏取消，顯示使用
        if (Btn_UseDoll != null) Btn_UseDoll.gameObject.SetActive(true);
        if (Btn_CancelDoll != null) Btn_CancelDoll.gameObject.SetActive(false);

        // 重新計算機率並刷新 UI
        UpdateProbUI();
    }

    private void SelectWeather(WeatherType weather)
    {
        SelectedTargetWeather = weather;
        CameraSetting.Instance.SetBlurTo(0, 0.3f);
        Panel_WeatherSelect.SetActive(false);

        if (weather != WeatherType.NoChange && weather != WeatherType.Null)
        {
            // 在這裡才真正消耗道具
            if (isDollUsed)
            {
                ItemData dollData = InventoryManager.Instance.GetItemDataByID(dollItemID);
                if (dollData != null)
                {
                    InventoryManager.Instance.RemoveItem(dollData, 1);
                }
            }

            FinalResultWeather = RollWeather(weather);
            IsSuccess = (FinalResultWeather == weather);
        }

        IsGameFinished = true;
    }

    // ----------------------------------------------------
    // UI 文字轉換與更新核心
    // ----------------------------------------------------
    private void UpdateRecommendText()
    {
        if (TMP_RecommendText == null) return;
        int moisture = WeatherManager.Instance.MoistureContent;

        if (moisture > 1200)
        {
            TMP_RecommendText.text = "推薦祈願：<color=#FF8C00>晴天</color> (目前環境過於潮濕，有淹水風險！)";
        }
        else if (moisture < 800)
        {
            TMP_RecommendText.text = "推薦祈願：<color=#00BFFF>雨天</color> (目前環境過於乾燥，有乾旱風險！)";
        }
        else
        {
            TMP_RecommendText.text = "推薦祈願：無 (目前環境濕度穩定)";
        }
    }

    private void UpdateProbUI()
    {
        Dictionary<WeatherType, float> probs = CalculateAllProbabilities();

        // 取得每個選項模擬的籤數，以便在開發者模式下顯示
        var sunnySim = GetTicketsSetup(WeatherType.Sunny);
        int sunnyTotal = sunnySim[WeatherType.Sunny] + sunnySim[WeatherType.Cloudy] + sunnySim[WeatherType.Rainy];

        var cloudySim = GetTicketsSetup(WeatherType.Cloudy);
        int cloudyTotal = cloudySim[WeatherType.Sunny] + cloudySim[WeatherType.Cloudy] + cloudySim[WeatherType.Rainy];

        var rainySim = GetTicketsSetup(WeatherType.Rainy);
        int rainyTotal = rainySim[WeatherType.Sunny] + rainySim[WeatherType.Cloudy] + rainySim[WeatherType.Rainy];

        // 如果使用了晴天娃娃，手動將晴天機率 +50%，並壓縮其他機率
        string sunnyBonusText = "";
        if (isDollUsed)
        {
            probs[WeatherType.Sunny] += 0.5f;
            float sum = probs[WeatherType.Sunny] + probs[WeatherType.Cloudy] + probs[WeatherType.Rainy];
            probs[WeatherType.Sunny] /= sum;
            probs[WeatherType.Cloudy] /= sum;
            probs[WeatherType.Rainy] /= sum;

            sunnyBonusText = " <color=#FFD700>(已加持晴天娃娃)</color>";
        }

        if (TMP_SunnyProb != null)
            TMP_SunnyProb.text = $"{GetConfidenceText(probs[WeatherType.Sunny], sunnySim[WeatherType.Sunny], sunnyTotal)}\n{sunnyBonusText}";

        if (TMP_CloudyProb != null)
            TMP_CloudyProb.text = $"{GetConfidenceText(probs[WeatherType.Cloudy], cloudySim[WeatherType.Cloudy], cloudyTotal)}";

        if (TMP_RainyProb != null)
            TMP_RainyProb.text = $"{GetConfidenceText(probs[WeatherType.Rainy], rainySim[WeatherType.Rainy], rainyTotal)}";
    }

    /// <summary>
    /// 將機率數值轉換為文字描述 (若開啟 DebugMode 則會附加精確機率與籤數)
    /// </summary>
    private string GetConfidenceText(float prob, int targetTickets, int totalTickets)
    {
        string desc = "";
        if (prob >= 0.85f) desc = "十拿九穩";
        else if (prob >= 0.65f) desc = "相當有自信";
        else if (prob >= 0.40f) desc = "可以試試看";
        else if (prob >= 0.15f) desc = "沒什麼把握";
        else desc = "聽天由命";

        if (isDebugMode)
        {
            // 用黃色字體顯示隱藏數值與籤數
            desc += $" \n[<color=#FFFF00>{(prob * 100):0.0}%, 籤數: {targetTickets}/{totalTickets}</color>]";
        }
        return desc;
    }

    /// <summary>
    /// 動態組合霏那的能力值描述與階級 (若開啟 DebugMode 則會附加精確能力值)
    /// </summary>
    private string GetHinaAbilityFormattedText()
    {
        int ability = Hina.Instance.HinaAbilityValues;
        string desc = "";
        string rank = "";

        if (ability <= 30) { desc = "只能憑感覺瞎摸索"; rank = "生疏"; }
        else if (ability <= 60) { desc = "稍微能抓到一點訣竅了"; rank = "入門"; }
        else if (ability <= 90) { desc = "祈願變得越來越得心應手"; rank = "精熟"; }
        else { desc = "簡直就是真正的天氣之子！"; rank = "大師"; }

        string finalText = $"能力狀態：{desc} ({rank})";

        if (isDebugMode)
        {
            finalText += $" [<color=#FFFF00>數值: {ability}</color>]";
        }
        return finalText;
    }

    // ----------------------------------------------------
    // 機率計算核心
    // ----------------------------------------------------
    private Dictionary<WeatherType, int> GetTicketsSetup(WeatherType playerChoice)
    {
        Dictionary<WeatherType, int> tickets = new Dictionary<WeatherType, int>();
        WeatherType[] pool = { WeatherType.Sunny, WeatherType.Cloudy, WeatherType.Rainy };

        float rawMoodRate = GetMoodRate(Hina.Instance.CurrentMood);
        float maxAbility = 100f;
        float abilityFactor = Mathf.Clamp(Hina.Instance.HinaAbilityValues, 0, maxAbility) / maxAbility;
        float effectiveMoodRate = Mathf.Lerp(rawMoodRate, 1.0f, abilityFactor);

        int statBonus = Hina.Instance.HinaAbilityValues - Hina.Instance.Pressure;

        foreach (var w in pool)
        {
            if (w == playerChoice)
            {
                tickets[w] = Mathf.Max(1, Mathf.RoundToInt(33 * effectiveMoodRate) + statBonus);
            }
            else
            {
                tickets[w] = 33;
            }
        }
        return tickets;
    }

    private Dictionary<WeatherType, float> CalculateAllProbabilities()
    {
        Dictionary<WeatherType, float> probs = new Dictionary<WeatherType, float>();
        WeatherType[] pool = { WeatherType.Sunny, WeatherType.Cloudy, WeatherType.Rainy };

        foreach (var choice in pool)
        {
            var simulatedTickets = GetTicketsSetup(choice);
            int totalTickets = 0;
            foreach (var t in simulatedTickets.Values) totalTickets += t;
            probs[choice] = (float)simulatedTickets[choice] / totalTickets;
        }
        return probs;
    }

    private WeatherType RollWeather(WeatherType playerChoice)
    {
        Dictionary<WeatherType, float> probs = CalculateAllProbabilities();

        if (isDollUsed)
        {
            probs[WeatherType.Sunny] += 0.5f;
            float sum = probs[WeatherType.Sunny] + probs[WeatherType.Cloudy] + probs[WeatherType.Rainy];
            probs[WeatherType.Sunny] /= sum;
            probs[WeatherType.Cloudy] /= sum;
            probs[WeatherType.Rainy] /= sum;
        }

        float roll = UnityEngine.Random.value;
        float currentSum = 0f;

        foreach (var kvp in probs)
        {
            currentSum += kvp.Value;
            if (roll <= currentSum) return kvp.Key;
        }
        return playerChoice;
    }

    private float GetMoodRate(HinaMood hinaMood)
    {
        switch (hinaMood)
        {
            case HinaMood.Excited: return 2f;
            case HinaMood.Happy: return 2f;
            case HinaMood.Normal: return 1f;
            case HinaMood.Sad: return 0.5f;
            case HinaMood.Angry: return 0.5f;
            default: return 1f;
        }
    }
}