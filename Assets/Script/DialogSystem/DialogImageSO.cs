using UnityEngine;

[CreateAssetMenu(fileName = "DialogImageSO", menuName = "Scriptable Objects/DialogImageSO")]
public class DialogImageSO : ScriptableObject
{
    public Sprite NullSprit;

    [Header("Hina 角色立繪")]
    public Sprite Hina_Normal;      //正常
    public Sprite Hina_Happy;       //開心
    public Sprite Hina_Mad;         //生氣
    public Sprite Hina_Cry;         //哭哭
    public Sprite Hina_Confident;   //自信
    public Sprite Hina_Doubtful;    //疑惑
    public Sprite Hina_Surprised;   //驚訝
    public Sprite Hina_Worried;     //憂愁
    public Sprite Hina_EyesClosed;  //平靜閉眼
    public Sprite Hina_XD;          //XD
    public Sprite Hina_Sleepy;      //睡眼惺忪
    public Sprite Hina_Hi;      //揮手

    public Sprite Hina_HomeNormal;      //正常
    public Sprite Hina_HomeHappy;       //開心
    public Sprite Hina_HomeMad;         //生氣
    public Sprite Hina_HomeCry;         //哭哭
    public Sprite Hina_HomeConfident;   //自信
    public Sprite Hina_HomeDoubtful;    //疑惑
    public Sprite Hina_HomeSurprised;   //驚訝
    public Sprite Hina_HomeWorried;     //憂愁
    public Sprite Hina_HomeEyesClosed;  //平靜閉眼
    public Sprite Hina_HomeXD;          //XD
    public Sprite Hina_HomeSleepy;      //睡眼惺忪
    public Sprite Hina_HomeHi;      //揮手

    [Header("Kaoru 角色立繪")]
    public Sprite Kaoru_Normal;     //正常
    public Sprite Kaoru_Happy;      //開心
    public Sprite Kaoru_Disgusted;  //嫌棄
    public Sprite Kaoru_Angry;      //生氣
    public Sprite Kaoru_Confident;  //自信
    public Sprite Kaoru_Doubtful;   //疑惑
    public Sprite Kaoru_MadCry;     //氣哭?
    public Sprite Kaoru_EyesClosed; //平靜閉眼
    public Sprite Kaoru_ForcedSmile;//苦笑

    [Header("遊戲CG")]
    public Sprite CG1;              //ＣＧ１：初次相遇(序章)
    public Sprite CG2;              //ＣＧ２：校園小圈圈(序章)
    public Sprite CG_Kaoru_Before_BE;//勇闖禁區

    public Sprite CG_HinaChangeWeather;      //改變天氣

    public Sprite CG_OnBedHina_Morning_Happy;//睡覺霏那
    public Sprite CG_OnBedHina_Morning_Angry;
    public Sprite CG_OnBedHina_Morning_Sleep;
    public Sprite CG_OnBedHina_Night_Happy;
    public Sprite CG_OnBedHina_Night_Angry;
    public Sprite CG_OnBedHina_Night_Sleep;

    [Header("場景背景")]
    public Sprite BGI_Home_Sunny;   //家裡
    public Sprite BGI_Home_Cloud;   //家裡
    public Sprite BGI_Home_Rain;    //家裡
    public Sprite BGI_Home_RainWindows;
    public Sprite BGI_Home_Night_LightOff;//家裡
    public Sprite BGI_Home_Night_LightOn; //家裡

    public Sprite BGI_KaoruHome;    //薰的家

    [Header("學校與周邊")]
    public Sprite BGI_SchoolRoad;   //上學路上
    public Sprite BGI_Class;        //教室
    public Sprite BGI_Class_Rain;   //教室
    public Sprite BGI_Class_Cloud;  //教室
    public Sprite BGI_Class_Night;  //教室

    [Header("常駐地點")]
    public Sprite BGI_WorkPlace;    //打工場所
    public Sprite BGI_ShopingStreet;//商店街
    public Sprite BGI_NightMarket;  //夜市

    [Header("其他地點")]
    public Sprite BGI_ConvenienceStore_Outside; //便利商店外
    public Sprite BGI_ConvenienceStore_Inside;  //便利商店內
    public Sprite BGI_Alley;        //小巷
    public Sprite BGI_Sky;          //天空(序章)
    public Sprite BGI_OutDoor_Rain; //戶外下雨

    [Header("城市地點")]
    public Sprite BGI_Tamsui;       //淡水
    public Sprite BGI_Beitou;       //北投
    public Sprite BGI_TaipeiStation;//北車商圈
    public Sprite BGI_Xinyi;        //信義區
    public Sprite BGI_Yinggge;      //鶯歌
    public Sprite BGI_Nanliao;      //南寮漁港
    public Sprite BGI_XiziWan;      //西子灣
    public Sprite BGI_Kenting;      //墾丁


