using UnityEngine;

public class Kaoru : Charactor
{
    public static Kaoru Instance;
    public override string _charactorDiscription => CharactorDiscription;

    public string CharactorName = "薰";
    public string CharactorDiscription = "--";

    public int Favorability = 0;    //好感度

    [Header("反應設定檔")]
    public CharacterReactionSO reactionData; // **記得在 Inspector 拖入建立好的 SO**
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    /*
    // [新增] 實作接收物品
    public override string ReceiveItem(ItemData item)
    {
        if (reactionData == null)
        {
            Debug.LogError("Kaoru 的 ReactionData 尚未設定！");
            return "沒有反應設定";
        }

        // 1. 從設定檔取得反應資料
        ItemReaction reaction = reactionData.GetReaction(item);

        // 2. 應用數值變化
        //if (reaction.favorabilityAdd != 0) addHinaFavorability(reaction.favorabilityAdd);
        //if (reaction.moodAdd != 0) addHinaMoodStability(reaction.moodAdd);

        // 如果是食物或飲料，增加飽食度
        if (item.itemType == ItemType.Food || item.itemType == ItemType.Drink)
        {
            // 基礎飽食度增加 (假設每個食物至少 +1，或者你可以讀取 ItemData 裡的數值)
            // 這裡我們加上反應裡的額外加成
            //int baseSatiety = 1;
            //addSatiety(baseSatiety + reaction.satietyAdd);
        }

        // 3. 回傳對話內容 (之後可以連接 DialogManager)
        Debug.Log($"Kaoru 收到 {item.itemName}: {reaction.responseDialogue}");

        return reaction.responseDialogue;
    }
    */
    public override void Initilize(GameSaveData gameSaveData)
    {
        Favorability = gameSaveData.Kaoru_Favorability;
        CurrentLocation = ParseLocationType(gameSaveData.Kaoru_CurrentLocation);
        NextLocation = ParseLocationType(gameSaveData.Kaoru_NextLocation);
        PreviousLocation = ParseLocationType(gameSaveData.Kaoru_PreviousLocation);
    }

    public void addKaoruFavorability(int value)
    {
        int newValue = Favorability + value;

        Debug.Log($"薰好感變動：{Favorability} > {newValue}");
        Favorability = newValue;
    }
    public override void UpdateCharactorOnNewDay()
    {
        CheckLocation();
    }

    private void CheckLocation()
    {
        DayTime dayTime = TimeFlowSystem.Instance.CurrentDayTime;
        WeatherType weatherType = WeatherManager.Instance.CurrentWeather;
        if (dayTime == DayTime.Noon)
        {
            if(weatherType != WeatherType.Rainy)
            {
                CharacterManager.Instance.MoveCharactor(global::CharactorName.Kaoru, LocationType.School);
            }
            else if(weatherType == WeatherType.Rainy)
            {
                CharacterManager.Instance.MoveCharactor(global::CharactorName.Kaoru, LocationType.KaoruHome);
            }
        }
    }
}