    [Header("時間Icon")]
    public Sprite Icon_Time_Morning;
    public Sprite Icon_Time_Noon;
    public Sprite Icon_Time_Afternoon;
    public Sprite Icon_Time_Dinner;
    public Sprite Icon_Time_Night;
    public Sprite Icon_Time_Midnight;

    [Header("選項Icon")]
    public Sprite Icon_Option_Breakfast;  
    public Sprite Icon_Option_SleepMore;
    public Sprite Icon_Option_PlayWithHina;
    public Sprite Icon_Option_HinaPray;
    public Sprite Icon_Option_GoToSchool;
    public Sprite Icon_Option_Chat;

    [Header("天氣Icon")]
    public Sprite Icon_Weather_Sunny;
    public Sprite Icon_Weather_Cloud;
    public Sprite Icon_Weather_Rain;
    public Sprite Icon_Weather_Typhon;
    public Sprite Icon_Weather_DefultIcon;


    // ==========================================
    // 修改後的 Switch 函式
    // ==========================================

    public Sprite GetCgByName(string spriteName)
    {
        switch (spriteName)
        {
            // --- Hina 表情 ---
            case "Hina_Normal": return Hina_Normal;
            case "Hina_Happy": return Hina_Happy;
            case "Hina_Mad": return Hina_Mad;
            case "Hina_Cry": return Hina_Cry;
            case "Hina_Confident": return Hina_Confident;
            case "Hina_Doubtful": return Hina_Doubtful;
            case "Hina_Surprised": return Hina_Surprised;
            case "Hina_Worried": return Hina_Worried;
            case "Hina_EyesClosed": return Hina_EyesClosed;
            case "Hina_XD": return Hina_XD;
            case "Hina_Sleepy": return Hina_Sleepy;
            case "Hina_Hi": return Hina_Hi;

            case "Hina_HomeNormal": return Hina_HomeNormal;
            case "Hina_HomeHappy": return Hina_HomeHappy;
            case "Hina_HomeMad": return Hina_HomeMad;
            case "Hina_HomeCry": return Hina_HomeCry;
            case "Hina_HomeConfident": return Hina_HomeConfident;
            case "Hina_HomeDoubtful": return Hina_HomeDoubtful;
            case "Hina_HomeSurprised": return Hina_HomeSurprised;
            case "Hina_HomeWorried": return Hina_HomeWorried;
            case "Hina_HomeEyesClosed": return Hina_HomeEyesClosed;
            case "Hina_HomeXD": return Hina_HomeXD;
            case "Hina_HomeSleepy": return Hina_HomeSleepy;
            case "Hina_HomeHi": return Hina_HomeHi;

            // --- Kaoru 表情 ---
            case "Kaoru_Normal": return Kaoru_Normal;
            case "Kaoru_Happy": return Kaoru_Happy;
            case "Kaoru_Disgusted": return Kaoru_Disgusted;
            case "Kaoru_Angry": return Kaoru_Angry;
            case "Kaoru_Confident": return Kaoru_Confident;
            case "Kaoru_Doubtful": return Kaoru_Doubtful;
            case "Kaoru_MadCry": return Kaoru_MadCry;
            case "Kaoru_EyesClosed": return Kaoru_EyesClosed;
            case "Kaoru_ForcedSmile": return Kaoru_ForcedSmile;

            // --- 遊戲CG ---
            case "CG1": return CG1;
            case "CG2": return CG2;
            case "CG_Kaoru_Before_BE": return CG_Kaoru_Before_BE;

            case "CG_HinaChangeWeather": return CG_HinaChangeWeather;

            case "CG_OnBedHina_Morning_Happy": return CG_OnBedHina_Morning_Happy;
            case "CG_OnBedHina_Morning_Angry": return CG_OnBedHina_Morning_Angry;
            case "CG_OnBedHina_Morning_Sleep": return CG_OnBedHina_Morning_Sleep;
            case "CG_OnBedHina_Night_Happy": return CG_OnBedHina_Night_Happy;
            case "CG_OnBedHina_Night_Angry": return CG_OnBedHina_Night_Angry;
            case "CG_OnBedHina_Night_Sleep": return CG_OnBedHina_Night_Sleep;

            // 家 (包含舊代碼兼容)
            case "BGI_Home": return BGI_Home_Sunny; //棄用兼容
            case "BGI_Home_Sunny": return BGI_Home_Sunny;
            case "BGI_Home_Cloud": return BGI_Home_Cloud;
            case "BGI_Home_Rain": return BGI_Home_Rain;
            case "BGI_Home_RainWindows": return BGI_Home_RainWindows;
            case "BGI_Home_Night": return BGI_Home_Night_LightOff;//棄用兼容
            case "BGI_Home_Night_LightOff": return BGI_Home_Night_LightOff;
            case "BGI_Home_Night_LightOn": return BGI_Home_Night_LightOn;

            // 薰的家
            case "BGI_KaoruHome": return BGI_KaoruHome;

            // 學校與周邊
            case "BGI_SchoolRoad": return BGI_SchoolRoad;
            case "BGI_Class": return BGI_Class;
            case "BGI_Class_Rain": return BGI_Class_Rain;
            case "BGI_Class_Cloud": return BGI_Class_Cloud;
            case "BGI_Class_Night": return BGI_Class_Night;

            // 城市地點
            case "BGI_WorkPlace": return BGI_WorkPlace;
            case "BGI_ShopingStreet": return BGI_ShopingStreet;
            case "BGI_NightMarket": return BGI_NightMarket;
            case "BGI_ConvenienceStore_Outside": return BGI_ConvenienceStore_Outside;
            case "BGI_ConvenienceStore_Inside": return BGI_ConvenienceStore_Inside;
            case "BGI_Alley": return BGI_Alley;
            case "BGI_Sky": return BGI_Sky;
            case "BGI_OutDoor_Rain": return BGI_OutDoor_Rain;

            // 旅遊景點
            case "BGI_Tamsui": return BGI_Tamsui;
            case "BGI_Beitou": return BGI_Beitou;
            case "BGI_TaipeiStation": return BGI_TaipeiStation;
            case "BGI_Xinyi": return BGI_Xinyi;
            case "BGI_Yinggge": return BGI_Yinggge;
            case "BGI_Nanliao": return BGI_Nanliao;
            case "BGI_XiziWan": return BGI_XiziWan;
            case "BGI_Kenting": return BGI_Kenting;

            // 特殊邏輯
            case "BGI_PlayerLocation":
                if (LocationManager.Instance != null) { return LocationManager.Instance.GetCurrentLocationBgi(); }
                else { Debug.Log("\"BGI_PlayerLocation\"此指令於遊戲中生效"); return NullSprit; }

            // Default
            case "Defaul": return NullSprit;

            default:
                Debug.LogWarning($"找不到名為 {spriteName} 的圖片");
                return NullSprit;
        }
    }

    public Sprite GetIconByName(string spriteName)
    {
        switch (spriteName)
        {
            // 時間段Icon
            case "Icon_Time_Morning": return Icon_Time_Morning;
            case "Icon_Time_Noon": return Icon_Time_Noon;
            case "Icon_Time_Afternoon": return Icon_Time_Afternoon;
            case "Icon_Time_Dinner": return Icon_Time_Dinner;
            case "Icon_Time_Night": return Icon_Time_Night;
            case "Icon_Time_Midnight": return Icon_Time_Midnight;

            // 事件選項Icon
            case "Icon_Option_Breakfast": return Icon_Option_Breakfast;
            case "Icon_Option_SleepMore": return Icon_Option_SleepMore;
            case "Icon_Option_PlayWithHina": return Icon_Option_PlayWithHina;
            case "Icon_Option_HinaPray": return Icon_Option_HinaPray;
            case "Icon_Option_Chat": return Icon_Option_Chat;
            case "Icon_Option_GoToSchool": return Icon_Option_GoToSchool;

            // 臨時用天氣Icon
            case "Icon_Weather_Sunny": return Icon_Weather_Sunny;
            case "Icon_Weather_Cloud": return Icon_Weather_Cloud;
            case "Icon_Weather_Rain": return Icon_Weather_Rain;
            case "Icon_Weather_Typhon": return Icon_Weather_Typhon;
            case "Icon_Weather_DefultIcon": return Icon_Weather_DefultIcon;

            default:
                Debug.LogWarning($"找不到名為 {spriteName} 的圖片");
                return NullSprit;
        }
    }

    public Sprite GetDayTimeIcon(DayTime dayTime)
    {
        switch (dayTime)
        {
            case DayTime.Morning: return Icon_Time_Morning;
            case DayTime.Noon: return Icon_Time_Noon;
            case DayTime.Afternoon: return Icon_Time_Afternoon;
            //case DayTime.Dinner: return Icon_Time_Dinner;
            case DayTime.Night: return Icon_Time_Night;
            case DayTime.Midnight: return Icon_Time_Midnight;
            default: return NullSprit;
        }
    }

    public Sprite GetWeatherIcon(WeatherType weatherType)
    {
        switch (weatherType)
        {
            case WeatherType.Sunny: return Icon_Weather_Sunny;
            case WeatherType.Cloudy: return Icon_Weather_Cloud;
            case WeatherType.Rainy: return Icon_Weather_Rain;
            case WeatherType.Typhoon: return Icon_Weather_Typhon; // 注意這裡我用了 Typhoon 對應你的 Enum，但圖片變數名保留你的 Typhon
            case WeatherType.Null: return NullSprit;
            default: return NullSprit;
        }
    }
}